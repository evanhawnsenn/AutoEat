using Sandbox;

namespace AutoEatPulsar
{
    internal static class AutoEatLocalization
    {
        public static bool IsPortuguese
        {
            get
            {
                if (MySandboxGame.Config == null)
                    return false;
                return MySandboxGame.Config.Language.ToString().StartsWith("Portuguese");
            }
        }

        public static string Text(string portuguese, string english)
        {
            return FixEncoding(IsPortuguese ? portuguese : english);
        }

        private static string FixEncoding(string text)
        {
            return text.Replace("\u00c3\u00a1", "\u00e1").Replace("\u00c3\u00a3", "\u00e3")
                .Replace("\u00c3\u00a7", "\u00e7").Replace("\u00c3\u00a9", "\u00e9")
                .Replace("\u00c3\u00aa", "\u00ea").Replace("\u00c3\u00ad", "\u00ed")
                .Replace("\u00c3\u00b3", "\u00f3").Replace("\u00c3\u00b4", "\u00f4")
                .Replace("\u00c3\u00b5", "\u00f5").Replace("\u00c3\u00ba", "\u00fa")
                .Replace("\u00c3\u00a2", "\u00e2").Replace("\u00c2", "");
        }
    }
}

