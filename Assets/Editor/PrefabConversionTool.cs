using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class PrefabConversionTool
{
    private const string MenuPath = "Tools/StealthEscape/Convert to Matching Prefab";

    [MenuItem(MenuPath, true)]
    private static bool CanConvertSelected()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode &&
            PrefabStageUtility.GetCurrentPrefabStage() == null && Selection.gameObjects.Length > 0;
    }

    [MenuItem(MenuPath)]
    private static void ConvertSelected()
    {
        if (!CanConvertSelected())
        {
            return;
        }

        ConvertToPrefabInstanceSettings settings = new ConvertToPrefabInstanceSettings
        {
            objectMatchMode = ObjectMatchMode.ByHierarchy,
            recordPropertyOverridesOfMatches = true,
            componentsNotMatchedBecomesOverride = true,
            gameObjectsNotMatchedBecomesOverride = true
        };

        foreach (GameObject target in Selection.gameObjects)
        {
            if (EditorUtility.IsPersistent(target) || !target.scene.IsValid() || !target.scene.isLoaded ||
                target.transform.parent != null ||
                PrefabUtility.IsPartOfPrefabInstance(target))
            {
                Debug.LogWarning("Prefab変換の対象外です。", target);
                continue;
            }

            string prefabPath = $"Assets/Prefabs/{target.name}.prefab";

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                Debug.LogError("対応するPrefabが見つかりません。", target);
                continue;
            }

            PrefabUtility.ConvertToPrefabInstance(target, prefab, settings, InteractionMode.UserAction);

            Debug.Log($"{target.name}をPrefabに変換しました。", target);
        }
    }
}
