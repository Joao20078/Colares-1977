using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
namespace Colares.EditorTools {
public sealed class AnimationBuilder1292 : EditorWindow {
 AnimationClip idle,walk,talk,alert; string character="Resident"; float walkSpeed=1.4f;
 [MenuItem("Colares/RC129.2 - Advanced Animation System")]
 static void Open(){GetWindow<AnimationBuilder1292>("Animation Builder");}
 void OnGUI(){
 EditorGUILayout.HelpBox("Assign humanoid animation clips. Idle and Walk are required. Talk and Alert are optional. Configure looping on source clips.",MessageType.Info);
 character=EditorGUILayout.TextField("Character",character);
 idle=Clip("Idle",idle);walk=Clip("Walk",walk);talk=Clip("Talk",talk);alert=Clip("Alert",alert);
 walkSpeed=EditorGUILayout.Slider("Walk speed (m/s)",walkSpeed,.3f,3f);
 using(new EditorGUI.DisabledScope(!idle||!walk||EditorApplication.isPlayingOrWillChangePlaymode)){if(GUILayout.Button("Generate Animator Controller"))Build();}
 }
 AnimationClip Clip(string label,AnimationClip value){return (AnimationClip)EditorGUILayout.ObjectField(label,value,typeof(AnimationClip),false);}
 void Build(){
 foreach(var clip in new[]{idle,walk,talk,alert})if(clip&&!clip.humanMotion){EditorUtility.DisplayDialog("Colares","Clip is not humanoid: "+clip.name,"OK");return;}
 const string root="Assets/Colares/Generated";if(!AssetDatabase.IsValidFolder(root))AssetDatabase.CreateFolder("Assets/Colares","Generated");if(!AssetDatabase.IsValidFolder(root+"/RC1292"))AssetDatabase.CreateFolder(root,"RC1292");
 string safe=System.Text.RegularExpressions.Regex.Replace(character??"Resident",@"[^a-zA-Z0-9_-]","_");if(string.IsNullOrEmpty(safe))safe="Resident";
 string path=AssetDatabase.GenerateUniqueAssetPath(root+"/RC1292/"+safe+".controller");
 var c=AnimatorController.CreateAnimatorControllerAtPath(path);
 c.AddParameter("Speed",AnimatorControllerParameterType.Float);c.AddParameter("Talking",AnimatorControllerParameterType.Bool);c.AddParameter("Alert",AnimatorControllerParameterType.Bool);
 var sm=c.layers[0].stateMachine;
 var locomotion=c.CreateBlendTreeInController("Locomotion",out BlendTree tree);tree.blendType=BlendTreeType.Simple1D;tree.blendParameter="Speed";tree.useAutomaticThresholds=false;tree.AddChild(idle,0);tree.AddChild(walk,walkSpeed);sm.defaultState=locomotion;
 AnimatorState talking=null,alarmed=null;
 if(talk){talking=sm.AddState("Conversation");talking.motion=talk;var t=Link(locomotion,talking);t.AddCondition(AnimatorConditionMode.If,0,"Talking");t.AddCondition(AnimatorConditionMode.Less,.15f,"Speed");if(alert)t.AddCondition(AnimatorConditionMode.IfNot,0,"Alert");var end=Link(talking,locomotion);end.AddCondition(AnimatorConditionMode.IfNot,0,"Talking");var move=Link(talking,locomotion);move.AddCondition(AnimatorConditionMode.Greater,.2f,"Speed");}
 if(alert){alarmed=sm.AddState("Alert");alarmed.motion=alert;var t=Link(locomotion,alarmed);t.AddCondition(AnimatorConditionMode.If,0,"Alert");t.AddCondition(AnimatorConditionMode.Less,.15f,"Speed");if(talking){var interrupt=Link(talking,alarmed);interrupt.AddCondition(AnimatorConditionMode.If,0,"Alert");interrupt.AddCondition(AnimatorConditionMode.Less,.15f,"Speed");}var end=Link(alarmed,locomotion);end.AddCondition(AnimatorConditionMode.IfNot,0,"Alert");var move=Link(alarmed,locomotion);move.AddCondition(AnimatorConditionMode.Greater,.2f,"Speed");}
 EditorUtility.SetDirty(c);AssetDatabase.SaveAssets();Selection.activeObject=c;EditorGUIUtility.PingObject(c);Debug.Log("RC129.2 controller generated: "+path);
 }
 static AnimatorStateTransition Link(AnimatorState from,AnimatorState to){var t=from.AddTransition(to);t.hasExitTime=false;t.hasFixedDuration=true;t.duration=.18f;t.canTransitionToSelf=false;return t;}
}
}