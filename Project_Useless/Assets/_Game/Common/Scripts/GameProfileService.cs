namespace UselessMasters.Common
{
    public static class GameProfileService
    {
        private static string activeProfileId = "local";

        public static string ActiveProfileId => activeProfileId;
        public static bool IsLocalProfile => activeProfileId == "local";

        public static void SetActiveProfile(string profileId)
        {
            activeProfileId = string.IsNullOrEmpty(profileId) ? "local" : Sanitize(profileId);
        }

        private static string Sanitize(string raw)
        {
            var chars = raw.ToCharArray();
            for (var i = 0; i < chars.Length; i++)
            {
                var c = chars[i];
                var valid = c >= 'a' && c <= 'z' ||
                            c >= 'A' && c <= 'Z' ||
                            c >= '0' && c <= '9' ||
                            c == '_' ||
                            c == '-';
                chars[i] = valid ? c : '_';
            }

            return new string(chars);
        }
    }
}
