#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.XR.Management;

[InitializeOnLoad]
public static class ConfigureVrProject
{
    private const string OpenXrLoaderType = "UnityEngine.XR.OpenXR.OpenXRLoader";

    static ConfigureVrProject()
    {
        EditorApplication.delayCall += ConfigureOnceAfterReload;
    }

    [MenuItem("Tools/VR Laboratory/Configure OpenXR")]
    public static void ConfigureOpenXr()
    {
        AssignOpenXrLoader(BuildTargetGroup.Standalone);
        AssignOpenXrLoader(BuildTargetGroup.Android);
        AssetDatabase.SaveAssets();
        Debug.Log("VR Laboratory: OpenXR configuration applied for Standalone and Android.");
    }

    private static void ConfigureOnceAfterReload()
    {
        if (SessionState.GetBool("VRLaboratory.OpenXRConfigured", false))
            return;

        SessionState.SetBool("VRLaboratory.OpenXRConfigured", true);
        ConfigureOpenXr();
    }

    private static void AssignOpenXrLoader(BuildTargetGroup buildTargetGroup)
    {
        XRGeneralSettings generalSettings = XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(buildTargetGroup);
        if (generalSettings == null || generalSettings.AssignedSettings == null)
        {
            Debug.LogWarning("VR Laboratory: XR settings were not found for " + buildTargetGroup + ". Open Project Settings > XR Plugin Management if Unity has not generated them yet.");
            return;
        }

        XRManagerSettings managerSettings = generalSettings.AssignedSettings;
        XRPackageMetadataStore.AssignLoader(managerSettings, OpenXrLoaderType, buildTargetGroup);
        generalSettings.InitManagerOnStart = true;
        EditorUtility.SetDirty(generalSettings);
        EditorUtility.SetDirty(managerSettings);
    }
}
#endif
