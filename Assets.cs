using System.IO;
using System.Linq;
using GHPC.Camera;
using GHPC.Equipment;
using GHPC.Vehicle;
using GHPC.Weaponry;
using MelonLoader.Utils;
using ModUtil;
using UnityEngine;
using UnityEngine.UI;
using VanillaAssetUtil.AssetUtil;

namespace M2BradleyExtended
{
    internal sealed class Assets : Module
    {
        internal static Mesh m2_bradley_smr_cleaned;
        internal static Mesh m2_bradley_smr_cleaned_enhanced;
        internal static Mesh m2_bradley_smr_cleaned_enhanced_ibas;
        internal static Mesh m2_bradley_smr_cleaned_ibas;
        internal static Mesh m2_bradley_smr_cleaned_sheridan;
        internal static Mesh m2_bradley_hull_side_modified;
        internal static Mesh m2_bradley_hull_side_applique_modified;
        internal static GameObject m2a2_armour_kit;
        internal static GameObject m2_sheridan_kit;

        internal static GameObject ibas_hud;
        internal static TMPro.TMP_FontAsset ibas_font;

        internal static GameObject javelin_hud;
        internal static GameObject javelin_mode_hud;

        internal static ArmorCodexScriptable US_generic_hhs;

        internal static AmmoCodexScriptable m791_round_codex;
        internal static AmmoCodexScriptable m792_round_codex;
        //internal static AmmoClipCodexScriptable m791_70_clip_codex;
        //internal static AmmoClipCodexScriptable m791_50_clip_codex;
        //internal static AmmoClipCodexScriptable m791_230_clip_codex;

        internal static AmmoCodexScriptable itow_round_codex;

        internal static AmmoCodexScriptable atow_round_codex;

        internal static AmmoCodexScriptable br412d_round_codex;

        internal static Material flir_blit_mat_green;

        internal static GameObject muzzle_flash_125;

        internal static GameObject m913_prefab;

        internal static GameObject airburst_text_ui;

        internal static FMOD.Sound xm913_shot_interior;

        private static AssetBundle m2_extended_assets;
        private static AssetBundle sheridan_kit_assets;
        private static AssetBundle towff_assets;
        private static AssetBundle m913_bundle;

        public override void LoadStaticAssets()
        {
            IBAS.Init();

            m2_extended_assets = AssetBundle.LoadFromFile(Path.Combine(MelonEnvironment.ModsDirectory + "/M2Extended", "m2assets"));
            sheridan_kit_assets = AssetBundle.LoadFromFile(Path.Combine(MelonEnvironment.ModsDirectory + "/M2Extended", "sheridan_kit"));
            towff_assets = AssetBundle.LoadFromFile(Path.Combine(MelonEnvironment.ModsDirectory + "/M2Extended", "towff"));
            m913_bundle = AssetBundle.LoadFromFile(Path.Combine(MelonEnvironment.ModsDirectory + "/M2Extended/m913"));

            m2_bradley_smr_cleaned = m2_extended_assets.LoadAsset<Mesh>("m2_smr_clean.asset");
            m2_bradley_smr_cleaned_enhanced = m2_extended_assets.LoadAsset<Mesh>("m2_smr_clean_enhanced.asset");

            m2_bradley_smr_cleaned_enhanced_ibas = m2_extended_assets.LoadAsset<Mesh>("m2_smr_clean_enhanced_ibas.asset");
            m2_bradley_smr_cleaned_ibas = m2_extended_assets.LoadAsset<Mesh>("m2_smr_clean_ibas.asset");

            m2_bradley_hull_side_modified = m2_extended_assets.LoadAsset<Mesh>("Hull_Sides_Alu_7039_mod.asset");
            m2_bradley_hull_side_applique_modified = m2_extended_assets.LoadAsset<Mesh>("Hull_Sides_Hard_Steel_0_25_.007_mod.asset");

            m2a2_armour_kit = m2_extended_assets.LoadAsset<GameObject>("m2a2 kit.prefab");
            Transform m2a2_armour = m2a2_armour_kit.transform.Find("armour");
            Util.CreateUniformArmour(m2a2_armour.Find("turret/turret").gameObject, "addon turret plate", 25.4f, 25.4f, US_generic_hhs);
            Util.CreateUniformArmour(m2a2_armour.Find("turret/mantlet").gameObject, "addon mantlet plate", 25.4f, 25.4f, US_generic_hhs);
            Util.CreateUniformArmour(m2a2_armour.Find("turret/turret/bustle").gameObject, "turret bustle rack", 5f, 5);

            Util.CreateUniformArmour(m2a2_armour.Find("hull/ufp").gameObject, "addon upper glacis plate", 25.4f, 25.4f, US_generic_hhs);
            Util.CreateUniformArmour(m2a2_armour.Find("hull/lfp").gameObject, "addon lower glacis plate", 25.4f, 25.4f, US_generic_hhs);
            Util.CreateUniformArmour(m2a2_armour.Find("hull/turret ring").gameObject, "addon turret collar", 25.4f, 25.4f, US_generic_hhs);

            Util.CreateUniformArmour(m2a2_armour.Find("hull/troop plate").gameObject, "addon hull side plate", 10f, 10f, US_generic_hhs);
            Util.CreateUniformArmour(m2a2_armour.Find("hull/upper side").gameObject, "addon side plate", 25.4f, 25.4f, US_generic_hhs);
            Util.CreateUniformArmour(m2a2_armour.Find("hull/middle side").gameObject, "addon side plate", 25.4f, 25.4f, US_generic_hhs);
            Util.CreateUniformArmour(m2a2_armour.Find("hull/lower side").gameObject, "addon side plate", 25.4f, 25.4f, US_generic_hhs);
            Util.CreateUniformArmour(m2a2_armour.Find("hull/mounting brackets").gameObject, "mounting bracket", 6f, 6f, US_generic_hhs);

            Util.SetupFLIRShaders(m2a2_armour_kit);

            m2_bradley_smr_cleaned_sheridan = sheridan_kit_assets.LoadAsset<Mesh>("m2_smr_clean_sheridan.asset");
            m2_sheridan_kit = sheridan_kit_assets.LoadAsset<GameObject>("sheridan kit.prefab");

            ibas_hud = m2_extended_assets.LoadAsset<GameObject>("ibas hud.prefab");

            javelin_hud = towff_assets.LoadAsset<GameObject>("javelin hud");
            javelin_mode_hud = towff_assets.LoadAsset<GameObject>("javelin mode hud");

            m913_prefab = m913_bundle.LoadAsset<GameObject>("m913.prefab");
            Util.SetupFLIRShaders(m913_prefab);

            US_generic_hhs = ScriptableObject.CreateInstance<ArmorCodexScriptable>();
            US_generic_hhs.name = "us gen hhs";
            ArmorType hhs = new ArmorType();
            hhs.BHN = 389f;
            hhs.CanRicochet = true;
            hhs.CanShatterLongRods = true;
            hhs.Name = "High hardness steel";
            hhs.NormalizesHits = true;
            hhs.RhaeMultiplierCe = 1f;
            hhs.RhaeMultiplierKe = 1f;
            hhs.SpallAngleMultiplier = 1f;
            hhs.SpallPowerMultiplier = 1f;
            hhs.ThicknessSource = ArmorType.RhaSource.BHN;
            US_generic_hhs.ArmorType = hhs;

            airburst_text_ui = new GameObject("airburst text");
            Transform transform = airburst_text_ui.transform;
            CanvasRenderer canvas_rend = airburst_text_ui.AddComponent<CanvasRenderer>();

            Text ab_text = airburst_text_ui.AddComponent<Text>();
            ab_text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            ab_text.fontSize = 14;
            ab_text.text = "Airburst";

            RectTransform rect_transform = (RectTransform)canvas_rend.transform;
            rect_transform.anchorMin = Vector2.zero;
            rect_transform.anchorMax = Vector2.zero;

            var corSystem = FMODUnity.RuntimeManager.CoreSystem;

            corSystem.createSound(
                Path.Combine(MelonEnvironment.ModsDirectory + "/M2Extended", "gun_m913_interior.wav"), 
                FMOD.MODE._3D_IGNOREGEOMETRY, out xm913_shot_interior);
            xm913_shot_interior.set3DMinMaxDistance(300f, 550f);

            //m791_70_clip_codex = Resources.FindObjectsOfTypeAll<AmmoClipCodexScriptable>().Where(o => o.name == "clip_M791_70rd_load").First();
            //m791_50_clip_codex = Resources.FindObjectsOfTypeAll<AmmoClipCodexScriptable>().Where(o => o.name == "clip_M791_50rd_box").First();
            //m791_230_clip_codex = Resources.FindObjectsOfTypeAll<AmmoClipCodexScriptable>().Where(o => o.name == "clip_M791_230rd_load").First();
            //atow_round_codex = Resources.FindObjectsOfTypeAll<AmmoCodexScriptable>().Where(o => o.name == "ammo_TOW").First();

            //br412d_round_codex = Resources.FindObjectsOfTypeAll<AmmoCodexScriptable>().Where(o => o.name == "ammo_BR-412D").First();

            //GameObject t64 = Resources.FindObjectsOfTypeAll<Vehicle>().Where(o => o.name == "T64A 1981").First().gameObject;
            //GameObject _125mm_muzzle_flash = t64.transform.Find("---MAIN GUN SCRIPTS---/125mm Gun 2A46M/GameObject/105mm Muzzle Flash").gameObject;
            //_125mm_muzzle_flash.SetActive(false);
            //muzzle_flash_125 = GameObject.Instantiate(t64.transform.Find("---MAIN GUN SCRIPTS---/125mm Gun 2A46M/GameObject/105mm Muzzle Flash").gameObject);
            //_125mm_muzzle_flash.SetActive(true);
        }

        public override void LoadDynamicAssets()
        {
            if (!AssetUtilApi.VehicleInMission("M2 Bradley") && !AssetUtilApi.VehicleInMission("M2 Bradley(AP heavy belt temp) Variant")) return;

            AssetUtilApi.LoadVanillaVehicle("M2BRADLEY"); // force load the codices immediately
            m791_round_codex = Resources.FindObjectsOfTypeAll<AmmoCodexScriptable>().Where(o => o.name == "ammo_25mm_M791_APDS").First();
            m792_round_codex = Resources.FindObjectsOfTypeAll<AmmoCodexScriptable>().Where(o => o.name == "ammo_25mm_M792_HE").First();
            itow_round_codex = Resources.FindObjectsOfTypeAll<AmmoCodexScriptable>().Where(o => o.name == "ammo_I-TOW").First();
            Ammo.Init();

            Vehicle m60a3 = AssetUtilApi.LoadVanillaVehicle("M60A3TTS", temp: true);
            flir_blit_mat_green = m60a3.transform.Find("Turret Scripts/Sights/FLIR").GetComponent<CameraSlot>().FLIRBlitMaterialOverride;

            ibas_font = Resources.FindObjectsOfTypeAll<TMPro.TMP_FontAsset>().Where(o => o.name == "VCR_OSD_MONO_1 green").First();

            foreach (TMPro.TextMeshProUGUI text in ibas_hud.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true))
            {
                text.font = ibas_font;
            }

            foreach (TMPro.TextMeshProUGUI text in javelin_hud.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true))
            {
                text.font = ibas_font;
            }

            foreach (TMPro.TextMeshProUGUI text in javelin_mode_hud.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true))
            {
                text.font = ibas_font;
            }          
        }
    }
}
