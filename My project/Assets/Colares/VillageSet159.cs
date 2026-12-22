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
   readonly List<Transform> palms=new();
   readonly List<Quaternion> leaning=new();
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
    var parts=new Dictionary<string,Mesh>();
    foreach(var piece in Resources.LoadAll<Mesh>("Colares/Estuario161"))parts.Add(piece.name,piece);
    if(parts.Count==12&&parts.ContainsKey("Ramal")&&parts.ContainsKey("Sulcos")&&parts.ContainsKey("Estuario161")&&parts.ContainsKey("Pouso")){
     var region=new GameObject("Campos e margens").transform;
     Transform Plant(string shape,Vector3 pos,float yaw=0,float scale=1){
      var obj=Place(region,shape,parts[shape],pos,set.paint);
      obj.transform.localRotation=Quaternion.Euler(0,yaw,0);
      obj.transform.localScale=Vector3.one*scale;
      if(shape=="Várzea"){
       palms.Add(obj.transform);leaning.Add(obj.transform.localRotation);
      }
      return obj.transform;
     }
     void Lamp(Vector3 p,float size,bool illuminate){
      var hook=Place(region,"Lampião",set.frame,p,set.paint);
      var fire=Place(region,"Chama",set.glass,p,set.glow);
      hook.transform.localScale=fire.transform.localScale=Vector3.one*size;
      fires.Add(fire);seeds.Add(WindowSeed(p));
      if(!illuminate)return;
      var obj=new GameObject("Lampião do largo");
      obj.transform.SetParent(region,false);obj.transform.position=p+Vector3.back*.19f;
      var light=obj.AddComponent<Light>();
      light.type=LightType.Point;light.range=5.4f;light.intensity=2.85f;
      light.color=new Color(1,.56f,.217f);light.shadows=LightShadows.None;
     }
     var road=GameObject.Find("RC03 Amazon village");
     if(road){
      var block=road.transform.Find("Chapel");
      // Only retire the closed RC03 placeholder when the north square is present.
      // Its referenced warm light remains alive for Phenomena12.
      if(block&&block.Find("Chapel body")&&block.Find("Door")&&
         (block.position-new Vector3(0,0,72)).sqrMagnitude<.04f&&GameObject.Find("Largo das promessas")){
       foreach(Transform child in block){
        if(child.name=="Tower"||child.name=="Cross horizontal"||child.name=="Cross vertical"||
           child.name=="Door"||child.name=="Roof"||child.name=="Chapel body"||child.name=="Lantern glass")
         child.gameObject.SetActive(false);
       }
       void ContinueRoad(string shape,GameObject surface){
        if(!surface||!surface.TryGetComponent<Renderer>(out var original)||!original.sharedMaterial)return;
        Place(region,shape,parts[shape],new Vector3(0,0,73),original.sharedMaterial);
       }
       ContinueRoad("Ramal",GameObject.Find("Main street"));
       ContinueRoad("Sulcos",GameObject.Find("Mud tracks"));
       var rest=Plant("Pouso",new Vector3(-6.53f,0,72),-90);
       rest.gameObject.layer=0;
       void Hull(Vector3 at,Vector3 size){
        var box=rest.gameObject.AddComponent<BoxCollider>();box.center=at;box.size=size;
       }
       Hull(new Vector3(0,.397f,.681f),new Vector3(3.65f,.87f,.659f));
       foreach(int side in new[]{-1,1})foreach(int z in new[]{-1,1})
        Hull(new Vector3(1.81f*side,1.18f,z*.987f),new Vector3(.19f,2.4f,.19f));
       var roof=new GameObject("Roof de palha").transform;
       roof.SetParent(rest,false);roof.localPosition=Vector3.up*2.5f;
       roof.gameObject.AddComponent<BoxCollider>().size=new Vector3(4.45f,.24f,2.81f);
       var hook=rest.TransformPoint(0,1.773f,-.984f);
       Lamp(hook,.68f,false);
       var kept=block.Find("Warm lantern");
       if(kept)kept.position=hook;
       // Keep the old perimeter except where a continuous road now leads north.
       foreach(Transform edge in road.transform){
        if(edge.name!="Map boundary"||Mathf.Abs(edge.position.z-89)>.01f||
           !edge.TryGetComponent<BoxCollider>(out var barrier)||!barrier.enabled||
           Mathf.Abs(barrier.bounds.size.x-110)>.1f)continue;
        if(!Physics.Raycast(new Vector3(0,1,90),Vector3.down,1.45f,~0,QueryTriggerInteraction.Ignore))continue;
        var dim=barrier.bounds.size;
        barrier.enabled=false;
        foreach(int side in new[]{-1,1}){
         var wing=new GameObject("Limite lateral da rua");
         wing.transform.SetParent(region,false);
         wing.transform.position=edge.position+Vector3.right*(side*29.25f);
         wing.AddComponent<BoxCollider>().size=new Vector3(51.5f,dim.y,dim.z);
        }
       }
      }
      foreach(Transform post in road.transform){
       if(!post.gameObject.activeInHierarchy||post.name!="Street pole")continue;
       Vector3 bottom=post.position;bottom.y=0;
       Plant("Estuario161",bottom).name="Poste com braço";
       if(bottom.z<59)Plant("Fiação",bottom);
       var socket=bottom+new Vector3(-.83f,3.37f,0);
       Lamp(socket,1,false);
       foreach(Transform light in road.transform){
        if(Mathf.Abs(light.position.z-bottom.z)>.015f||Mathf.Abs(light.position.x-bottom.x)>.05f)continue;
        if(light.name=="Warm lantern")light.position=socket;
        if(light.name=="Lantern glass"&&light.TryGetComponent<Renderer>(out var oldGlass))oldGlass.enabled=false;
       }
      }
     }
     foreach(int side in new[]{-1,1}){
      var basePoint=new Vector3(side*2.68f,0,166.65f);
      var pier=Plant("Promessa",basePoint);
      pier.gameObject.layer=0;
      var col=pier.gameObject.AddComponent<BoxCollider>();
      col.center=new Vector3(0,1.26f,0);col.size=new Vector3(.57f,2.59f,.57f);
      Lamp(basePoint+new Vector3(0,.958f,-.538f),.62f,true);
      for(int j=0;j<7;j++)
       Plant("Cordame",new Vector3(-67.25f+j*2.75f,0,-32+side*1.60f));
      Plant("Pescaria",new Vector3(-51.67f,.309f,-32+side*1.237f),90,.71f);
     }
     Plant("Cipó",new Vector3(190.3f,0,8));
     var dice=new System.Random(19771017);
     int slot=0;
     void Border(float x,float z,bool tall=false,float k=1){
      var p=new Vector3(x,.69f,z);
      if(!Physics.Raycast(p,Vector3.down,out var hit,1.14f,~0,QueryTriggerInteraction.Ignore)||
         hit.normal.y<.75f||hit.point.y>.35f)return;
      float size=k*(.84f+.36f*(float)dice.NextDouble());
      float yaw=360*(float)dice.NextDouble();
      if(tall)Plant("Várzea",hit.point,yaw,size);
      Plant(slot++%3==0?"Helicônia":"Samambaia",hit.point,yaw,size*.94f);
     }
     // Plant in the gaps between approaches. Keep the path to the pier and the doors open.
     for(int j=0;j<7;j++){
      float z=-56+18*j;
      Border(5.35f,z,j%2==1);Border(-5.67f,z-1,j%3==0);
      Border(-4.38f,z+1);Border(4.85f,z-2.19f);
     }
     Border(-5.04f,69.43f,true);Border(-5.16f,74.44f);
     Border(5.3f,82,true);Border(-5.8f,92.42f,true);
     for(int i=0;i<34;i++){
      int side=i%2==0?-1:1;
      float x=25+i*4.77f;
      Border(x,side*(2.44f+(float)dice.NextDouble()*1.29f),i%6==2);
      Border(x+.71f,side*2.06f,false,.76f);
     }
     foreach(int side in new[]{1,-1}){
      Border(187,8+side*2.234f,true);
      Border(188.25f,8+side*1.826f);Border(185.1f,8+side*1.73f);
      Border(202,8+side*2.51f,true);
      Border(3.21f*side,166.32f);Border(2.41f*side,166.21f,false,.59f);
      Border(6.9f*side,174.55f,true);
      Border(6.67f*side,162.5f,true);
      Border(-44.82f,-32+side*3.9f,true);
      Border(-39.11f,-32+side*2.76f);
      Border(-47.21f,-32+side*9.4f,true);
     }
     for(int i=0;i<12;i++){
      int side=i%2==0?-1:1;
      float z=75.36f+i*1.71f;
      Border(side*(i<2?3.59f:2.7f+.62f*(float)dice.NextDouble()),z,i==6||i==9);
      Border(side*4.36f,z-.72f,false,.75f);
     }
     Debug.Log($"Colares estuário {region.childCount} peças, {palms.Count} touceiras, {slot} canteiros");
    }else Debug.LogError("Conjunto Estuario161 incompleto");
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
    return on*AnomalyDirector.Lamp(p)*StoryEvents1211.Flame(p)*(.966f+.034f*Mathf.Sin(Time.time*4.3f+phase*18));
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
    for(int i=0;i<palms.Count;i++){
     var t=palms[i];
     if(!t||eye&&(eye.transform.position-t.position).sqrMagnitude>69*69)continue;
     float wave=Time.time*.93f+.21f*t.position.x-.113f*t.position.z;
     float bend=gust*(.054f*Mathf.Sin(wave)+.025f*Mathf.Sin(wave*2.38f));
     t.localRotation=Quaternion.Euler(bend*.42f,0,bend)*leaning[i];
    }
    for(int i=0;i<linen.Count;i++){
     var t=linen[i];if(!t||eye&&(eye.transform.position-t.position).sqrMagnitude>38*38)continue;
     float a=Time.time*1.97f+t.position.z*.63f+i*.37f;
     t.localRotation=bindings[i]*Quaternion.Euler(gust*(.53f+.48f*Mathf.Sin(a)+.24f*Mathf.Sin(a*2.3f)),1.8f*Mathf.Sin(a*1.24f),0);
    }
   }
  }
 }
}
