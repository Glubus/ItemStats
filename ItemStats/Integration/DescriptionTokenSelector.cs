using RoR2;

namespace ItemStats.Integration
{
    internal static class DescriptionTokenSelector
    {
        public static string Select(string descriptionToken, string fallbackToken)
        {
            return Language.IsTokenInvalid(descriptionToken) ? fallbackToken : descriptionToken;
        }
    }
}
