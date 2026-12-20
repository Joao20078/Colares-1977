using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class RadioSetup29 {
 [MenuItem("Colares/RC29.2 - Install Radio Broadcasts")]
 public static void Install(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC03 Amazon village"))return;
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC292";if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC292");
 var path=AssetDatabase.GenerateUniqueAssetPath(folder+"/AmazonWorld_RC292.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var clips=new AudioClip[3];for(int i=0;i<3;i++)clips[i]=Resources.Load<AudioClip>("Colares/Radio/boletim_0"+(i+1));
 int count=0;foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)){if(t.gameObject.scene!=scene||t.name!="Period radio"&&!t.name.Equals("Radio",System.StringComparison.OrdinalIgnoreCase))continue;var radio=t.GetComponent<Colares.RadioBroadcast29>();if(!radio)radio=t.gameObject.AddComponent<Colares.RadioBroadcast29>();radio.broadcasts=clips;radio.staticNoise=Resources.Load<AudioClip>("Colares/Radio/estatica");count++;}
 if(!Object.FindFirstObjectByType<Colares.RadioInteraction29>())new GameObject("RC29 Radio interaction").AddComponent<Colares.RadioInteraction29>();
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("RC29.2 radios installed: "+count+" | "+path);
 }
}
}