using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
namespace Colares.EditorTools {
public static class StorySetup19 {
 [MenuItem("Colares/RC19.0 - Expand Investigation Story")]
 public static void Upgrade(){
 var scene=SceneManager.GetActiveScene();
 if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC18 World Expansion")||!Object.FindFirstObjectByType<Colares.Investigation11>()){Debug.LogWarning("Open RC18 campaign scene.");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC19";
 if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC19");
 string copy=AssetDatabase.GenerateUniqueAssetPath(folder+"/AmazonWorld_RC19.unity");if(!EditorSceneManager.SaveScene(scene,copy,true))return;scene=EditorSceneManager.OpenScene(copy);
 var old=GameObject.Find("RC19 Story Expansion");if(old)Object.DestroyImmediate(old);
 var root=new GameObject("RC19 Story Expansion");var s=root.AddComponent<Colares.StoryExpansion19>();s.original=Object.FindFirstObjectByType<Colares.Investigation11>();
 s.titles=new[]{"Registro do posto - distrito norte","Carta do comercio local","Caderno da capela","Bilhete na residencia norte","Mapa da trilha leste","Registro de observacao na floresta","Carta de uma testemunha","Relatorio final no posto"};
 s.notes=new[]{"Um registro ficticio descreve relatos recolhidos em novembro de 1977.","O comerciante anotou interrupcoes no fornecimento de energia.","O zelador registrou um brilho distante durante a noite.","Uma familia deixou um relato que contradiz os anteriores.","Um mapa indica uma clareira a leste da vila.","Miguel registra um sinal luminoso sem origem identificada.","Uma testemunha pede que seu nome seja preservado.","Miguel encerra seu relatorio sem atribuir uma causa definitiva aos acontecimentos."};
 var shader=GraphicsSettings.currentRenderPipeline!=null?Shader.Find("Universal Render Pipeline/Lit"):Shader.Find("Standard");if(!shader)shader=Shader.Find("Unlit/Color");
 var mat=new Material(shader);mat.color=new Color(.83f,.74f,.51f);AssetDatabase.CreateAsset(mat,AssetDatabase.GenerateUniqueAssetPath(folder+"/ArchivePaper.mat"));
 var positions=new[]{new Vector3(-11,1.02f,116),new Vector3(13,1.02f,116),new Vector3(1,1.02f,184),new Vector3(-17,1.02f,133),new Vector3(75,.8f,0),new Vector3(120,.8f,0),new Vector3(19,1.02f,145),new Vector3(-11,1.02f,115.6f)};
 s.clues=new Transform[positions.Length];
 for(int i=0;i<positions.Length;i++){
 if(i==4||i==5){var stand=GameObject.CreatePrimitive(PrimitiveType.Cube);stand.name="Field archive stand";stand.transform.SetParent(root.transform,false);stand.transform.position=positions[i]-Vector3.up*.42f;stand.transform.localScale=new Vector3(.65f,.8f,.65f);}
 var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=s.titles[i];o.transform.SetParent(root.transform,false);o.transform.position=positions[i];o.transform.localScale=new Vector3(.32f,.035f,.42f);o.GetComponent<Renderer>().sharedMaterial=mat;Object.DestroyImmediate(o.GetComponent<Collider>());s.clues[i]=o.transform;
 }
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC19 story expansion saved: "+copy);
 }
}
}
