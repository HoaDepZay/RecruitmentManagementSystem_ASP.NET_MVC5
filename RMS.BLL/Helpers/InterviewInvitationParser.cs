using System;

namespace RMS.BLL.Helpers
{
    public static class InterviewInvitationParser
    {
        public static (string InterviewType, string InterviewTime, string InterviewLocation, string Note) Parse(string invitation)
        {
            const string prefix = "Mời phỏng vấn (";
            const string locationSeparator = " tại ";
            const string noteSeparator = ". Ghi chú: ";
            const string unavailable = "Chưa được cung cấp";

            if (string.IsNullOrWhiteSpace(invitation)
                || !invitation.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return (unavailable, invitation?.Trim() ?? unavailable, unavailable, unavailable);
            }

            var typeEnd = invitation.IndexOf("): ", prefix.Length, StringComparison.Ordinal);
            var locationStart = typeEnd < 0
                ? -1
                : invitation.IndexOf(locationSeparator, typeEnd + 3, StringComparison.Ordinal);
            var noteStart = locationStart < 0
                ? -1
                : invitation.IndexOf(noteSeparator, locationStart + locationSeparator.Length, StringComparison.Ordinal);

            if (typeEnd < 0 || locationStart < 0 || noteStart < 0)
            {
                return (unavailable, invitation.Trim(), unavailable, unavailable);
            }

            return (
                invitation.Substring(prefix.Length, typeEnd - prefix.Length).Trim(),
                invitation.Substring(typeEnd + 3, locationStart - (typeEnd + 3)).Trim(),
                invitation.Substring(locationStart + locationSeparator.Length, noteStart - (locationStart + locationSeparator.Length)).Trim(),
                invitation.Substring(noteStart + noteSeparator.Length).Trim());
        }
    }
}
