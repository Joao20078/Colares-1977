using UnityEngine;
using Cue=Colares.AmbientSound130.Cue;

namespace Colares
{
    // Optional fictional encounters. Campaign lights, crossings and window scenes keep priority.
    [DisallowMultipleComponent]
    public sealed class AnomalyDirector : MonoBehaviour
    {
        public const string Key="Colares.Ilha156";
        public enum Area { Village, Bank, Forest, Home }
        public readonly struct Encounter
        {
            public readonly Area place;
            public readonly int threshold;
            public readonly float seconds;
            public readonly string note;
            public readonly AmbientSound130.Cue sound;
            public Encounter(Area area,int clues,float length,AmbientSound130.Cue cue,string text){
                place=area;threshold=clues;seconds=length;sound=cue;note=text;
            }
        }
        public static readonly Encounter[] Catalog={
            new(Area.Bank,1,12,Cue.Wake,"O rastro veio da outra margem. Não vi barco algum."),
            new(Area.Bank,2,14,Cue.Wire,"Dois pontos na linha d'água. Um seguiu contra a corrente."),
            new(Area.Bank,3,10,Cue.Bell,"No meio do rio, um reflexo sem luz no céu."),
            new(Area.Bank,4,9,Cue.Creak,"A madeira do trapiche gemeu em três pontos, de fora para dentro."),
            new(Area.Bank,6,15,Cue.Signal,"Um brilho desceu até tocar o rio e subiu pelo mesmo caminho."),
            new(Area.Bank,9,16,Cue.Wake,"As luzes trocaram de lugar. Por um instante houve uma terceira."),
            new(Area.Forest,0,8,Cue.Leaves,"A folhagem se agitou de um lado da picada, depois do outro."),
            new(Area.Forest,1,10,Cue.Wire,"Um ponto esverdeado se escondeu atrás dos troncos."),
            new(Area.Forest,2,11,Cue.Frog,"O último coaxo ficou sozinho. Nem os insetos respondiam."),
            new(Area.Forest,4,13,Cue.Wood,"Uma sombra comprida atravessou a trilha sem vento nas copas."),
            new(Area.Forest,5,10,Cue.Bird,"O assobio voltou mais grave, atrás de mim."),
            new(Area.Forest,8,14,Cue.Signal,"Entre as folhas, três luzes se acenderam de baixo para cima."),
            new(Area.Village,0,8,Cue.Wick,"A chama mais próxima se encolheu. Não senti vento."),
            new(Area.Village,1,9,Cue.Bell,"Um toque de metal veio da rua. A capela fica longe daqui."),
            new(Area.Village,2,13,Cue.Wire,"As lamparinas baixaram uma a uma, em direção ao porto."),
            new(Area.Village,4,12,Cue.Leaves,"Os vizinhos pararam e olharam para o mesmo pedaço de céu."),
            new(Area.Village,6,10,Cue.Static,"Ouvi estática entre as casas. A luz dos quartos oscilou."),
            new(Area.Village,8,15,Cue.Signal,"Uma linha pálida acima dos telhados só se via de lado."),
            new(Area.Home,0,7,Cue.Wood,"Duas batidas por baixo do assoalho. Depois, uma na parede."),
            new(Area.Home,1,9,Cue.Wick,"O lampião quase apagou. Uma sombra azul tomou a sala."),
            new(Area.Home,2,10,Cue.Static,"O rádio chiou no intervalo entre dois estalos."),
            new(Area.Home,4,11,Cue.Wake,"Água batendo em madeira. Por um momento parecia debaixo da cama."),
            new(Area.Home,6,13,Cue.Wire,"Algo iluminou a veneziana por fora. A rua estava vazia."),
            new(Area.Home,9,14,Cue.Bell,"O som de vidro ficou mais alto quando a casa escureceu."),
            new(Area.Forest,1,14,Cue.Wood,"Na ponte, um risco verde desceu o igarapé. Ouvi uma pisada do lado oposto."),
            new(Area.Village,1,12,Cue.Wire,"No largo, um brilho correu pelas bandeirinhas e parou acima do sino."),
            new(Area.Bank,1,15,Cue.Wake,"Ao largo do cais um facho varreu o rio. A outra luz voltou pelo mesmo sulco."),
            new(Area.Village,1,11,Cue.Static,"Dois clarões alternaram entre o posto e a venda. O chiado acompanhou a mudança.")
        };

        public static bool Active=>instance&&instance.id>=0;
        public static bool Witness=>Active&&instance.visibleNow&&instance.id!=9;
        public static float Hush=>Active?instance.hush:0;
        public static float Noise=>Active?instance.noise:0;
        public static Vector3 Point=>Active?instance.focus:Vector3.zero;
        public static int Current=>Active?instance.id:-1;
        static AnomalyDirector instance;
        readonly Renderer[] sparks=new Renderer[3];
        readonly float[] last=new float[Catalog.Length];
        MaterialPropertyBlock values;
        Material bloom;
        Light spill;
        Camera eye;
        Phenomena12 story;
        AtmosphericWeather26 weather;
        Cinematic15 movie;
        Investigation11 evidence;
        int id=-1,previous=-1,seen;
        float tension,wait,elapsed,nextProbe,hush,noise;
        bool visibleNow,observed;
        Vector3 focus,center,forward,right,from;

        public static float Lamp(Vector3 p){
            if(!Active)return 1;
            var a=instance;
            float distance=Vector3.Distance(a.from,p);
            float gain=AmbientSound130.ReduceFlashes?.28f:1;
            switch(a.id){
                case 12:case 19:case 23:
                    return 1-gain*a.hush*(1-Mathf.InverseLerp(4,12,distance));
                case 14:
                    float front=a.from.x+12-36*a.elapsed/Catalog[14].seconds;
                    return 1-gain*.97f*Mathf.Clamp01(1-Mathf.Abs(p.x-front)*.152f)*Mathf.Clamp01(a.hush*2)*
                     (1-Mathf.InverseLerp(8,30,Mathf.Abs(p.z-a.from.z)));
                case 16:return 1-gain*a.noise*.73f*Mathf.Clamp01(1-distance/28);
                default:return 1;
            }
        }
        void Start(){
            values=new MaterialPropertyBlock();
            instance=this;
            story=GetComponent<Phenomena12>();evidence=story.investigation;
            weather=FindAnyObjectByType<AtmosphericWeather26>();movie=FindAnyObjectByType<Cinematic15>();
            bloom=new Material(Resources.Load<Shader>("ColaresHalo"));
            var root=new GameObject("Luz refletida").transform;
            root.SetParent(transform,false);
            spill=root.gameObject.AddComponent<Light>();spill.range=10;spill.enabled=false;
            for(int i=0;i<3;i++){
                var o=GameObject.CreatePrimitive(PrimitiveType.Quad);o.name="Refração";
                o.transform.SetParent(transform,false);
                o.GetComponent<Collider>().enabled=false;Destroy(o.GetComponent<Collider>());
                var r=sparks[i]=o.GetComponent<Renderer>();
                r.sharedMaterial=bloom;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;r.enabled=false;
            }
            ResetSession(false);
        }
        public void ResetSession(bool clear){
            Cancel();tension=0;previous=-1;wait=44;
            for(int i=0;i<last.Length;i++)last[i]=-999;
            if(clear)PlayerPrefs.DeleteKey(Key);
            seen=PlayerPrefs.GetInt(Key,0);
        }
        void OnDisable(){Cancel();}
        void OnDestroy(){if(bloom)Destroy(bloom);if(instance==this)instance=null;}
        void Cancel(){
            if(id<0)return;
            if(id<6||id==26)Shader.SetGlobalVector("_ColaresGlimmer",Vector4.zero);
            if(id==9)Shader.SetGlobalVector("_ColaresShadow",Vector4.zero);
            foreach(var r in sparks)if(r)r.enabled=false;
            if(spill)spill.enabled=false;
            id=-1;hush=noise=0;visibleNow=false;
        }

        static Area Locate(Vector3 p){
            if(p.x<-34)return Area.Bank;
            if(p.x>23)return Area.Forest;
            if(Physics.Raycast(p,Vector3.up,4,~0,QueryTriggerInteraction.Ignore))return Area.Home;
            return Area.Village;
        }
        // Leave the existing save bits intact. The last four sightings belong to real landmarks.
        static readonly Vector3[] sites={new(194.5f,1,17),new(0,3,176),new(-78,1,-32),new(0,4,111)};
        static readonly int[] documents={12,10,6,9},sources={4,3,0,6};
        bool InReach(int n){
            int i=n-24;
            if(!eye||i<0||i>=sites.Length)return false;
            if(!Menu16.FreeExploration&&!evidence.Has(documents[i])&&
                (PlayerPrefs.GetInt("Colares.Interviews1201",0)&(1<<sources[i]))==0)return false;
            var delta=sites[i]-eye.transform.position;
            return delta.sqrMagnitude<24*24&&Vector3.Dot(eye.transform.forward,delta.normalized)>.52f;
        }
        void SaveSighting(){
            if(!observed||(seen&(1<<id))!=0)return;
            seen|=1<<id;PlayerPrefs.SetInt(Key,seen);PlayerPrefs.Save();
        }
        int Choose(Area place,int progress,float dark,float rain){
            int pick=-1;
            float best=-1;
            for(int n=0;n<Catalog.Length;n++){
                var e=Catalog[n];
                if(e.place!=place||progress<e.threshold||n==previous||Time.time-last[n]<180)continue;
                if(n>=24&&!InReach(n))continue;
                if((n==12||n==14||n==16||n==19||n==23)&&dark<.39f)continue;
                if((n==4||n==5||n==11||n==17||n==22)&&dark<.25f)continue;
                if(n==8&&rain>.6f)continue;
                float score=UnityEngine.Random.value+.5f*tension*e.threshold/9f;
                if((seen&(1<<n))==0)score+=n>=24?2:.65f;
                if(n==6||n==16||n==20)score+=.52f*rain;
                if(score>best){best=score;pick=n;}
            }
            return pick;
        }
        void Update(){
            if(!story||!evidence||Time.timeScale<=0)return;
            var cam=InteractionFocus120.View();
            if(!cam||movie&&movie.Playing||InteractionFocus120.Blocked()||VillageDialogue10.Speaking||
               CinematicAtmosphere133.Visible||story.SignalActive||StoryEvents1211.Active){
                if(id>=0){SaveSighting();Cancel();wait=25;}
                return;
            }
            if(id>=0){
                float old=elapsed;elapsed+=Time.deltaTime;
                if(elapsed>=Catalog[id].seconds){
                    SaveSighting();
                    previous=id;last[id]=Time.time;Cancel();Phenomena12.Rest(22);
                    wait=UnityEngine.Random.Range(54f,102f)-tension*25;tension*=.39f;return;
                }
                Paint(elapsed/Catalog[id].seconds);
                if(old<2.7f&&elapsed>=2.7f)Echo(1);
                if(old<5.4f&&elapsed>=5.4f)Echo(2);
                return;
            }
            if(Time.time<Phenomena12.RestUntil)return;
            float dark=weather?1-weather.Daylight:0;
            float rain=weather?weather.intensity:0;
            int total=evidence.Total;
            if(!Menu16.FreeExploration&&(total>=16||total==0&&PlayerPrefs.GetInt("Colares.Interviews1201",0)==0))return;
            tension=Mathf.MoveTowards(tension,.18f+.38f*dark+.3f*(total/16f)+rain*.14f,Time.deltaTime*.009f);
            wait-=Time.deltaTime;
            if(wait>0||Time.time<nextProbe)return;
            nextProbe=Time.time+6;
            eye=cam;
            int selected=Choose(Locate(cam.transform.position),Menu16.FreeExploration?16:total,dark,rain);
            if(selected>=0)Begin(selected,cam);
        }

        void Begin(int index,Camera cam){
            id=index;eye=cam;elapsed=0;observed=false;
            from=cam.transform.position;
            forward=Vector3.ProjectOnPlane(cam.transform.forward,Vector3.up).normalized;
            if(forward.sqrMagnitude<.5f)forward=Vector3.forward;
            right=Vector3.Cross(Vector3.up,forward);
            center=from+forward*(id>=18?3.7f:16);
            if(id<6)center=new Vector3(Mathf.Min(-69,from.x-12),1.5f,from.z+Mathf.Sign(forward.z)*9);
            if(id>=24)center=sites[id-24];
            focus=center;
            Phenomena12.Rest(Catalog[id].seconds+18);
            Echo(0);Paint(0);
        }
        void Echo(int n){
            if(id<24&&n!=0&&id!=14&&id!=16&&id!=3&&id!=6&&id!=10&&id!=13&&id!=18&&id!=20&&id!=21&&id!=23)return;
            var offset=right*(n%2==0?1:-1);
            Vector3 p=from+forward*5+offset*4;
            if(id<6)p=Vector3.Lerp(from,center,.64f);
            if(id>=18)p=from+offset*1.55f+forward;
            if(id==3)p=from+Vector3.left*(10-4*n);
            if(id==10&&n>0)p=from-forward*8;
            if(id==14)p=from+Vector3.left*(4+7*n);
            if(id==16)p=from+Vector3.right*(n==1?-7:7)+Vector3.forward*(5-4*n);
            if(id==18)p=from+(n<2?Vector3.down:offset)*1.4f;
            if(id==21)p=from+Vector3.down*1.6f;
            if(id==24)p=n==0?center:new Vector3(n==1?198:191,.3f,8);
            if(id==25)p=new Vector3(0,3.1f,167+4.5f*n);
            if(id==26)p=center+Vector3.forward*(10-6*n);
            if(id==27)p=center+Vector3.right*(n==1?8:-7);
            AmbientSound130.Play(Catalog[id].sound,AmbientSound130.Bus.Fenomenos,p,.54f-n*.074f,true,
                id==10?1-.19f*n:1);
        }
        void Flare(int i,Vector3 p,float size,float visibility,Color color){
            var r=sparks[i];r.enabled=visibility>.012f;
            r.transform.position=p;r.transform.localScale=Vector3.one*size;
            color.a=visibility*(AmbientSound130.ReduceFlashes?.38f:.93f);
            values.SetColor("_BaseColor",color);r.SetPropertyBlock(values);
            if(i==0)focus=p;
            if(!r.enabled)return;
            visibleNow=true;
            var v=eye.WorldToViewportPoint(p);
            if(v.z>0&&v.x>.02f&&v.x<.98f&&v.y>.02f&&v.y<.98f&&
               !Physics.Linecast(eye.transform.position,p,~0,QueryTriggerInteraction.Ignore))observed=true;
        }
        void Paint(float u){
            float arc=Mathf.Sin(Mathf.PI*u),rise=Mathf.SmoothStep(0,1,u);
            float amp=arc*arc;
            float flicker=.68f+.32f*Mathf.Sin(12*u);
            visibleNow=false;
            hush=(id==8||id==23||id==15||id==12||id==19)?Mathf.Clamp01(amp*3):amp*.43f;
            noise=id==20||id==16?amp*flicker:id==5||id==17?amp*.6f:0;
            if(id>=24)hush=Mathf.Min(1,amp*1.8f);
            if(id==27)noise=amp*flicker;
            var cold=new Color(.57f,.91f,1);var amber=new Color(1,.63f,.27f);
            var mint=new Color(.21f,1,.58f);
            float drift=rise*2-1;
            bool visual=true;
            switch(id){
                case 0:Flare(0,center+Vector3.forward*(drift*11)+Vector3.down*1.34f,.45f,amp,cold);break;
                case 1:
                    Flare(0,center+Vector3.forward*(drift*9),.91f,amp,cold);
                    Flare(1,center-Vector3.forward*(drift*4)+Vector3.up*.55f,.56f,amp,amber);break;
                case 2:focus=center+Vector3.up*7+Vector3.forward*(4*drift);visual=false;break;
                case 4:Flare(0,center+Vector3.up*(11-12*amp),1.16f,amp,mint);break;
                case 5:
                    for(int i=0;i<3;i++)Flare(i,center+Vector3.forward*((i-1)*drift*7)+Vector3.up*(2+i*1.4f),
                        .86f,i==1?amp*amp*amp:amp,cold);break;
                case 7:Flare(0,center+right*(drift*8)+Vector3.up*1.7f,.72f,amp*(1-Mathf.SmoothStep(0,1,(u-.5f)*4)),mint);break;
                case 9:
                    focus=from+forward*5+right*(drift*8);
                    Shader.SetGlobalVector("_ColaresShadow",new Vector4(focus.x,0,focus.z,amp));visual=false;break;
                case 11:
                    for(int i=0;i<3;i++)Flare(i,center+Vector3.up*(.4f+i*2.1f)+right*(i-1),.66f,
                        Mathf.Clamp01(amp*(1.2f+i*.26f)-i*.24f),mint);break;
                case 14:
                    // A wick goes dark, then another across the street. A faint line
                    // crosses the eaves toward the river, leaving the origin unseen.
                    focus=from+Vector3.left*(u*36-12)+Vector3.up*2.8f;
                    Flare(0,focus+Vector3.forward*6,.198f,amp*.77f,mint);
                    Flare(1,focus+Vector3.right*2.15f+Vector3.forward*6,.082f,amp*.46f,cold);
                    break;
                case 16:
                    focus=from+Vector3.right*(u<.5f?8:-8)+Vector3.up*1.5f;
                    visual=false;break;
                case 15:Flare(0,center+Vector3.up*13+right*(drift*4),1.18f,amp,cold);break;
                case 17:
                    float angle=Vector3.Dot(eye.transform.forward,(center+right*9+Vector3.up*6-from).normalized);
                    for(int i=0;i<3;i++)Flare(i,center+right*(8+i)+Vector3.up*6,.62f,amp*Mathf.Clamp01((.97f-angle)*10),cold);
                    break;
                case 19:focus=from+right*1.6f;visual=false;break;
                case 22:focus=center+right*(drift*2.6f);visual=false;break;
                case 24:{
                    float sweep=Mathf.SmoothStep(0,1,Mathf.Min(1,u*1.45f));
                    var glint=new Vector3(194.5f+Mathf.Sin(8*u)*1.3f,.48f+amp*.41f,24-14*sweep);
                    for(int i=0;i<3;i++)Flare(i,glint+Vector3.forward*(i*.67f),.68f-.18f*i,amp*(1-.27f*i),mint);
                    break;
                }
                case 25:{
                    var glow=Vector3.Lerp(new(-4.3f,3.56f,167),new(0,4.9f,179.2f),rise);
                    glow.x+=3.6f*Mathf.Sin(11*u)*amp;
                    Flare(0,glow,.72f,amp,amber);
                    Flare(1,glow+Vector3.down*.32f,.31f,amp,cold);break;
                }
                case 26:{
                    float run=Mathf.Sin(Mathf.PI*rise);
                    var path=center+Vector3.forward*(11-18*run);
                    Flare(0,path-Vector3.up*.66f,1.2f,amp,cold);
                    Flare(1,path+Vector3.up*(.1f+3*rise),.81f,amp*rise,amber);break;
                }
                case 27:{
                    float alternate=Mathf.SmoothStep(0,1,.5f-.5f*Mathf.Cos(4*Mathf.PI*u));
                    Vector3 a=new(-4.8f,5.25f,111),b=new(7.5f,4.5f,108.2f);
                    Flare(0,a,.88f,amp*(1-alternate),cold);Flare(1,b,.86f,amp*alternate,amber);
                    focus=Vector3.Lerp(a,b,alternate);break;
                }
                default:visual=false;break;
            }
            if(!visual&&u>.38f)observed=true;
            if(id<6&&id!=3||id==26)Shader.SetGlobalVector("_ColaresGlimmer",new Vector4(focus.x,focus.y,focus.z,amp*(AmbientSound130.ReduceFlashes?.34f:1)));
            spill.enabled=id==19||id==22||id==7||id==11||id>=24;
            if(spill.enabled){
                spill.transform.position=focus;
                spill.color=id==25?amber:id<12||id==24?mint:cold;
                spill.intensity=amp*(id>=24?6:id<12?4:2.2f)*(AmbientSound130.ReduceFlashes?.3f:1);
            }
        }
    }
}
