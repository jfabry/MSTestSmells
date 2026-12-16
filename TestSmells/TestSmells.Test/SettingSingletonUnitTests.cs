using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace TestSmells.Test
{
    /// <summary>
    /// Tests of the settings of the CLI JSON config (<see cref="SettingSingleton"/>). They change process-global state, so each
    /// test ends by putting back the neutral settings: no values and no override, which reads like no JSON config at all.
    /// </summary>
    [TestClass]
    public class SettingSingletonUnitTests
    {
        private const string Key = "dotnet_diagnostic.UnknownTest.CustomAssertions";

        [TestCleanup]
        public void RestoreNeutralSettings() => SettingSingleton.SetSettings(new Dictionary<string, string>(), false);

        // The options of an .editorconfig; its keys are compared the way Roslyn compares them (without regard to case)
        private sealed class EditorConfig : AnalyzerConfigOptions
        {
            private readonly Dictionary<string, string> values = new Dictionary<string, string>(KeyComparer);

            public EditorConfig(params (string key, string value)[] entries)
            {
                foreach (var (key, value) in entries) { values[key] = value; }
            }

            public override bool TryGetValue(string key, out string value) => values.TryGetValue(key, out value);
        }

        private static string Get(AnalyzerConfigOptions editorConfig) => SettingSingleton.GetSettings(editorConfig, Key);

        [TestMethod]
        public void EditorConfigValueIsUsedWithoutJsonValues()
        {
            SettingSingleton.SetSettings(new Dictionary<string, string>(), false);

            Assert.AreEqual("FromEditorConfig", Get(new EditorConfig((Key, "FromEditorConfig"))));
            Assert.IsNull(Get(new EditorConfig()));
        }

        [TestMethod]
        public void JsonValueWinsOverEditorConfig()
        {
            SettingSingleton.SetSettings(new Dictionary<string, string> { [Key] = "FromJson" }, false);

            Assert.AreEqual("FromJson", Get(new EditorConfig((Key, "FromEditorConfig"))));
        }

        [TestMethod]
        public void KeyMissingFromJsonFallsBackToEditorConfig()
        {
            SettingSingleton.SetSettings(new Dictionary<string, string> { ["dotnet_diagnostic.MysteryGuest.IgnoredFiles"] = "a.txt" }, false);

            Assert.AreEqual("FromEditorConfig", Get(new EditorConfig((Key, "FromEditorConfig"))));
        }

        [TestMethod]
        public void HardOverrideIgnoresEditorConfig()
        {
            SettingSingleton.SetSettings(new Dictionary<string, string>(), true);

            Assert.IsNull(Get(new EditorConfig((Key, "FromEditorConfig"))));
        }

        // The keys of an .editorconfig do not depend on case, the ones of the JSON config used to
        [TestMethod]
        public void JsonKeysAreMatchedWithoutRegardToCase()
        {
            SettingSingleton.SetSettings(new Dictionary<string, string> { ["DotNet_Diagnostic.UNKNOWNTEST.customassertions"] = "FromJson" }, true);

            Assert.AreEqual("FromJson", Get(new EditorConfig()));
        }

        [TestMethod]
        public void NullSettingsMeanNoValues()
        {
            SettingSingleton.SetSettings(null, true);
            Assert.IsNull(Get(new EditorConfig((Key, "FromEditorConfig"))));

            SettingSingleton.SetSettings(null, false);
            Assert.AreEqual("FromEditorConfig", Get(new EditorConfig((Key, "FromEditorConfig"))));
        }

        [TestMethod]
        public void SettingsAreCopied()
        {
            var settings = new Dictionary<string, string> { [Key] = "FromJson" };
            SettingSingleton.SetSettings(settings, true);

            settings.Clear();

            Assert.AreEqual("FromJson", Get(new EditorConfig()));
        }
    }
}