using System;
using System.Collections.Generic;
using UnityEngine;

namespace Colares {
 public sealed class VillageSet159:ScriptableObject {
  public Mesh[] clothes,tables;
  public Mesh frame,glass,record;
  public Mesh sprig,package,compass;
  public Material paint,glow;

  // The resource holds only shared meshes. Transforms and timers belong to the current scene.
  internal sealed class Houses {
   readonly List<Transform> linen=new();
   readonly List<Quaternion> bindings=new();
   readonly List<MeshRenderer> fires=new();
   readonly List<float> seeds=new();
   readonly MaterialPropertyBlock flame=new();
   static readonly int Tint=Shader.PropertyToID("_BaseColor");
   static readonly string[] headlines={"A conta de pilhas","No verso da encomenda","Café para três"};
   static readonly string[] entries={
    "Casa de Raimundo   /   Duas pilhas grandes, uma lâmpada de escala. No verso, ele desenhou a posição do ponteiro.\n\n“Chiou na faixa toda. Troquei as pilhas. Chiou de novo.” A hora foi apagada duas vezes.",
    "Casa do lado do rio   /   A lápis, no papel de embrulho\n\n“Deixar a corda seca na varanda. Bento vai buscar antes de encher.” Alguém riscou “antes” e escreveu “depois”. O bilhete não diz quem saiu na canoa.",
    "Casa de Celina   /   Do lado da lista de mantimentos\n\n“Duas xícaras na mesa, outra no batente. A visita saiu quando apagou a luz.” No canto, a mesma sintonia do rádio de Raimundo. Celina teria ouvido o ruído de casa?"
   };
   float next;
   public Houses(VillageSet159 set,Transform street,OptionalArchive68 book){
    int layer=LayerMask.NameToLayer("Detalhes da vila");
    MeshRenderer Place(Transform parent,string label,Mesh shape,Vector3 p,Material mat){
     var obj=new GameObject(label);
     if(layer>=0)obj.layer=layer;
     obj.transform.SetParent(parent,false);obj.transform.localPosition=p;
     obj.AddComponent<MeshFilter>().sharedMesh=shape;
     var renderer=obj.AddComponent<MeshRenderer>();renderer.sharedMaterial=mat;
     return renderer;
    }
    foreach(string root in new[]{"RC1271 World details","RC1183 Household details"}){
     var lots=GameObject.Find(root);
     if(!lots)continue;
     foreach(Transform lot in lots.transform){
     bool across=lot.name.StartsWith("Yard ",StringComparison.Ordinal);
     if(!across&&!lot.name.StartsWith("Household detail ",StringComparison.Ordinal))continue;
     int pattern=Mathf.Abs(Mathf.RoundToInt(lot.position.z*2.7f+lot.position.x));
     int prior=lot.childCount;
     for(int j=0;j<prior;j++){
      Transform flat=lot.GetChild(j);
      if(flat.name!="Hanging laundry")continue;
      var original=across?flat.Find("Cotton cloth"):flat;
      if(!original||!original.TryGetComponent<MeshRenderer>(out var old))continue;
      var p=flat.localPosition;p.y=across?1.85f:1.8f;
      int slot=Mathf.RoundToInt((across?p.z/.7f:p.x*1.84f)+1.5f);
      var obj=Place(lot,"Roupa ao vento",set.clothes[(pattern+slot*3)%set.clothes.Length],p,set.paint);
      linen.Add(obj.transform);old.enabled=false;
      bindings.Add(across?Quaternion.Euler(0,90,0):Quaternion.identity);
      obj.transform.localRotation=bindings[^1];
      if(original.TryGetComponent<Collider>(out var block))block.enabled=false;
     }
     }
    }
    bool append=book&&book.documents.Length==8&&book.titles.Length==8&&book.notes.Length==8;
    var extras=new Transform[3];
    foreach(Transform home in street){
     Transform room=home.Find("RC06 Interior");
     if(!room||!home.name.StartsWith("Casa ")||!int.TryParse(home.name.Substring(5),out int id))continue;
     int kind=id==2||id==6||id==12?0:id==3||id%3==1?1:2;
     int side=home.Find("RC82 Period props/1970s bicycle")||id==2?-1:id%2==0?1:-1;
     Place(home,"Varanda em uso",set.tables[kind],new Vector3(1.97f*side,.788f,kind==0?-4.43f:-4.14f),set.paint);
     var chain=new Vector3(-1.21f*side,2.305f,-4.539f);
     // Reuse the porch light and its existing shadow budget. The old glass is a solid cube.
     var socket=home.Find("Warm lantern");
     if(socket&&socket.TryGetComponent<Light>(out var bulb)){
      socket.localPosition=chain+Vector3.down*.064f;
      bulb.color=new Color(1,.656f,.331f);
      bulb.intensity=3.25f;bulb.range=5.15f;
      var block=home.Find("Lantern glass");
      if(block&&block.TryGetComponent<Renderer>(out var obsolete))obsolete.enabled=false;
     }
     Place(home,"Lampião de querosene",set.frame,chain,set.paint);
     var fire=Place(home,"Pavio",set.glass,chain,set.glow);
     fire.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
     fires.Add(fire);seeds.Add(WindowSeed(home.position));
     if(append&&id>=1&&id<=3){
      var table=room.Find("Dining table");
      // The fishing family's table faces the door. Keep the note on
      // the aisle side instead of between the radio and the shutters.
      var offset=id==2?new Vector3(.519f,.82f,-.217f):new Vector3(-.519f,.82f,.25f);
      var card=Place(table?table:room,"Bilhete de casa",set.record,
       table?offset:new Vector3(1.131f,.82f,1.15f),set.paint);
      card.gameObject.layer=0;
      card.transform.localRotation=Quaternion.Euler(0,12f*id-21,0);
      var hit=card.gameObject.AddComponent<BoxCollider>();
      hit.size=new(.335f,.043f,.229f);
      extras[id-1]=card.transform;
     }
    }
    if(append&&Array.TrueForAll(extras,t=>t)){
     Array.Resize(ref book.documents,11);Array.Copy(extras,0,book.documents,8,3);
     Array.Resize(ref book.titles,11);Array.Copy(headlines,0,book.titles,8,3);
     Array.Resize(ref book.notes,11);Array.Copy(entries,0,book.notes,8,3);
    }
   }
   public static float WindowSeed(Vector3 p)=>Mathf.Repeat(Mathf.Floor((p.z+74)/18)*.618f+(p.x<0?.39f:.08f),1);
   public static float Power(float day,float phase,Vector3 p){
    float on=Mathf.SmoothStep(0,1,Mathf.Clamp01((.79f-.21f*phase-day)*4.16f));
    return on*AnomalyDirector.Lamp(p)*(.966f+.034f*Mathf.Sin(Time.time*4.3f+phase*18));
   }
   public void Tick(float day,float wind,Camera eye){
    if(Time.time<next)return;
    next=Time.time+.065f;
    for(int i=0;i<fires.Count;i++){
     var r=fires[i];if(!r)continue;
     float k=Power(day,seeds[i],r.transform.position);
     flame.SetColor(Tint,Color.Lerp(new Color(.33f,.26f,.18f),new Color(1.85f,.806f,.287f),k));
     r.SetPropertyBlock(flame);
    }
    float gust=(3+wind*14)*(1-.92f*AnomalyDirector.Hush);
    for(int i=0;i<linen.Count;i++){
     var t=linen[i];if(!t||eye&&(eye.transform.position-t.position).sqrMagnitude>38*38)continue;
     float a=Time.time*1.97f+t.position.z*.63f+i*.37f;
     t.localRotation=bindings[i]*Quaternion.Euler(gust*(.53f+.48f*Mathf.Sin(a)+.24f*Mathf.Sin(a*2.3f)),1.8f*Mathf.Sin(a*1.24f),0);
    }
   }
  }
 }
}
