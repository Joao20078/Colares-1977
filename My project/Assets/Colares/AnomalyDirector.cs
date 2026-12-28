using UnityEngine;
using Cue=Colares.AmbientSound130.Cue;

namespace Colares
{
    // Optional fictional encounters. Campaign lights, crossings and window scenes keep priority.
    [DisallowMultipleComponent]
    public sealed partial class AnomalyDirector : MonoBehaviour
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
            new(Area.Bank,1,12,Cue.Wake,Lex.Key("AnomalyDirector.0")),
            new(Area.Bank,2,14,Cue.Wire,Lex.Key("AnomalyDirector.1")),
            new(Area.Bank,3,10,Cue.Bell,Lex.Key("AnomalyDirector.2")),
            new(Area.Bank,4,9,Cue.Creak,Lex.Key("AnomalyDirector.3")),
            new(Area.Bank,6,15,Cue.Signal,Lex.Key("AnomalyDirector.4")),
            new(Area.Bank,9,16,Cue.Wake,Lex.Key("AnomalyDirector.5")),
            new(Area.Forest,0,8,Cue.Leaves,Lex.Key("AnomalyDirector.6")),
            new(Area.Forest,1,10,Cue.Wire,Lex.Key("AnomalyDirector.7")),
            new(Area.Forest,2,11,Cue.Frog,Lex.Key("AnomalyDirector.8")),
            new(Area.Forest,4,13,Cue.Wood,Lex.Key("AnomalyDirector.9")),
            new(Area.Forest,5,10,Cue.Bird,Lex.Key("AnomalyDirector.10")),
            new(Area.Forest,8,14,Cue.Signal,Lex.Key("AnomalyDirector.11")),
            new(Area.Village,0,8,Cue.Wick,Lex.Key("AnomalyDirector.12")),
            new(Area.Village,1,9,Cue.Bell,Lex.Key("AnomalyDirector.13")),
            new(Area.Village,2,13,Cue.Wire,Lex.Key("AnomalyDirector.14")),
            new(Area.Village,4,12,Cue.Leaves,Lex.Key("AnomalyDirector.15")),
            new(Area.Village,6,10,Cue.Static,Lex.Key("AnomalyDirector.16")),
            new(Area.Village,8,15,Cue.Signal,Lex.Key("AnomalyDirector.17")),
            new(Area.Home,0,7,Cue.Wood,Lex.Key("AnomalyDirector.18")),
            new(Area.Home,1,9,Cue.Wick,Lex.Key("AnomalyDirector.19")),
            new(Area.Home,2,10,Cue.Static,Lex.Key("AnomalyDirector.20")),
            new(Area.Home,4,11,Cue.Wake,Lex.Key("AnomalyDirector.21")),
            new(Area.Home,6,13,Cue.Wire,Lex.Key("AnomalyDirector.22")),
            new(Area.Home,9,14,Cue.Bell,Lex.Key("AnomalyDirector.23")),
            new(Area.Forest,1,14,Cue.Wood,Lex.Key("AnomalyDirector.24")),
            new(Area.Village,1,12,Cue.Wire,Lex.Key("AnomalyDirector.25")),
            new(Area.Bank,1,15,Cue.Wake,Lex.Key("AnomalyDirector.26")),
            new(Area.Village,1,11,Cue.Static,Lex.Key("AnomalyDirector.27")),
            // Final four bits of the existing notebook mask. Do not reorder earlier sightings.
            new(Area.Bank,4,17,Cue.Undertow,Lex.Key("AnomalyDirector.28")),
            new(Area.Forest,4,14,Cue.AnsweringSteps,Lex.Key("AnomalyDirector.29")),
            new(Area.Village,4,18,Cue.Filament,Lex.Key("AnomalyDirector.30")),
            new(Area.Home,4,13,Cue.Shutters,Lex.Key("AnomalyDirector.31")),
            new(Area.Bank,5,18,Cue.Corrente,Lex.Key("AnomalyDirector.32")),
            new(Area.Bank,7,15,Cue.Paddle,Lex.Key("AnomalyDirector.33")),
            new(Area.Forest,5,16,Cue.CanopyReply,Lex.Key("AnomalyDirector.34")),
            new(Area.Forest,7,18,Cue.Brejo,Lex.Key("AnomalyDirector.35")),
            new(Area.Village,5,17,Cue.Fio,Lex.Key("AnomalyDirector.36")),
            new(Area.Village,7,14,Cue.Bell,Lex.Key("AnomalyDirector.37")),
            new(Area.Home,5,16,Cue.Drip,Lex.Key("AnomalyDirector.38")),
            new(Area.Home,7,13,Cue.Tuning,Lex.Key("AnomalyDirector.39")),
            // Append only. IDs 40..45 occupy bits 8..13 of the second page.
            new(Area.Bank,4,16,Cue.Costado,Lex.Key("AnomalyDirector.40")),
            new(Area.Forest,6,15,Cue.AnsweringSteps,Lex.Key("AnomalyDirector.41")),
            new(Area.Home,4,14,Cue.Shutters,Lex.Key("AnomalyDirector.42")),
            new(Area.Village,8,17,Cue.Wick,Lex.Key("AnomalyDirector.43")),
            new(Area.Bank,10,20,Cue.Paddle,Lex.Key("AnomalyDirector.44")),
            new(Area.Forest,12,22,Cue.CanopyReply,Lex.Key("AnomalyDirector.45")),
            // 46–55: bits 14–23 on the existing second page.
            new(Area.Village,10,15,Cue.Bell,Lex.Key("AnomalyDirector.46")),
            new(Area.Forest,8,17,Cue.Leaves,Lex.Key("AnomalyDirector.47")),
            new(Area.Bank,6,18,Cue.Undertow,Lex.Key("AnomalyDirector.48")),
            new(Area.Bank,2,13,Cue.Costado,Lex.Key("AnomalyDirector.49")),
            new(Area.Village,8,16,Cue.Veneziana,Lex.Key("AnomalyDirector.50")),
            new(Area.Home,4,14,Cue.Creak,Lex.Key("AnomalyDirector.51")),
            new(Area.Home,4,12,Cue.Tuning,Lex.Key("AnomalyDirector.52")),
            new(Area.Home,6,9,Cue.Knuckle,Lex.Key("AnomalyDirector.53")),
            new(Area.Forest,4,10,Cue.Leaves,Lex.Key("AnomalyDirector.54")),
            new(Area.Village,4,11,Cue.Knuckle,Lex.Key("AnomalyDirector.55")),
            // Five sites in the existing world. Never renumber the diary's first 56 entries.
            new(Area.Village,8,16,Cue.Wick,Lex.Key("AnomalyDirector.56")),
            new(Area.Forest,8,13,Cue.Leaves,Lex.Key("AnomalyDirector.57")),
            new(Area.Home,6,11,Cue.Creak,Lex.Key("AnomalyDirector.58")),
            new(Area.Bank,8,14,Cue.Drip,Lex.Key("AnomalyDirector.59")),
            new(Area.Forest,10,15,Cue.Copa,Lex.Key("AnomalyDirector.60"))
        };

        public static bool Active=>instance&&instance.id>=0;
        public static bool Witness=>Active&&instance.visibleNow&&instance.id!=9;
        public static float Hush=>Active?instance.hush:Mathf.Max(StoryEvents1211.FieldQuiet,Anticipation);
        public static float Noise=>Active?instance.noise:StoryEvents1211.FieldNoise;
        public static Vector3 Point=>Active?instance.focus:Vector3.zero;
        public static int Current=>Active?instance.id:-1;
        internal const int NightStart=28;
        static bool Landmark(int index)=>index>=24&&index<NightStart;
        static readonly int Shaft=Shader.PropertyToID("_NightShaft");
        static readonly int Spread=Shader.PropertyToID("_NightSpread");
        static readonly int Wake=Shader.PropertyToID("_ColaresWake");
        Texture2D slats;
        bool wasDark;
        FoundationPlayer reporter;
        float retreat;
        public static float Avoidance=>Active&&instance.id==29?instance.retreat:0;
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
            if(!Active)return StoryEvents1211.FieldLamp(p);
            var a=instance;
            float distance=Vector3.Distance(a.from,p);
            float gain=Accent*(AmbientSound130.ReduceFlashes?.28f:1);
            switch(a.id){
                case 12:case 19:case 23:
                    return 1-gain*a.hush*(1-Mathf.InverseLerp(4,12,distance));
                case 14:
                    float front=a.from.x+12-36*a.elapsed/Catalog[14].seconds;
                    return 1-gain*.97f*Mathf.Clamp01(1-Mathf.Abs(p.x-front)*.152f)*Mathf.Clamp01(a.hush*2)*
                     (1-Mathf.InverseLerp(8,30,Mathf.Abs(p.z-a.from.z)));
                case 16:return 1-gain*a.noise*.73f*Mathf.Clamp01(1-distance/28);
                case 56:{
                    var entry=p-new Vector3(0,0,172);
                    if(Mathf.Abs(entry.x)>11||Mathf.Abs(entry.z)>14)return 1;
                    float t=a.elapsed/Catalog[56].seconds;
                    float offset=entry.x*a.handedness>0?.36f:.15f;
                    return 1-gain*.96f*Phase(t,offset,offset+.075f)*(1-Phase(t,.69f,.91f));
                }
                case 58:case 53:
                    // Only the wick in this room dies. Never alter the player's flashlight.
                    return 1-gain*a.hush*(1-Mathf.InverseLerp(3.1f,6f,Vector3.Distance(p,a.center)));
                case 42:
                    return 1-gain*.86f*a.hush*(1-Mathf.InverseLerp(3,9,distance));
                case 43:
                    // The wick nearest the moving point dies first.
                    var d=p-a.focus;
                    return 1-gain*.96f*a.hush*(1-Mathf.InverseLerp(3,11,d.x*d.x+d.z*d.z));
                case 36:case 37:case 38:case 39:
                    float radius=a.id==37?Mathf.Lerp(22,1,a.elapsed/Catalog[37].seconds):0;
                    float fade=1-Mathf.InverseLerp(2, a.id>=38?9:17,Mathf.Abs(distance-radius));
                    return 1-gain*fade*a.hush;
                case 30:case 31:
                    float near=1-Mathf.InverseLerp(5,a.id==30?27:12,distance);
                    return 1-gain*.91f*near*a.hush;
                default:return 1;
            }
        }
        void Start(){
            values=new MaterialPropertyBlock();
            instance=this;
            reporter=FindAnyObjectByType<FoundationPlayer>();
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
            IndexPlaces();
            var clues=FindAnyObjectByType<ForestSecrets1174>();
            if(clues)clearingLight=clues.distantLight;
            ResetSession(false);
        }
        public void ResetSession(bool clear){
            Cancel();tension=0;wasDark=false;
            ResetRhythm(clear);
            ResetPlaces(clear);
            nextProbe=Time.time+6;
            ResumeRhythm(clear);
            if(clear){Campaign163.DeleteKey(Key);Campaign163.DeleteKey(SecondPage);}
            extra=Campaign163.GetInt(SecondPage);
            seen=Campaign163.GetInt(Key,0);
        }
        void OnDisable(){Cancel();}
        void OnDestroy(){if(traces)Destroy(traces);if(ink)Destroy(ink);if(slats)Destroy(slats);if(bloom)Destroy(bloom);if(instance==this)instance=null;}
        void Cancel(){
            if(id<0)return;
            if(id>=NightStart){
                Shader.SetGlobalVector(Shaft,Vector4.zero);
                Shader.SetGlobalVector(Spread,Vector4.zero);
                Shader.SetGlobalVector(Wake,Vector4.zero);
                Shader.SetGlobalVector("_Batel",Vector4.zero);
                if(spill){spill.cookie=null;spill.type=LightType.Point;spill.range=10;}
            }
            if(id>=Regional)ReleasePlace();
            if(tracing)tracing.enabled=false;
            if(id<6||id==26||id==28||id==32||id==33||id==40||id==44||id==48)Shader.SetGlobalVector("_ColaresGlimmer",Vector4.zero);
            if(id==9||id==34||id==35||id==41||id==45||id==46||id==47||id==54||id>=56)Shader.SetGlobalVector("_ColaresShadow",Vector4.zero);
            foreach(var r in sparks)if(r)r.enabled=false;
            if(spill)spill.enabled=false;
            id=-1;hush=noise=retreat=0;visibleNow=false;
        }

        static Area Locate(Vector3 p){
            if(p.x<-34)return Area.Bank;
            if(p.x>23||p.z>192&&Mathf.Abs(p.x)<23)return Area.Forest;
            if(Physics.Raycast(p,Vector3.up,4,~0,QueryTriggerInteraction.Ignore))return Area.Home;
            return Area.Village;
        }
        // Leave the existing save bits intact. The last four sightings belong to real landmarks.
        static readonly Vector3[] sites={new(194.5f,1,17),new(0,3,176),new(-78,1,-32),new(0,4,111)};
        static readonly int[] documents={12,10,6,9};
        bool InReach(int n){
            int i=n-24;
            if(!eye||i<0||i>=sites.Length)return false;
            if(!Menu16.FreeExploration&&!evidence.Has(documents[i]))return false;
            var delta=sites[i]-eye.transform.position;
            return delta.sqrMagnitude<24*24&&Vector3.Dot(eye.transform.forward,delta.normalized)>.52f;
        }
        void SaveSighting(){
            if(!Understood||Known(id))return;
            if(id>=32){
                extra|=1<<(id-32);
                Campaign163.SetInt(SecondPage,extra);
                return;
            }
            seen|=1<<id;Campaign163.SetInt(Key,seen);PlayerPrefs.Save();
        }
        int Choose(Area place,int progress,float dark,float rain){
            int pick=-1;
            float best=-1;
            for(int n=0;n<Catalog.Length;n++){
                var e=Catalog[n];
                if(e.place!=place||progress<e.threshold||!CanOffer(n))continue;
                // Only ordinary misdirections and the pier's wet tracks
                // in the second chapter. First encounters stay in the distance.
                if(!Menu16.FreeExploration&&progress<4&&n!=49&&n>=NightStart)continue;
                if(!Menu16.FreeExploration&&progress<6&&n is 42 or 43 or 44 or 45)continue;
                if(Landmark(n)&&(!InReach(n)||(!Menu16.FreeExploration&&(seen&(1<<n))!=0)))continue;
                if(n>=Regional){
                    if(Known(n)||!RegionalSite(n,dark))continue;
                    // A matching address gets one opportunity before the ambient pool.
                    float fit=Random.value+3.7f+(n==52?.65f:0)+(band==PressureBand.Climax&&Sudden(n)?.65f:0);
                    if(fit>best){best=fit;pick=n;}
                    continue;
                }
                if(n>=MysteryStart&&(Known(n)||!CanStage(n,dark)))continue;
                if(n>=NightStart){
                    if(dark<.8f||!eye)continue;
                    // Keep the apparition off dry land and the moving slats in a real interior.
                    if((n==28||n==32||n==33)&&(eye.transform.position.x> -51||eye.transform.forward.x>-.35f))continue;
                    if(e.place==Area.Home&&(!weather||!weather.indoors))continue;
                    if(e.place!=Area.Home&&weather&&weather.indoors)continue;
                }
                if((n==12||n==14||n==16||n==19||n==23)&&dark<.39f)continue;
                if((n==4||n==5||n==11||n==17||n==22)&&dark<.25f)continue;
                if(n==8&&rain>.6f)continue;
                float score=UnityEngine.Random.value+.5f*tension*e.threshold/9f;
                if(n>=32){
                    if(rain>.48f&&(n==32||n==38))score+=.4f;
                    if((n==34||n==37)&&reporter&&reporter.HandLight&&reporter.HandLight.enabled)score+=.28f;
                }
                if(!Known(n))score+=Landmark(n)?2:n>=NightStart?1.53f:.65f;
                if(n>=NightStart)score+=.22f;
                if(n==28&&TideCase160.AwaitingTide)score+=1.4f;
                if(n==6||n==16||n==20)score+=.52f*rain;
                // Prefer a change of sensory register to a differently named repeat.
                if(previous>=0&&Family(previous)==Family(n))score-=.92f;
                if(n>=MysteryStart)score+=Affinity(n);
                if(score>best){best=score;pick=n;}
            }
            return pick;
        }
        internal static void YieldToStory(){
            if(Active)instance.EndEncounter(true);
        }
        int lastQuietFrame=-2;
        void Update(){
            if(!story||!evidence)return;
            if(Time.timeScale<=0){
                if(id>=0&&(Notebook107.IsOpen||OptionalArchive68.IsOpen||FieldArchive134.IsOpen||VillageDialogue10.Speaking))
                    EndEncounter(true);
                return;
            }
            var cam=InteractionFocus120.View();
            // A voluntary action always wins over an optional impression.
            bool collecting=Investigation11.LastCollectionFrame>=Time.frameCount-1;
            // Sample the rest once per interaction, independent of script execution order.
            int quietFrame=Mathf.Max(Investigation11.LastCollectionFrame,VillageDialogue10.ClosedFrame);
            if(quietFrame>=Time.frameCount-1&&quietFrame!=lastQuietFrame){
                lastQuietFrame=quietFrame;
                Ease(Random.Range(15f,24f));
            }
            // Opening the viewfinder never starts a scare. Existing lights can still
            // be photographed. An unrelated surprise yields before the shutter.
            bool blocked=collecting||Controls159.Tap(Cmd.Tune)||movie&&movie.Playing||story.SignalActive||
                FocusLocked(cam,id>=0&&!Sudden(id))||StoryEvents1211.ClearApproach(evidence,cam.transform.position);
            if(blocked||Active&&QuietOnly(id)){
                if(id>=0)EndEncounter(true);
                suspended=true;
                return;
            }
            if(suspended){suspended=false;Ease(7);}
            if(id>=0){
                if(id>=Regional&&!StayHere(cam)){EndEncounter(true);return;}
                // Leaving the room or walking out of the area breaks the illusion.
                if(id>=NightStart&&((cam.transform.position-from).sqrMagnitude>32*32||
                    (Catalog[id].place==Area.Home&&weather&&!weather.indoors&&elapsed>.5f))){
                    EndEncounter(true);return;
                }
                float old=elapsed;elapsed+=Time.deltaTime*Rate(id);
                if(elapsed>=Catalog[id].seconds){
                    EndEncounter(false);return;
                }
                Paint(elapsed/Catalog[id].seconds);
                // Record a witnessed beat before another system snapshots this frame.
                if(id<Regional&&Understood&&!Known(id))SaveSighting();
                if(id>=Regional){ScorePlace(old);return;}
                if(id>=MysteryStart){PlayMystery(old);return;}
                for(int beat=0;beat<(id>=NightStart?3:2);beat++)
                    if(old<timing[beat]&&elapsed>=timing[beat])Echo(beat+1);
                return;
            }
            TrackHouse(cam.transform.position);
            if(movie&&movie.ReviewReady||Controls159.Tap(Cmd.Use))return;
            float dark=weather?1-weather.Daylight:0;
            // Crossing the threshold repeatedly during a storm must not erase the
            // recovery interval of a just-completed or interrupted encounter.
            if(!wasDark&&dark>=.8f&&previous<0&&wait>24&&Time.time>=reprieve)
                wait=Mathf.Min(wait,UnityEngine.Random.Range(18f,28f));
            wasDark=dark>=.8f;
            float rain=weather?weather.intensity:0;
            int total=evidence.Pace;
            if(!Menu16.FreeExploration&&(total>=16||total<2||evidence.LeavingRoom)){
                SetPressure(0);return;
            }
            TrackWalk(cam.transform.position);
            float pressure=Buildup(cam.transform.position,total,dark,rain);
            if(Time.time<calmUntil||Time.time<Phenomena12.RestUntil||band==PressureBand.Calm)return;
            // Calm stretches still leave room for scripted findings and voluntary field work.
            wait-=Time.deltaTime*(Menu16.FreeExploration?1:Mathf.Lerp(.66f,1.32f,pressure));
            if(Time.time<nextProbe)return;
            if(wait>0){
                // Brief opportunities at the pier, altar and receiver should not
                // require waiting out a whole ambient cycle in the same room.
                if(Time.time<placeAfter||dark<.38f)return;
                eye=cam;nextProbe=Time.time+2.3f;
                int near=Address(weather&&weather.indoors?Area.Home:Locate(cam.transform.position),
                    Menu16.FreeExploration?16:total,dark);
                if(near<0||DelayForSilence(pressure))return;
                Begin(near,cam);return;
            }
            nextProbe=Time.time+6;
            eye=cam;
            int selected=Choose(weather&&weather.indoors?Area.Home:Locate(cam.transform.position),Menu16.FreeExploration?16:total,dark,rain);
            if(selected<0||DelayForSilence(pressure))return;
            Begin(selected,cam);
        }

        void Begin(int index,Camera cam){
            id=index;eye=cam;elapsed=0;observed=false;
            from=cam.transform.position;
            forward=Vector3.ProjectOnPlane(cam.transform.forward,Vector3.up).normalized;
            if(forward.sqrMagnitude<.5f)forward=Vector3.forward;
            right=Vector3.Cross(Vector3.up,forward);
            center=from+forward*(id>=18?3.7f:16);
            if(id<6)center=new Vector3(Mathf.Min(-69,from.x-12),1.5f,from.z+Mathf.Sign(forward.z)*9);
            if(Landmark(id))center=sites[id-24];
            if(id==28){
                center=from+forward*22;
                center.x=Mathf.Min(-72,center.x);
                center.y=-.18f;
            }
            if(index>=Regional){PreparePlace();if(id<0)return;}
            else if(index>=MysteryStart)PrepareMystery();
            else if(index>=32){
                center=from+forward*(id<34?19:id<36?7:id<38?12:2);
                if(id<34){center.x=Mathf.Min(-73,center.x);center.y=-.15f;}
                watcher=from;still=0;
            }
            if(id==31||id==39||id==42){
                if(!slats)slats=Slats();
                spill.type=LightType.Spot;spill.range=8.4f;
                spill.spotAngle=81;spill.innerSpotAngle=68;spill.cookie=slats;
            }
            focus=center;
            Phenomena12.Rest(Catalog[id].seconds/Rate(id)+18);
            if(id<MysteryStart){
                timing=id>=32?score[id-32]:new Vector3(2.7f,5.4f,9.4f);
                if(id<28){
                    timing.x+=Random.Range(-.65f,.7f);
                    timing.y+=Random.Range(-.8f,.93f);
                }
                Echo(0);
            }
            Paint(0);
        }
        void Echo(int n){
            if(id>=32){EchoBank(n);return;}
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
            if(id>=NightStart){
                var sound=Catalog[id].sound;
                if(id==28){
                    p=Vector3.Lerp(from,center,.38f)+right*(6-4*n);
                    if(n==1||n==3)sound=n==1?Cue.Wake:Cue.Splash;
                    if(n==2){
                        AmbientSound130.Play(Cue.Batel,AmbientSound130.Bus.Fenomenos,from+forward*3+right*2,.62f,true);
                        return;
                    }
                }else if(id==29){
                    p=from+forward*(6-3*n)+offset*(5-.83f*n);
                    if(n==1)sound=Cue.Leaves;
                    if(n==3)sound=Cue.Wood;
                }else if(id==30){
                    p=from+forward*(8-3*n)+Vector3.up*3.5f+right*(6-4*n);
                    if(n==1||n==2)sound=n==1?Cue.Wick:Cue.Static;
                }else{
                    p=from+offset*1.32f+forward*(1.5f-.63f*n);
                    if(n==1||n==2)sound=n==1?Cue.Creak:Cue.Switch;
                }
                AmbientSound130.Play(sound,AmbientSound130.Bus.Fenomenos,p,n==3?.27f:.51f,true,1-.064f*n);
                return;
            }
            AmbientSound130.Play(Catalog[id].sound,AmbientSound130.Bus.Fenomenos,p,.54f-n*.074f,true,
                id==10?1-.19f*n:1);
        }
        static Texture2D Slats(){
            var tex=new Texture2D(96,96,TextureFormat.RGBA32,false,true){
                name="Frestas da veneziana",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
            var data=new Color32[96*96];
            for(int y=0;y<96;y++)for(int x=0;x<96;x++){
                float px=(x-47.5f)/48f,py=(y-47.5f)/48f;
                float edge=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.59f,.87f,Mathf.Max(Mathf.Abs(px),Mathf.Abs(py))));
                float band=Mathf.Repeat(py*4.5f+.27f*px,1);
                float gap=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.24f,.42f,band))*
                    (1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.72f,.87f,band)));
                float k=edge*(.04f+gap*.96f)*(Mathf.Abs(px)<.045f?.08f:1);
                data[96*y+x]=new Color(k,k,k,1);
            }
            tex.SetPixels32(data);tex.Apply();return tex;
        }
        void Column(Vector3 at,float width,float height,float lean,float level){
            Shader.SetGlobalVector(Shaft,new Vector4(at.x,at.y,at.z,level*(AmbientSound130.ReduceFlashes?.32f:1)));
            Shader.SetGlobalVector(Spread,new Vector4(width,height,lean,0));
        }
        readonly RaycastHit[] sightLine=new RaycastHit[24];
        bool ClearSight(Vector3 target){
            var ray=target-eye.transform.position;
            float range=ray.magnitude;
            if(range<.01f)return false;
            int n=Physics.RaycastNonAlloc(eye.transform.position,ray/range,sightLine,range,~0,QueryTriggerInteraction.Ignore);
            if(n==sightLine.Length)return false;
            for(int j=0;j<n;j++){
                var hit=sightLine[j].collider;
                // Safety volumes across the river stop movement but are optically empty.
                if(hit is BoxCollider&&hit.name is "Map boundary" or "North side boundary" or
                    "Northern boundary" or "Side boundary" or "Forest boundary" or "Creek safety boundary" or
                    "East boundary" or "Eastern boundary")continue;
                if(hit is CharacterController&&reporter&&hit.transform==reporter.transform)continue;
                return false;
            }
            return true;
        }
        void Flare(int i,Vector3 p,float size,float visibility,Color color){
            var r=sparks[i];r.enabled=visibility>.012f;
            r.transform.position=p;r.transform.localScale=Vector3.one*size;
            color.a=visibility*Accent*(AmbientSound130.ReduceFlashes?.38f:.93f);
            values.SetColor("_BaseColor",color);r.SetPropertyBlock(values);
            if(i==0)focus=p;
            if(!r.enabled)return;
            visibleNow=true;
            if(!observed&&(id<MysteryStart||visibility>.1f)&&InSight(p))observed=true;
        }
        bool InSight(Vector3 p){
            var v=eye.WorldToViewportPoint(p);
            return v.z>0&&v.x>.02f&&v.x<.98f&&v.y>.02f&&v.y<.98f&&ClearSight(p);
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
            if(id>=Regional){DrawPlace(u,cold,amber);return;}
            if(id>=MysteryStart){DrawMystery(u,cold,amber,mint);return;}
            if(id>=32){DrawEncounter(u,amp,rise,cold,amber,mint);return;}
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
                case 28:{
                    // The ripples lead the descending beam, then persist as it lifts.
                    float pool=Mathf.Sin(Mathf.PI*Mathf.Clamp01((u-.11f)/.83f));
                    float level=pool*pool;
                    var water=center+Vector3.forward*(8*drift);
                    float height=3.1f+9*(1-level);
                    float tilt=4*drift;
                    float gain=AmbientSound130.ReduceFlashes?.32f:1;
                    Shader.SetGlobalVector(Wake,new Vector4(water.x,water.z,u*41,amp*gain));
                    Column(water,5,height,tilt,level);
                    Flare(0,water+Vector3.up*height+right*tilt,1.48f,amp,cold);
                    Flare(1,water+Vector3.up*.54f,.67f,level,mint);
                    // After the long pause in Batel the return travels across the current.
                    float since=u*Catalog[28].seconds-6.84f;
                    float answer=Mathf.SmoothStep(0,1,since/.7f)*Mathf.SmoothStep(0,1,(6-since)/2);
                    var echo=water+right*(7.7f-.91f*since);
                    Flare(2,echo+Vector3.up*(.47f+.17f*level),.89f,answer,amber);
                    Shader.SetGlobalVector("_Batel",new Vector4(echo.x,echo.z,since,answer*gain));
                    Shader.SetGlobalVector("_ColaresGlimmer",new Vector4(water.x,height,water.z,amp*gain));
                    break;
                }
                case 29:{
                    float along=Mathf.SmoothStep(14,4,Mathf.InverseLerp(.12f,.84f,u));
                    float near=Mathf.Clamp01((u-.14f)*4)*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.69f,.93f,u)));
                    var root=from+forward*along+right*(Mathf.Cos(8*rise)*2.05f);
                    // Follow the moving glint with the torch and it slips back into the brush.
                    var lamp=reporter?reporter.HandLight:null;
                    float aim=lamp&&lamp.isActiveAndEnabled?Vector3.Dot(lamp.transform.forward,
                        (root-Vector3.up*.8f-lamp.transform.position).normalized):0;
                    float exposure=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.89f,.979f,aim));
                    retreat=Mathf.MoveTowards(retreat,exposure,Time.deltaTime*(exposure>retreat?1.6f:.74f));
                    root+=(forward*3.6f-right*1.5f)*retreat;
                    near*=1-.87f*retreat;
                    root.y=Mathf.Max(.34f,from.y-.96f);
                    Flare(0,root,.49f,near*.9f,mint);
                    Flare(1,root+right*1.18f+Vector3.up*.14f,.26f,near*arc,cold);
                    Column(root-Vector3.up*.58f,2.36f,3.35f,.45f,near*.5f);
                    noise=amp*.73f;
                    break;
                }
                case 30:{
                    float slide=Mathf.SmoothStep(-10,10,Mathf.InverseLerp(.09f,.96f,u));
                    var foot=from+forward*14+right*slide;
                    foot.y=from.y-1.52f;
                    float h=7.5f+1.1f*Mathf.Sin(7*u);
                    var top=foot+Vector3.up*h-right*1.35f;
                    Column(foot,6.8f,h,-1.35f,amp*.81f);
                    Flare(0,top,1.35f,amp,cold);
                    Flare(1,top+right*1.88f,.59f,amp*rise,mint);
                    Flare(2,top-right*1.88f,.52f,amp*(1-rise),amber);
                    noise=amp*.81f;
                    break;
                }
                case 31:{
                    // A projected pattern, so the bands break on the furniture and walls.
                    float pass=Mathf.Cos(u*Mathf.PI*2);
                    focus=from+right*(.94f*pass)+Vector3.up*.31f;
                    spill.transform.rotation=Quaternion.LookRotation(forward-right*(.72f*pass)-Vector3.up*.36f);
                    noise=amp*.75f;visual=false;break;
                }
                default:visual=false;break;
            }
            if(!visual&&u>.38f)observed=true;
            if(id<6&&id!=3||id==26)Shader.SetGlobalVector("_ColaresGlimmer",new Vector4(focus.x,focus.y,focus.z,amp*(AmbientSound130.ReduceFlashes?.34f:1)));
            spill.enabled=id==19||id==22||id==7||id==11||id>=24;
            if(spill.enabled){
                spill.transform.position=id==30?focus-Vector3.up*4:focus;
                spill.color=id==25?amber:id<12||id==24||id==29?mint:cold;
                spill.intensity=amp*(1-.92f*retreat)*(id==31?18:id==30?24:id==29?5.3f:id>=24?6:id<12?4:2.2f)*(AmbientSound130.ReduceFlashes?.3f:1);
            }
        }
    }
}
