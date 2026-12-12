using System;
using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace RMS.BLL.Services
{
    public class VietQrTaxCodeService : ITaxCodeLookupService
    {
        private static readonly HttpClient _sharedHttpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        private readonly HttpClient _httpClient;

        public VietQrTaxCodeService() : this(_sharedHttpClient) { }

        public VietQrTaxCodeService(HttpClient httpClient)
        {
            _httpClient = httpClient ?? _sharedHttpClient;
        }

        public async Task<TaxCodeLookupResult> LookupAsync(string taxCode, string declaredCompanyName = null)
        {
            var cleanTax = (taxCode ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(cleanTax))
            {
                return new TaxCodeLookupResult
                {
                    Success = false,
                    MatchStatus = "NOT_FOUND",
                    Message = "Mã số thuế trống."
                };
            }

            try
            {
                using var response = await _httpClient.GetAsync($"https://api.vietqr.io/v2/business/{Uri.EscapeDataString(cleanTax)}");
                if (!response.IsSuccessStatusCode)
                {
                    return new TaxCodeLookupResult
                    {
                        Success = false,
                        TaxCode = cleanTax,
                        MatchStatus = "API_UNAVAILABLE",
                        Message = $"Không thể kết nối API tra cứu MST (HTTP {(int)response.StatusCode})."
                    };
                }

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                var code = root.TryGetProperty("code", out var codeProp) ? codeProp.GetString() : null;
                if (code != "00" || !root.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Object)
                {
                    var desc = root.TryGetProperty("desc", out var descProp) ? descProp.GetString() : null;
                    return new TaxCodeLookupResult
                    {
                        Success = false,
                        TaxCode = cleanTax,
                        MatchStatus = "NOT_FOUND",
                        Message = string.IsNullOrWhiteSpace(desc) ? "Không tìm thấy thông tin doanh nghiệp theo MST này." : desc
                    };
                }

                var officialName = data.TryGetProperty("name", out var n) ? n.GetString() : null;
                var shortName = data.TryGetProperty("shortName", out var sn) ? sn.GetString() : null;
                var intlName = data.TryGetProperty("internationalName", out var iname) ? iname.GetString() : null;
                var address = data.TryGetProperty("address", out var addr) ? addr.GetString() : null;

                var matchStatus = "MATCHED";
                var msg = "Tìm thấy thông tin doanh nghiệp trên hệ thống ĐKKD (VietQR).";

                if (!string.IsNullOrWhiteSpace(declaredCompanyName) && !string.IsNullOrWhiteSpace(officialName))
                {
                    var normDeclared = NormalizeName(declaredCompanyName);
                    var normOfficial = NormalizeName(officialName);
                    var normShort = NormalizeName(shortName);

                    bool isMatch = normOfficial.Contains(normDeclared)
                                   || normDeclared.Contains(normOfficial)
                                   || (!string.IsNullOrEmpty(normShort) && (normDeclared.Contains(normShort) || normShort.Contains(normDeclared)));

                    if (isMatch)
                    {
                        matchStatus = "MATCHED";
                        msg = "Tên doanh nghiệp khớp với dữ liệu Đăng ký Kinh doanh.";
                    }
                    else
                    {
                        matchStatus = "MISMATCH";
                        msg = "MST có thật nhưng tên khai báo chưa khớp với tên ĐKKD chính thức.";
                    }
                }

                return new TaxCodeLookupResult
                {
                    Success = true,
                    TaxCode = cleanTax,
                    CompanyName = officialName,
                    ShortName = shortName,
                    InternationalName = intlName,
                    Address = address,
                    MatchStatus = matchStatus,
                    Message = msg
                };
            }
            catch (Exception)
            {
                return new TaxCodeLookupResult
                {
                    Success = false,
                    TaxCode = cleanTax,
                    MatchStatus = "API_UNAVAILABLE",
                    Message = "Hệ thống tra cứu MST tạm thời quá thời gian phản hồi. Vui lòng kiểm tra thủ công."
                };
            }
        }

        private static string NormalizeName(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            var decomposed = input.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    if (char.IsLetterOrDigit(c) || char.IsWhiteSpace(c))
                        sb.Append(c == 'đ' ? 'd' : c);
                }
            }
            return string.Join(" ", sb.ToString().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
        }
    }
}
