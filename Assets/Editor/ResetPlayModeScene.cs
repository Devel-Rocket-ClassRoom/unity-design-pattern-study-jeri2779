using UnityEditor;
using UnityEditor.SceneManagement;

public class ResetPlayModeScene
{
    [MenuItem("Tools/Reset Play Mode Start Scene")]
    static void Reset()
    {
        EditorSceneManager.playModeStartScene = null;
        EditorUtility.DisplayDialog("완료", "Play Mode 시작 씬이 초기화되었습니다.", "OK");
    }
}
