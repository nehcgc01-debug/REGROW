using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Regrow;
public static class RegrowProjectBuilder {
 [MenuItem("Tools/REGROW/Build Game")]
 public static void BuildGame(){
  if(Application.isPlaying){Debug.LogWarning("Stop Play mode before building.");return;}
  if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  foreach(var dir in new[]{"Assets/Scenes","Assets/Art/Placeholder","Assets/ScriptableObjects/Traits","Assets/Prefabs/Player","Assets/Prefabs/World","Assets/Prefabs/UI","Assets/Audio"})Directory.CreateDirectory(dir);
  ConfigureLayers();
  EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  LevelFactory.MakeArt();LevelFactory.Disc=SaveSprite(LevelFactory.Disc,"Circle");LevelFactory.Leaf=SaveSprite(LevelFactory.Leaf,"Leaf");LevelFactory.Square=SaveSprite(LevelFactory.Square,"Square");
  LevelFactory.Definitions=null;LevelFactory.MakeTraits();
  for(int i=0;i<4;i++){string path="Assets/ScriptableObjects/Traits/"+(TraitType)i+".asset";var existing=AssetDatabase.LoadAssetAtPath<TraitDefinition>(path);if(existing){EditorUtility.CopySerialized(LevelFactory.Definitions[i],existing);LevelFactory.Definitions[i]=existing;}else AssetDatabase.CreateAsset(LevelFactory.Definitions[i],path);}
  LevelFactory.Create();
  var p=Object.FindAnyObjectByType<PlayerController>();var material=p.GetComponent<Rigidbody2D>().sharedMaterial;string materialPath="Assets/Art/Placeholder/Frictionless.physicsMaterial2D";var saved=AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(materialPath);if(!saved){AssetDatabase.CreateAsset(material,materialPath);saved=material;}p.GetComponent<Rigidbody2D>().sharedMaterial=saved;
  PrefabUtility.SaveAsPrefabAsset(p.gameObject,"Assets/Prefabs/Player/Player.prefab");
  foreach(var node in Object.FindObjectsByType<RegrowthNode>(FindObjectsSortMode.None))PrefabUtility.SaveAsPrefabAsset(node.gameObject,"Assets/Prefabs/World/"+node.trait.type+"Node.prefab");
  PlayerSettings.companyName="Small Things Studio";PlayerSettings.productName="REGROW";PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.runInBackground=true;
  EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),"Assets/Scenes/Game.unity");EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/Game.unity",true)};
  AssetDatabase.SaveAssets();Debug.Log("REGROW: Game.unity built and connected. Press Play.");
 }
 static Sprite SaveSprite(Sprite source,string name){string path="Assets/Art/Placeholder/"+name+".png";if(AssetDatabase.Contains(source))return source;File.WriteAllBytes(path,source.texture.EncodeToPNG());AssetDatabase.ImportAsset(path);var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spritePixelsPerUnit=64;importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Sprite>(path);}
 static void ConfigureLayers(){var settings=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);var layers=settings.FindProperty("layers");string[] names={"Ground","Climbable","Water","Hazard","Player","Checkpoint"};for(int i=0;i<names.Length;i++)layers.GetArrayElementAtIndex(6+i).stringValue=names[i];settings.ApplyModifiedProperties();}
 [MenuItem("Tools/REGROW/Build Windows")]
 public static void BuildWindows(){
  const string scene="Assets/Scenes/Game.unity";
  const string output="Builds/Windows/REGROW.exe";
  Directory.CreateDirectory(Path.GetDirectoryName(output));
  var report=BuildPipeline.BuildPlayer(new[]{scene},output,BuildTarget.StandaloneWindows64,BuildOptions.None);
  var summary=report.summary;
  if(summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)
   throw new System.Exception("Windows build failed: "+summary.result);
  Debug.Log("REGROW WINDOWS BUILD OK | "+Application.unityVersion+" | errors="+summary.totalErrors+" warnings="+summary.totalWarnings+" | "+output);
 }
}
