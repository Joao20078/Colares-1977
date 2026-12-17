using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.IO;
namespace Colares.EditorTools {
public static class AmazonAudioSetup09 {
 const string Folder="Assets/Colares/Generated/RC09";
 static AudioClip Clip(string name,int mode,float seconds){
  string path=Folder+"/"+name+".wav";
  const int rate=22050;int n=(int)(seconds*rate);
  var rng=new System.Random(1977+mode);float low=0,slow=0;
  using(var stream=new MemoryStream())using(var w=new BinaryWriter(stream)){
   w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));w.Write(36+n*2);w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));w.Write(16);w.Write((short)1);w.Write((short)1);w.Write(rate);w.Write(rate*2);w.Write((short)2);w.Write((short)16);w.Write(System.Text.Encoding.ASCII.GetBytes("data"));w.Write(n*2);
   for(int i=0;i<n;i++){
    float t=i/(float)rate,noise=(float)rng.NextDouble()*2-1;low=Mathf.Lerp(low,noise,.045f);slow=Mathf.Lerp(slow,noise,.004f);
    float fade=Mathf.Min(1,Mathf.Min(t,seconds-t)*8),s=0;
    if(mode==0){float chirp=Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*5.3f)),12);s=low*.18f+Mathf.Sin(t*4200*6.283f+Mathf.Sin(t*17)*3)*chirp*.055f;}
    if(mode==1)s=low*(.35f+.15f*Mathf.Sin(t*1.7f))+slow*.45f;
    if(mode==2)s=noise*.12f+low*.2f;
    if(mode==3)s=(low*.9f+noise*.15f)*Mathf.Exp(-t*16);
    if(mode==4)s=slow*2.2f*Mathf.Exp(-t*.65f)+low*.18f*Mathf.Exp(-t);
    if(mode==5)s=(Mathf.Sin(t*57*6.283f+Mathf.Sin(t*3)*2)+Mathf.Sin(t*83*6.283f))*.09f*Mathf.Sin(Mathf.PI*t/seconds);
    w.Write((short)(Mathf.Clamp(s*fade,-1,1)*32767));
   }
   File.WriteAllBytes(path,stream.ToArray());
  }
  AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
 }
 [MenuItem("Colares/RC09.0 - Install Immersive Audio")]
 public static void Upgrade(){
  var scene=SceneManager.GetActiveScene();
  if(string.IsNullOrEmpty(scene.path)||GameObject.Find("RC03 Amazon village")==null){Debug.LogWarning("Open a saved Amazon World scene.");return;}
  if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC09");
  string copy=AssetDatabase.GenerateUniqueAssetPath(Folder+"/AmazonWorld_RC09.unity");
  if(!EditorSceneManager.SaveScene(scene,copy,true))return;scene=EditorSceneManager.OpenScene(copy);
  var old=GameObject.Find("RC09 Immersive Audio");if(old!=null)Object.DestroyImmediate(old);
  var a=new GameObject("RC09 Immersive Audio").AddComponent<Colares.AmazonAudio09>();
  a.forest=Clip("Forest",0,18);a.river=Clip("River",1,12);a.rain=Clip("Rain",2,10);a.step=Clip("Footstep",3,.45f);a.thunder=Clip("Thunder",4,6);a.signal=Clip("UnknownSignal",5,5);
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC09 audio installed: "+copy);
 }
}
}
