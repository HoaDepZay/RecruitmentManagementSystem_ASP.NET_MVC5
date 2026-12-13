using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net.Sockets;
using System.Text.Json;

namespace RMS.BLL.Services
{
    public static class AppConfigHelper
    {
        private static readonly Lazy<Dictionary<string, string>> _envFileValues = new Lazy<Dictionary<string, string>>(LoadEnvFile);
        private static readonly Lazy<Dictionary<string, string>> _jsonFileValues = new Lazy<Dictionary<string, string>>(LoadJsonFiles);

        private static Dictionary<string, string> LoadEnvFile()
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var baseDir = AppDomain.CurrentDomain.BaseDirectory;
                var candidates = new[]
                {
                    Path.Combine(baseDir, ".env"),
                    Path.GetFullPath(Path.Combine(baseDir, "..", ".env")),
                    @"D:\RecruitmentManagementSystem\.env"
                };
                foreach (var path in candidates)
                {
                    if (!File.Exists(path)) continue;
                    foreach (var rawLine in File.ReadAllLines(path))
                    {
                        var line = rawLine.Trim();
                        if (string.IsNullOrEmpty(line) || line.StartsWith("#")) continue;
                        int idx = line.IndexOf('=');
                        if (idx <= 0) continue;
                        var k = line.Substring(0, idx).Trim();
                        var v = line.Substring(idx + 1).Trim().Trim('"');
                        if (!dict.ContainsKey(k)) dict[k] = v;
                    }
                    break;
                }
            }
            catch { }
            return dict;
        }

        private static Dictionary<string, string> LoadJsonFiles()
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var baseDir = AppDomain.CurrentDomain.BaseDirectory;
                var candidates = new[]
                {
                    Path.Combine(baseDir, "appsettings.json"),
                    Path.Combine(baseDir, "appsettings.Development.json")
                };
                foreach (var path in candidates)
                {
                    if (!File.Exists(path)) continue;
                    using (var doc = JsonDocument.Parse(File.ReadAllText(path)))
                    {
                        FlattenElement(doc.RootElement, "", dict);
                    }
                }
            }
            catch { }
            return dict;
        }

        private static void FlattenElement(JsonElement el, string prefix, Dictionary<string, string> dict)
        {
            if (el.ValueKind == JsonValueKind.Object)
            {
                foreach (var prop in el.EnumerateObject())
                {
                    var key = string.IsNullOrEmpty(prefix) ? prop.Name : $"{prefix}:{prop.Name}";
                    FlattenElement(prop.Value, key, dict);
                }
            }
            else if (el.ValueKind == JsonValueKind.String)
            {
                dict[prefix] = el.GetString();
            }
            else if (el.ValueKind == JsonValueKind.Number || el.ValueKind == JsonValueKind.True || el.ValueKind == JsonValueKind.False)
            {
                dict[prefix] = el.ToString();
            }
        }

        public static string Get(string key, string defaultValue = null)
        {
            if (string.IsNullOrWhiteSpace(key)) return defaultValue;

            var val = ConfigurationManager.AppSettings[key];
            if (!string.IsNullOrWhiteSpace(val)) return val;

            var envKey = key.Replace(":", "__");
            val = Environment.GetEnvironmentVariable(envKey) ?? Environment.GetEnvironmentVariable(key);
            if (!string.IsNullOrWhiteSpace(val)) return val;

            if (_envFileValues.Value.TryGetValue(envKey, out val) && !string.IsNullOrWhiteSpace(val)) return val;
            if (_envFileValues.Value.TryGetValue(key, out val) && !string.IsNullOrWhiteSpace(val)) return val;

            if (_jsonFileValues.Value.TryGetValue(key, out val) && !string.IsNullOrWhiteSpace(val)) return val;

            return defaultValue;
        }

        private static bool _cachedServerReachable;
        private static DateTime _lastServerCheckUtc = DateTime.MinValue;
        private static readonly object _checkLock = new object();

        /// <summary>
        /// Trả về connection string dựa theo cấu hình DatabaseMode trong Web.config:
        /// - "Local": dùng LocalConnection (dasdv\SQLEXPRESS)
        /// - "Server": dùng DefaultConnection (Server)
        /// - "Auto" (mặc định): ưu tiên Server, tự động fallback sang Local nếu Server mất kết nối.
        /// </summary>
        public static string GetActiveConnectionString()
        {
            var mode = (ConfigurationManager.AppSettings["DatabaseMode"] ?? "Auto").Trim();
            var serverCs = ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString
                ?? Get("ConnectionStrings:DefaultConnection")
                ?? "";
            var localCs = ConfigurationManager.ConnectionStrings["LocalConnection"]?.ConnectionString ?? "";

            if (mode.Equals("Local", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(localCs))
            {
                return localCs;
            }

            if (mode.Equals("Server", StringComparison.OrdinalIgnoreCase) || string.IsNullOrWhiteSpace(localCs))
            {
                return serverCs;
            }

            // Mode = Auto: kiểm tra nhanh TCP tới Server (cache 30s)
            if (IsServerReachable(serverCs))
            {
                return serverCs;
            }

            return localCs;
        }

        private static bool IsServerReachable(string connStr)
        {
            if (string.IsNullOrWhiteSpace(connStr)) return false;

            lock (_checkLock)
            {
                if ((DateTime.UtcNow - _lastServerCheckUtc).TotalSeconds < 30)
                {
                    return _cachedServerReachable;
                }

                bool ok = false;
                try
                {
                    var builder = new System.Data.SqlClient.SqlConnectionStringBuilder(connStr);
                    var dataSource = builder.DataSource ?? "";
                    var parts = dataSource.Split(',');
                    var host = parts[0].Trim();
                    int port = (parts.Length > 1 && int.TryParse(parts[1].Trim(), out int p)) ? p : 1433;

                    if (!string.IsNullOrWhiteSpace(host) && !host.Contains("\\"))
                    {
                        using (var tcp = new TcpClient())
                        {
                            var iar = tcp.BeginConnect(host, port, null, null);
                            ok = iar.AsyncWaitHandle.WaitOne(TimeSpan.FromMilliseconds(1500)) && tcp.Connected;
                        }
                    }
                    else
                    {
                        ok = true;
                    }
                }
                catch
                {
                    ok = false;
                }

                _cachedServerReachable = ok;
                _lastServerCheckUtc = DateTime.UtcNow;
                return ok;
            }
        }
    }
}
