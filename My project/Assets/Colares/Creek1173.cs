using UnityEngine;
namespace Colares {
public class Creek1173:MonoBehaviour {
 public Renderer surface; Material water; AudioClip clip; AudioSource source;
 void Start(){
  // The island plane also crosses this channel. Use its material on the
  // inset below it, so receding water can never reveal a bright Lit box.
  if(surface){
   var tide=GameObject.Find("RC1456 Island Water/Continuous horizon water")?.GetComponent<Renderer>();
   if(tide&&tide.sharedMaterial&&tide.sharedMaterial.shader.name=="Colares/River25")
    surface.sharedMaterial=tide.sharedMaterial;
   else water=surface.material;
  }
  source=gameObject.AddComponent<AudioSource>();AmbientSound130.Route(source,AmbientSound130.Bus.Natureza);source.spatialBlend=1;source.minDistance=3;source.maxDistance=30;source.loop=true;source.volume=.22f;int rate=22050,n=rate*4;var samples=new float[n];var rng=new System.Random(1173);float low=0;for(int i=0;i<n;i++){low=Mathf.Lerp(low,(float)rng.NextDouble()*2-1,.12f);samples[i]=low*.55f*(.8f+.2f*Mathf.Sin(i*6.283185f/rate));}clip=AudioClip.Create("Creek ambience",n,1,rate,false);clip.SetData(samples,0);source.clip=clip;source.Play();}
 void Update(){if(water)water.mainTextureOffset=new Vector2(0,Mathf.Repeat(Time.time*.12f,1));if(source)source.mute=Time.timeScale==0;}
 void OnDestroy(){if(water)Destroy(water);if(clip)Destroy(clip);}
}
}