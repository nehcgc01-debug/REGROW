using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Regrow;
public static class RegrowTestMenu {
 [MenuItem("Tools/REGROW/Run Smoke Test")]
 static void Run(){if(EditorApplication.isPlaying){Debug.LogWarning("Stop Play mode first.");return;}if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");EditorApplication.playModeStateChanged+=Started;EditorApplication.isPlaying=true;}
 static void Started(PlayModeStateChange state){if(state!=PlayModeStateChange.EnteredPlayMode)return;EditorApplication.playModeStateChanged-=Started;new GameObject("REGROW smoke tests").AddComponent<RegrowSmokeTest>();}
}
