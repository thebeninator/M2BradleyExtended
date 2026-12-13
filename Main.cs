using System.Collections;
using System.Linq;
using GHPC.Audio;
using GHPC.State;
using GHPC.Vehicle;
using M2BradleyExtended;
using MelonLoader;
using ModUtil;
using Presets;
using UnityEngine;

[assembly: MelonInfo(typeof(Mod), "M2 Bradley Extended", "0.9.7", "ATLAS")]
[assembly: MelonGame("Radian Simulations LLC", "GHPC")]

namespace M2BradleyExtended
{
    public class Mod : MelonMod
    {
        internal static AudioSettingsManager AudioSettingsManager;
        internal static FMOD.ChannelGroup AudioChannelGroup;

        private ModuleManager module_manager;
        public static Vehicle[] vics;
        public static MelonPreferences_Category cfg;
        private int valid_scene_count = 0;

        internal IEnumerator OnGameReady(GameState _)
        {
            GameObject game_manager = GameObject.Find("_APP_GHPC_");

            AudioSettingsManager = game_manager.GetComponent<AudioSettingsManager>();

            vics = GameObject.FindObjectsByType<Vehicle>(FindObjectsSortMode.None);

            yield break;
        }

        public override void OnInitializeMelon()
        {
            cfg = MelonPreferences.CreateCategory("M2Extended");
            M2Ext.Config(cfg);

            module_manager = new ModuleManager("M2Ext");

            module_manager.Add("Assets", new Assets());
            module_manager.Add("M2Ext", new M2Ext());

            PresetManager.LoadAllPresets();

            //M2PresetTemplate template = new M2PresetTemplate();
            //string toml_string = TomletMain.TomlStringFrom(template);

            //File.WriteAllText(Path.Combine(MelonEnvironment.ModsDirectory + "/M2Extended/Presets", "template.cfg"), toml_string);
        }

        public override void OnSceneWasLoaded(int build_index, string scene_name)
        {
            if (Util.MenuScreens.Contains(scene_name))
            {
                module_manager.LoadAllStaticAssets();
            }

            if (Util.MenuScreensWithLoader.Contains(scene_name)) return;

            valid_scene_count++;

            if (valid_scene_count == 1)
            {
                module_manager.UnloadAllDynamicAssets();
            }

            if (valid_scene_count == 2)
            {
                module_manager.LoadAllDynamicAssets();
                StateController.RunOrDefer(GameState.PlayerReady, new GameStateEventHandler(OnGameReady), GameStatePriority.Medium);
                StateController.RunOrDefer(GameState.PlayerReady, new GameStateEventHandler(M2Ext.Convert), GameStatePriority.Medium);
                StateController.RunOrDefer(GameState.GameReady, new GameStateEventHandler(Ammo.SetupEraOptimizations), GameStatePriority.Lowest);
                EFP.Init();
                valid_scene_count = 0;
            }
        }
    }
}
