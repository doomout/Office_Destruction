using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Office_Destruction.Editor
{
    public static class Office_DestructionSceneMenu
    {
        public const string ScenePath = "Assets/Office_Destruction/Scenes/Office_Destruction.unity";

        [MenuItem("Tools/Office_Destruction/Open Game Scene")]
        public static void Open()
        {
            if (EditorApplication.isPlaying) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(ScenePath);
            Debug.Log("Office_Destruction: press Play, click Game. WASD / Mouse / LMB / Space / 1,2,3. Esc pauses.");
        }
    }
}
