using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using RMS.BLL.DTOs;

namespace RMS.BLL.Services
{
    public interface IAiProviderService
    {
        Task<AiProviderResult> GenerateTurnAsync(
            string systemInstruction,
            List<AiProviderTurnMessage> conversation,
            List<AiToolDeclaration> tools,
            int maxOutputTokens,
            string overrideApiKey = null,
            string overrideModel = null);
    }

    public class GeminiAiProvider : IAiProviderService
    {
        private static readonly HttpClient _sharedHttpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
        private readonly HttpClient _httpClient;

        public GeminiAiProvider() : this(_sharedHttpClient) { }

        public GeminiAiProvider(HttpClient httpClient)
        {
            _httpClient = httpClient ?? _sharedHttpClient;
        }

        public async Task<AiProviderResult> GenerateTurnAsync(
            string systemInstruction,
            List<AiProviderTurnMessage> conversation,
            List<AiToolDeclaration> tools,
            int maxOutputTokens,
            string overrideApiKey = null,
            string overrideModel = null)
        {
            var apiKey = !string.IsNullOrWhiteSpace(overrideApiKey)
                ? overrideApiKey
                : AppConfigHelper.Get("AI:ApiKey");
            var model = !string.IsNullOrWhiteSpace(overrideModel)
                ? overrideModel.Trim()
                : AppConfigHelper.Get("AI:Model", "gemini-3.5-flash-lite");

            if (!Regex.IsMatch(model, @"^[a-zA-Z0-9\-\.]+$"))
            {
                model = "gemini-3.5-flash-lite";
            }

            if (string.IsNullOrWhiteSpace(apiKey) || apiKey.Contains("your-", StringComparison.OrdinalIgnoreCase))
            {
                return new AiProviderResult
                {
                    Success = false,
                    ModelUsed = model,
                    ErrorMessage = "Chưa cấu hình Gemini API Key. Vui lòng vào /Admin/AiAssistant/Settings để nhập API Key (hoặc cấu hình AI__ApiKey trong file .env)."
                };
            }

            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent";

            var contents = new List<object>();
            foreach (var msg in conversation)
            {
                if (msg.Role == "user")
                {
                    contents.Add(new
                    {
                        role = "user",
                        parts = new object[] { new { text = msg.Text ?? "" } }
                    });
                }
                else if (msg.Role == "model" && !string.IsNullOrWhiteSpace(msg.RawModelContentPartsJson))
                {
                    var rawParts = JsonSerializer.Deserialize<JsonElement>(msg.RawModelContentPartsJson);
                    contents.Add(new
                    {
                        role = "model",
                        parts = rawParts
                    });
                }
                else if (msg.Role == "model" && msg.ToolCall != null)
                {
                    contents.Add(new
                    {
                        role = "model",
                        parts = new object[]
                        {
                            new
                            {
                                functionCall = new
                                {
                                    name = msg.ToolCall.Name,
                                    args = msg.ToolCall.Arguments ?? new Dictionary<string, object>()
                                }
                            }
                        }
                    });
                }
                else if (msg.Role == "function")
                {
                    object parsedObj;
                    try
                    {
                        parsedObj = JsonSerializer.Deserialize<JsonElement>(msg.ToolResponseJson ?? "{}");
                    }
                    catch
                    {
                        parsedObj = new { raw = msg.ToolResponseJson ?? "" };
                    }

                    contents.Add(new
                    {
                        role = "user",
                        parts = new object[]
                        {
                            new
                            {
                                functionResponse = new
                                {
                                    name = msg.ToolResponseName,
                                    response = new { result = parsedObj }
                                }
                            }
                        }
                    });
                }
                else
                {
                    contents.Add(new
                    {
                        role = "model",
                        parts = new object[] { new { text = msg.Text ?? "" } }
                    });
                }
            }

            var functionDeclarations = tools.Select(t =>
            {
                var props = t.Parameters.ToDictionary(
                    kv => kv.Key,
                    kv => (object)new { type = kv.Value.Type, description = kv.Value.Description }
                );
                return new
                {
                    name = t.Name,
                    description = t.Description,
                    parameters = new
                    {
                        type = "OBJECT",
                        properties = props
                    }
                };
            }).ToList();

            var payload = new Dictionary<string, object>
            {
                ["system_instruction"] = new
                {
                    parts = new object[] { new { text = systemInstruction } }
                },
                ["contents"] = contents,
                ["generationConfig"] = new
                {
                    temperature = 0.2,
                    maxOutputTokens = maxOutputTokens > 0 ? maxOutputTokens : 1024
                }
            };

            if (functionDeclarations.Count > 0)
            {
                payload["tools"] = new object[]
                {
                    new { functionDeclarations }
                };
            }

            var json = JsonSerializer.Serialize(payload);
            using var req = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            req.Headers.Add("x-goog-api-key", apiKey.Trim());

            try
            {
                using var resp = await _httpClient.SendAsync(req);
                var body = await resp.Content.ReadAsStringAsync();

                if (!resp.IsSuccessStatusCode)
                {
                    return new AiProviderResult
                    {
                        Success = false,
                        ModelUsed = model,
                        ErrorMessage = $"Gemini API trả lỗi ({(int)resp.StatusCode}): {ExtractErrorMessage(body)}"
                    };
                }

                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;

                int promptTokens = 0, completionTokens = 0, totalTokens = 0;
                if (root.TryGetProperty("usageMetadata", out var usage))
                {
                    if (usage.TryGetProperty("promptTokenCount", out var pt)) promptTokens = pt.GetInt32();
                    if (usage.TryGetProperty("candidatesTokenCount", out var ct)) completionTokens = ct.GetInt32();
                    if (usage.TryGetProperty("totalTokenCount", out var tt)) totalTokens = tt.GetInt32();
                }

                if (!root.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
                {
                    return new AiProviderResult
                    {
                        Success = false,
                        ModelUsed = model,
                        PromptTokens = promptTokens,
                        CompletionTokens = completionTokens,
                        TotalTokens = totalTokens,
                        ErrorMessage = "AI không trả về phản hồi hợp lệ (có thể đã bị bộ lọc an toàn chặn)."
                    };
                }

                var parts = candidates[0].GetProperty("content").GetProperty("parts");
                var textParts = new List<string>();
                AiToolCallRequest toolCall = null;

                foreach (var part in parts.EnumerateArray())
                {
                    if (part.TryGetProperty("functionCall", out var fc))
                    {
                        var fnName = fc.GetProperty("name").GetString();
                        var argsDict = new Dictionary<string, object>();
                        if (fc.TryGetProperty("args", out var argsEl) && argsEl.ValueKind == JsonValueKind.Object)
                        {
                            foreach (var prop in argsEl.EnumerateObject())
                            {
                                argsDict[prop.Name] = prop.Value.ValueKind switch
                                {
                                    JsonValueKind.Number => prop.Value.TryGetInt32(out int iv) ? iv : prop.Value.GetDouble(),
                                    JsonValueKind.True => true,
                                    JsonValueKind.False => false,
                                    _ => prop.Value.ToString()
                                };
                            }
                        }
                        toolCall = new AiToolCallRequest { Name = fnName, Arguments = argsDict };
                    }
                    else if (part.TryGetProperty("text", out var txt))
                    {
                        textParts.Add(txt.GetString() ?? "");
                    }
                }

                return new AiProviderResult
                {
                    Success = true,
                    ModelUsed = model,
                    TextReply = string.Join("\n", textParts).Trim(),
                    ToolCall = toolCall,
                    RawModelContentPartsJson = parts.GetRawText(),
                    PromptTokens = promptTokens,
                    CompletionTokens = completionTokens,
                    TotalTokens = totalTokens
                };
            }
            catch (Exception ex)
            {
                return new AiProviderResult
                {
                    Success = false,
                    ModelUsed = model,
                    ErrorMessage = $"Không thể kết nối tới Gemini API: {ex.Message}"
                };
            }
        }

        private static string ExtractErrorMessage(string body)
        {
            try
            {
                using var doc = JsonDocument.Parse(body);
                if (doc.RootElement.TryGetProperty("error", out var err) && err.TryGetProperty("message", out var msg))
                    return msg.GetString() ?? body;
            }
            catch { }
            return body.Length > 250 ? body.Substring(0, 250) : body;
        }
    }
}
