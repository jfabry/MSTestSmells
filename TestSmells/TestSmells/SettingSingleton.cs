using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Generic;



namespace TestSmells
{
    /// <summary>
    /// The settings of the CLI JSON config, which take precedence over the .editorconfig ones (see <see cref="GetSettings"/>).
    /// Process-global state: the analysis runs on several threads and they all read the one configuration.
    /// </summary>
    public class SettingSingleton
    {
        /// <summary>
        /// The custom settings as one unit, replaced as a whole by <see cref="SetSettings"/> so that a reader never sees a
        /// half-installed configuration.
        /// </summary>
        private sealed class CustomSettings
        {
            public readonly Dictionary<string, string> Settings;
            //If enabled, settings not set by Settings will be null. Otherwise, GetSettings will try to look in AnalyzerConfigOptions
            public readonly bool HardOverride;

            public CustomSettings(Dictionary<string, string> settings, bool hardOverride)
            {
                Settings = settings;
                HardOverride = hardOverride;
            }
        }

        // A static initializer is thread-safe, unlike the "if (Instance == null)" it replaces
        private static readonly SettingSingleton Instance = new SettingSingleton();

        //Custom Settings provided by the user; null until SetSettings is first called (SetSettings(null, ...) installs an empty set, which with override on also switches the .editorconfig off)
        private volatile CustomSettings Custom;


        private SettingSingleton()
        {
        }

        public static SettingSingleton GetInstance()
        {
            return Instance;
        }

        /// <summary>
        /// Installs the settings of the CLI JSON config. With override on, only these settings are used: keys missing here are not
        /// looked up in .editorconfig. The keys are matched without regard to case, as the keys of an .editorconfig are; the
        /// dictionary is copied, so later changes to it have no effect. A null dictionary means no settings.
        /// </summary>
        public static void SetSettings(Dictionary<string, string> newSettings, bool Override)
        {
            // Same rule for the keys as Roslyn applies to the keys of an .editorconfig. A later key that differs from an earlier
            // one only in case replaces it.
            var settings = new Dictionary<string, string>(AnalyzerConfigOptions.KeyComparer);
            if (newSettings != null)
            {
                foreach (var setting in newSettings)
                {
                    settings[setting.Key] = setting.Value;
                }
            }
            Instance.Custom = new CustomSettings(settings, Override);
        }

        /// <summary>
        /// The value of a setting: the CLI config one if it has the key, else the .editorconfig one (null if neither has it).
        /// With a hard override only the CLI config is consulted.
        /// </summary>
        public static string GetSettings(AnalyzerConfigOptions defaultOptions, string key)
        {
            var custom = Instance.Custom;
            if (custom != null)
            {
                if (custom.Settings.TryGetValue(key, out var settingValue))
                {
                    return settingValue;
                }
                if (custom.HardOverride)
                {
                    return null;
                }
            }

            defaultOptions.TryGetValue(key, out var defaultValue);
            return defaultValue;
        }

    }
}
