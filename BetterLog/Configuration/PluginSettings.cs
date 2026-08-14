using BepInEx.Configuration;

namespace BetterLog.Configuration
{
    internal sealed class PluginSettings
    {
        private PluginSettings()
        {
        }

        public bool DetailedHover { get; private set; }
        public bool DetailedPickup { get; private set; }
        public bool EnableAutomaticDetection { get; private set; }
        public bool PingDetails { get; private set; }
        public bool PingNotification { get; private set; }
        public bool PingChat { get; private set; }
        public bool PingChatVerbose { get; private set; }
        public float PingNotificationDuration { get; private set; }

        public static PluginSettings Load(ConfigFile config)
        {
            PluginSettings settings = new PluginSettings
            {
                DetailedHover = config.Bind("Display", "Detailed Hover", true,
                    "Show the full description and registered stats in item tooltips.").Value,
                DetailedPickup = config.Bind("Display", "Detailed Pickup", true,
                    "Show the full description when picking up an item or equipment.").Value,
                EnableAutomaticDetection = config.Bind("Stats", "Automatic Stat Detection", true,
                    "Index stat expressions at startup when no manual stat provider is registered.").Value,
                PingNotificationDuration = config.Bind("Ping", "Notification Duration", 4f,
                    "How long a pinged pickup notification remains visible.").Value,
                PingDetails = config.Bind("Ping", "Detailed Pings", true,
                    "Show details when pinging an item or equipment.").Value,
                PingNotification = config.Bind("Ping", "Show Notification", true,
                    "Show ping details as a HUD notification.").Value,
                PingChat = config.Bind("Ping", "Show Chat Message", false,
                    "Show ping details as a chat message.").Value,
                PingChatVerbose = config.Bind("Ping", "Verbose Chat Message", false,
                    "Use the full description instead of the pickup text in ping chat messages.").Value
            };

            settings.PingDetails = settings.PingDetails &&
                                   (settings.PingNotification || settings.PingChat);
            return settings;
        }
    }
}
