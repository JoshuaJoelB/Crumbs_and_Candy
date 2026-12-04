#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/// <summary>
/// Applies the shared dark-fairytale URP post-processing look to every gameplay scene.
/// Re-runnable: profiles and volumes are updated in place, never duplicated.
/// </summary>
public static class FairytalePostProcessingSetup
{
    private const string SettingsDir = "Assets/Assets/Settings";
    private const string VolumesDir = SettingsDir + "/Volumes";
    private const string BaseProfilePath = SettingsDir + "/DefaultVolumeProfile.asset";
    private const string MainMenuPath = "Assets/Assets/Scenes/MainMenu.unity";
    private const string MainMenuProfilePath = VolumesDir + "/Fairytale_MainMenu.asset";

    private enum Mood { TealNight, TwilightViolet, CrimsonPlum }

    private struct MoodValues
    {
        public Color colorFilter;
        public float temperature;
        public float tint;
        public Color splitShadows;
        public Color splitHighlights;
        public float splitBalance;
        public Vector4 smhShadows;
        public Vector4 smhMidtones;
        public Vector4 smhHighlights;
        public float contrast;
        public float saturation;
        public float bloomIntensity;
        public float bloomThreshold;
        public float bloomScatter;
        public float vignetteIntensity;
        public float vignetteSmoothness;
        public float postExposure;
        public Color fogColor;
    }

    private struct SceneEntry
    {
        public readonly string path;
        public readonly Mood mood;
        public readonly float fogDensity;

        public SceneEntry(string path, Mood mood, float fogDensity)
        {
            this.path = path;
            this.mood = mood;
            this.fogDensity = fogDensity;
        }
    }

    private static readonly SceneEntry[] Scenes =
    {
        // Deep teal night
        new SceneEntry("Assets/Assets/Scenes/MainMenu.unity", Mood.TealNight, 0.010f),
        new SceneEntry("Assets/Assets/Scenes/ExplorationScene.unity", Mood.TealNight, 0.012f),
        new SceneEntry("Assets/Assets/Scenes/Shop.unity", Mood.TealNight, 0.014f),
        new SceneEntry("Assets/Assets/Scenes/Blacksmith.unity", Mood.TealNight, 0.014f),
        new SceneEntry("Assets/Assets/Scenes/Doll.unity", Mood.TealNight, 0.014f),

        // Twilight violet / candy woods
        new SceneEntry("Assets/Assets/Scenes/WITCH.unity", Mood.TwilightViolet, 0.014f),
        new SceneEntry("Assets/Assets/Scenes/WitchHouse.unity", Mood.TwilightViolet, 0.013f),
        new SceneEntry("Assets/Assets/Scenes/WillOWisp.unity", Mood.TwilightViolet, 0.015f),

        // Crimson-plum horror
        new SceneEntry("Assets/Assets/Scenes/Campfire.unity", Mood.CrimsonPlum, 0.016f),
        new SceneEntry("Assets/Assets/Scenes/Scarecrow.unity", Mood.CrimsonPlum, 0.015f),
        new SceneEntry("Assets/Assets/Scenes/Warewolf.unity", Mood.CrimsonPlum, 0.015f),
        new SceneEntry("Assets/Assets/Scenes/BattleScene/PorcelainDollBattleScene.unity", Mood.CrimsonPlum, 0.015f),
        new SceneEntry("Assets/Assets/Scenes/BattleScene/ScarecrowBattleScene.unity", Mood.CrimsonPlum, 0.015f),
        new SceneEntry("Assets/Assets/Scenes/BattleScene/WerewolfBattleScene.unity", Mood.CrimsonPlum, 0.015f),
        new SceneEntry("Assets/Assets/Scenes/BattleScene/WillOWispBattleScene.unity", Mood.CrimsonPlum, 0.015f),
        new SceneEntry("Assets/Assets/Scenes/BattleScene/WitchBattleScene.unity", Mood.CrimsonPlum, 0.015f)
    };

    [MenuItem("Tools/Fairytale Post Processing/Apply To All Scenes")]
    public static void Apply()
    {
        if (!AssetDatabase.IsValidFolder(VolumesDir))
            AssetDatabase.CreateFolder(SettingsDir, "Volumes");

        var teal = CreateOrUpdateProfile(VolumesDir + "/Fairytale_TealNight.asset", Mood.TealNight);
        var violet = CreateOrUpdateProfile(VolumesDir + "/Fairytale_TwilightViolet.asset", Mood.TwilightViolet);
        var crimson = CreateOrUpdateProfile(VolumesDir + "/Fairytale_CrimsonPlum.asset", Mood.CrimsonPlum);
        var baseProfile = CreateOrUpdateProfile(BaseProfilePath, Mood.TealNight, true);

        // The menu keeps ACES/bloom/vignette but drops the biome colour grade.
        var mainMenu = CreateOrUpdateProfile(MainMenuProfilePath, Mood.TealNight);
        NeutraliseProfile(mainMenu);

        // Both the global default and quality default share one clean baseline profile.
        foreach (var rpPath in new[] { SettingsDir + "/PC_RPAsset.asset", SettingsDir + "/Mobile_RPAsset.asset" })
        {
            var rp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(rpPath);
            if (rp == null) continue;
            rp.volumeProfile = baseProfile;
            EditorUtility.SetDirty(rp);
        }

        AssetDatabase.SaveAssets();

        var profiles = new Dictionary<Mood, VolumeProfile>
        {
            { Mood.TealNight, teal },
            { Mood.TwilightViolet, violet },
            { Mood.CrimsonPlum, crimson }
        };

        foreach (var entry in Scenes)
        {
            ApplyToScene(entry, entry.path == MainMenuPath ? mainMenu : profiles[entry.mood]);
            Debug.Log($"[Fairytale] {entry.path} -> {entry.mood}, fog {entry.fogDensity:F3}");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        int failures = VerifyAllScenes();
        if (failures > 0)
        {
            Debug.LogError($"[Fairytale] {failures} scene(s) failed verification.");
            if (Application.isBatchMode) EditorApplication.Exit(1);
        }
        else
        {
            Debug.Log("[Fairytale] Post-processing applied and verified on all scenes.");
        }
    }

    [MenuItem("Tools/Fairytale Post Processing/Verify All Scenes")]
    public static void Verify()
    {
        int failures = VerifyAllScenes();
        if (failures > 0 && Application.isBatchMode) EditorApplication.Exit(1);
    }

    private static int VerifyAllScenes()
    {
        int failures = 0;
        foreach (var entry in Scenes)
        {
            var scene = EditorSceneManager.OpenScene(entry.path, OpenSceneMode.Single);
            string problem = CheckScene(scene, entry.mood);
            if (problem == null)
                Debug.Log($"[Fairytale] OK {entry.path}");
            else
            {
                failures++;
                Debug.LogError($"[Fairytale] FAIL {entry.path}: {problem}");
            }
        }

        Debug.Log(failures == 0
            ? "[Fairytale] Verification passed."
            : $"[Fairytale] Verification failed on {failures} scene(s).");
        return failures;
    }

    private static void ApplyToScene(SceneEntry entry, VolumeProfile profile)
    {
        var scene = EditorSceneManager.OpenScene(entry.path, OpenSceneMode.Single);

        var volumes = Object.FindObjectsByType<Volume>(FindObjectsInactive.Include);
        var globals = new List<Volume>();
        foreach (var volume in volumes)
            if (volume.isGlobal) globals.Add(volume);

        Volume global;
        if (globals.Count == 0)
        {
            global = new GameObject("Global Volume").AddComponent<Volume>();
        }
        else
        {
            global = globals[0];
            // One global volume only: keep the first, disable any conflicting duplicates.
            for (int i = 1; i < globals.Count; i++)
                globals[i].enabled = false;
        }

        // A disabled GameObject means the profile never reaches the volume stack.
        global.gameObject.SetActive(true);
        global.isGlobal = true;
        global.priority = 0f;
        global.weight = 1f;
        global.sharedProfile = profile;
        EditorUtility.SetDirty(global);

        foreach (var camera in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include))
        {
            var data = camera.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            EditorUtility.SetDirty(data);
        }

        var moodValues = GetMoodValues(entry.mood);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = moodValues.fogColor;
        RenderSettings.fogDensity = entry.fogDensity;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static string CheckScene(Scene scene, Mood mood)
    {
        var volumes = Object.FindObjectsByType<Volume>(FindObjectsInactive.Include);
        Volume global = null;
        int globalCount = 0;
        foreach (var volume in volumes)
        {
            if (!volume.isGlobal || !volume.enabled) continue;
            globalCount++;
            global = volume;
        }

        if (globalCount != 1) return $"{globalCount} enabled global volumes";
        if (!global.gameObject.activeInHierarchy) return "global volume GameObject is disabled";
        if (global.sharedProfile == null) return "global volume profile is missing";

        string expected = scene.path == MainMenuPath ? MainMenuProfilePath : ProfilePath(mood);
        if (AssetDatabase.GetAssetPath(global.sharedProfile) != expected)
            return $"global volume uses {AssetDatabase.GetAssetPath(global.sharedProfile)}, expected {expected}";

        var cameras = Object.FindObjectsByType<Camera>(FindObjectsInactive.Include);
        if (cameras.Length == 0) return "no cameras found";
        foreach (var camera in cameras)
        {
            if (!camera.GetUniversalAdditionalCameraData().renderPostProcessing)
                return $"camera '{camera.name}' has post-processing disabled";
        }

        if (!RenderSettings.fog) return "fog disabled";
        return null;
    }

    private static string ProfilePath(Mood mood)
    {
        switch (mood)
        {
            case Mood.TwilightViolet: return VolumesDir + "/Fairytale_TwilightViolet.asset";
            case Mood.CrimsonPlum: return VolumesDir + "/Fairytale_CrimsonPlum.asset";
            default: return VolumesDir + "/Fairytale_TealNight.asset";
        }
    }

    private static VolumeProfile CreateOrUpdateProfile(string path, Mood mood, bool reset = false)
    {
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);
        }

        // The project's default profile shipped with URP test components (grain, CA, DOF, lens flare).
        // Rebuild it once; subsequent runs only update the clean baseline.
        if (reset && HasUnwantedComponents(profile)) ClearProfile(profile);

        var values = GetMoodValues(mood);

        var tonemapping = GetOrAdd<Tonemapping>(profile);
        tonemapping.active = true;
        Set(tonemapping.mode, TonemappingMode.ACES);

        var bloom = GetOrAdd<Bloom>(profile);
        bloom.active = true;
        Set(bloom.threshold, values.bloomThreshold);
        Set(bloom.intensity, values.bloomIntensity);
        Set(bloom.scatter, values.bloomScatter);
        Set(bloom.tint, Color.white);
        Set(bloom.highQualityFiltering, true);

        var vignette = GetOrAdd<Vignette>(profile);
        vignette.active = true;
        Set(vignette.color, Color.black);
        Set(vignette.center, new Vector2(0.5f, 0.5f));
        Set(vignette.intensity, values.vignetteIntensity);
        Set(vignette.smoothness, values.vignetteSmoothness);
        Set(vignette.rounded, false);

        var color = GetOrAdd<ColorAdjustments>(profile);
        color.active = true;
        Set(color.postExposure, values.postExposure);
        Set(color.contrast, values.contrast);
        Set(color.colorFilter, values.colorFilter);
        Set(color.hueShift, 0f);
        Set(color.saturation, values.saturation);

        var whiteBalance = GetOrAdd<WhiteBalance>(profile);
        whiteBalance.active = true;
        Set(whiteBalance.temperature, values.temperature);
        Set(whiteBalance.tint, values.tint);

        var splitToning = GetOrAdd<SplitToning>(profile);
        splitToning.active = true;
        Set(splitToning.shadows, values.splitShadows);
        Set(splitToning.highlights, values.splitHighlights);
        Set(splitToning.balance, values.splitBalance);

        var smh = GetOrAdd<ShadowsMidtonesHighlights>(profile);
        smh.active = true;
        Set(smh.shadows, values.smhShadows);
        Set(smh.midtones, values.smhMidtones);
        Set(smh.highlights, values.smhHighlights);
        Set(smh.shadowsStart, 0f);
        Set(smh.shadowsEnd, 0.3f);
        Set(smh.highlightsStart, 0.55f);
        Set(smh.highlightsEnd, 1f);

        // Keep the low-poly silhouette crisp: no grain, chromatic aberration or motion blur.
        if (profile.TryGet(out FilmGrain grain)) grain.active = false;
        if (profile.TryGet(out ChromaticAberration aberration)) aberration.active = false;
        if (profile.TryGet(out MotionBlur motionBlur)) motionBlur.active = false;

        EditorUtility.SetDirty(profile);
        return profile;
    }

    private static bool HasUnwantedComponents(VolumeProfile profile)
    {
        foreach (var component in profile.components)
        {
            if (component == null) continue;
            if (!(component is Tonemapping || component is Bloom || component is Vignette ||
                  component is ColorAdjustments || component is WhiteBalance ||
                  component is SplitToning || component is ShadowsMidtonesHighlights))
                return true;
        }
        return false;
    }

    private static void ClearProfile(VolumeProfile profile)
    {
        for (int i = profile.components.Count - 1; i >= 0; i--)
        {
            var component = profile.components[i];
            profile.components.RemoveAt(i);
            if (component == null) continue;
            AssetDatabase.RemoveObjectFromAsset(component);
            Object.DestroyImmediate(component, true);
        }

        EditorUtility.SetDirty(profile);
    }

    // Menu look: keep tone mapping, bloom and vignette, but drop the biome colour grade.
    private static void NeutraliseProfile(VolumeProfile profile)
    {
        var color = GetOrAdd<ColorAdjustments>(profile);
        Set(color.colorFilter, Color.white);
        Set(color.contrast, 0f);
        Set(color.saturation, 0f);

        var whiteBalance = GetOrAdd<WhiteBalance>(profile);
        Set(whiteBalance.temperature, 0f);
        Set(whiteBalance.tint, 0f);

        GetOrAdd<SplitToning>(profile).active = false;

        var smh = GetOrAdd<ShadowsMidtonesHighlights>(profile);
        Set(smh.shadows, Vector4.one);
        Set(smh.midtones, Vector4.one);
        Set(smh.highlights, Vector4.one);

        EditorUtility.SetDirty(profile);
    }

    private static T GetOrAdd<T>(VolumeProfile profile) where T : VolumeComponent
    {
        if (profile.TryGet(out T existing)) return existing;

        var component = profile.Add<T>();
        component.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
        AssetDatabase.AddObjectToAsset(component, profile);
        return component;
    }

    private static void Set<T>(VolumeParameter<T> parameter, T value)
    {
        parameter.overrideState = true;
        parameter.value = value;
    }

    private static MoodValues GetMoodValues(Mood mood)
    {
        switch (mood)
        {
            case Mood.TwilightViolet:
                return new MoodValues
                {
                    colorFilter = new Color(0.94f, 0.86f, 1.00f),
                    temperature = -4f,
                    tint = 8f,
                    splitShadows = new Color(0.24f, 0.14f, 0.38f),
                    splitHighlights = new Color(0.62f, 0.46f, 0.36f),
                    splitBalance = -6f,
                    smhShadows = new Vector4(0.90f, 0.82f, 1.06f, 0f),
                    smhMidtones = new Vector4(1f, 1f, 1f, 0f),
                    smhHighlights = new Vector4(1.05f, 0.97f, 0.92f, 0f),
                    contrast = 14f,
                    saturation = 13f,
                    bloomIntensity = 0.68f,
                    bloomThreshold = 0.95f,
                    bloomScatter = 0.70f,
                    vignetteIntensity = 0.25f,
                    vignetteSmoothness = 0.44f,
                    postExposure = 2.6f,
                    fogColor = new Color(0.150f, 0.105f, 0.210f)
                };

            case Mood.CrimsonPlum:
                return new MoodValues
                {
                    colorFilter = new Color(1.00f, 0.89f, 0.90f),
                    temperature = 4f,
                    tint = 5f,
                    splitShadows = new Color(0.30f, 0.10f, 0.16f),
                    splitHighlights = new Color(0.62f, 0.44f, 0.30f),
                    splitBalance = -8f,
                    smhShadows = new Vector4(1.02f, 0.80f, 0.86f, 0f),
                    smhMidtones = new Vector4(1f, 1f, 1f, 0f),
                    smhHighlights = new Vector4(1.07f, 0.97f, 0.88f, 0f),
                    contrast = 18f,
                    saturation = 12f,
                    bloomIntensity = 0.72f,
                    bloomThreshold = 0.95f,
                    bloomScatter = 0.68f,
                    vignetteIntensity = 0.27f,
                    vignetteSmoothness = 0.46f,
                    postExposure = 3.0f,
                    fogColor = new Color(0.150f, 0.070f, 0.095f)
                };

            default:
                return new MoodValues
                {
                    colorFilter = new Color(0.82f, 0.95f, 1.00f),
                    temperature = -8f,
                    tint = 4f,
                    splitShadows = new Color(0.14f, 0.30f, 0.36f),
                    splitHighlights = new Color(0.58f, 0.50f, 0.40f),
                    splitBalance = -12f,
                    smhShadows = new Vector4(0.85f, 0.98f, 1.05f, 0f),
                    smhMidtones = new Vector4(1f, 1f, 1f, 0f),
                    smhHighlights = new Vector4(1.04f, 0.99f, 0.94f, 0f),
                    contrast = 15f,
                    saturation = 10f,
                    bloomIntensity = 0.55f,
                    bloomThreshold = 1.00f,
                    bloomScatter = 0.65f,
                    vignetteIntensity = 0.24f,
                    vignetteSmoothness = 0.42f,
                    postExposure = 2.4f,
                    fogColor = new Color(0.105f, 0.150f, 0.185f)
                };
        }
    }
}
#endif
