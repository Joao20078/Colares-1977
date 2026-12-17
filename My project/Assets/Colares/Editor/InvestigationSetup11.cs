using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
namespace Colares.EditorTools {
public static class InvestigationSetup11 {
 [MenuItem("Colares/RC11.0 - Install Investigation Campaign")]
 public static void Upgrade(){
 var scene=SceneManager.GetActiveScene();
 if(string.IsNullOrEmpty(scene.path)||GameObject.Find("RC03 Amazon village")==null){Debug.LogWarning("Open a saved Amazon World scene.");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC11";
 if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC11");
 string copy=AssetDatabase.GenerateUniqueAssetPath(folder+"/AmazonWorld_RC11.unity");
 if(!EditorSceneManager.SaveScene(scene,copy,true))return;scene=EditorSceneManager.OpenScene(copy);
 var old=GameObject.Find("RC11 Investigation");if(old!=null)Object.DestroyImmediate(old);
 var root=new GameObject("RC11 Investigation");var system=root.AddComponent<Colares.Investigation11>();
 system.titles=new[]{"Carta de chegada","Anotacao do pescador","Registro do radio","Bilhete da capela","Mapa da floresta","Fotografia do horizonte","Relato do cais","Ultima anotacao"};
 system.descriptions=new[]{"Miguel chega a Colares para investigar relatos incomuns.","Um pescador descreve uma luz silenciosa sobre a agua.","O receptor perdeu o sinal durante o fenomeno.","Uma testemunha marcou a capela como ponto de encontro.","Um caminho na mata foi assinalado a lapis.","Uma fotografia indistinta mostra um brilho distante.","Os relatos divergem sobre a origem da luz.","Miguel decide continuar a investigacao na noite seguinte."};
 system.evidence=new Transform[8];
 var shader=GraphicsSettings.currentRenderPipeline!=null?Shader.Find("Universal Render Pipeline/Lit"):Shader.Find("Standard");
 if(shader==null)shader=Shader.Find("Unlit/Color");
 var mat=new Material(shader);mat.color=new Color(.85f,.72f,.45f);
 AssetDatabase.CreateAsset(mat,AssetDatabase.GenerateUniqueAssetPath(folder+"/EvidencePaper.mat"));
 for(int i=0;i<8;i++){
 var stand=GameObject.CreatePrimitive(PrimitiveType.Cube);stand.name="Evidence stand "+i;stand.transform.SetParent(root.transform,false);stand.transform.position=new Vector3(i%2==0?-3:3,.45f,-63+i*18);stand.transform.localScale=new Vector3(.65f,.9f,.65f);
 var item=GameObject.CreatePrimitive(PrimitiveType.Cube);item.name=system.titles[i];item.transform.SetParent(root.transform,false);item.transform.position=stand.transform.position+Vector3.up*.48f;item.transform.localScale=new Vector3(.32f,.035f,.42f);item.GetComponent<Renderer>().sharedMaterial=mat;Object.DestroyImmediate(item.GetComponent<Collider>());system.evidence[i]=item.transform;
 }
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC11 investigation installed: "+copy);
 }
}
}
