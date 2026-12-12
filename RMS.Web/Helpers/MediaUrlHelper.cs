using System;

namespace RMS.Web.Helpers
{
    public static class MediaUrlHelper
    {
        public static string Resolve(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return null;
            var trimmed = url.Trim();

            if (trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("/", StringComparison.Ordinal) ||
                trimmed.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                return trimmed;
            }

            return "/media/" + trimmed.TrimStart('/');
        }
    }
}
