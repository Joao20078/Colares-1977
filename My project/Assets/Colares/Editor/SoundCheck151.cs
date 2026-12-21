using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;
using Track=Colares.DynamicMusic.Track;

namespace Colares.EditorTools
{
    public static class SoundCheck151
    {
        static bool Before=>Array.IndexOf(Environment.GetCommandLineArgs(),"-rc155Before")>=0;
        static bool FieldSession=>Array.IndexOf(Environment.GetCommandLineArgs(),"-ultimate157")>=0;
        static string Root=>FieldSession?"QA/Screenshots/UltimateAmazon/Field/":"QA/Screenshots/TheLivingIsland/";
        static string Folder=>Root+(Before?"Before/":"After/");
        static bool WithUI=>Array.IndexOf(Environment.GetCommandLineArgs(),"-islandUI")>=0;
        static int uiFrame,uiStage,previousFrame;
        static double sampling;
        static readonly System.Collections.Generic.List<float> frameTimes=new();
        static readonly bool Profiling=Array.IndexOf(Environment.GetCommandLineArgs(),"-islandProfile")>=0;
        static double measureStart;
        static void ProfileGameView(){
            double now=EditorApplication.timeSinceStartup;
            if(now-sampling<10)return;
            if(frameTimes.Count==0)measureStart=now;
            frameTimes.Add(Time.unscaledDeltaTime*1000);
            if(now-measureStart<30)return;
            var eye=InteractionFocus120.View();
            int layer=LayerMask.NameToLayer("Detalhes da vila");
            float cutoff=layer>=0&&eye?eye.layerCullDistances[layer]:0;
            if(!eye||!eye.enabled||cutoff<=0||Time.timeScale<=0)throw new InvalidDataException("Câmera ou distância dos detalhes");
            frameTimes.Sort();
            int n=frameTimes.Count;
            Debug.Log($"RC156 Game View estática {Screen.width}x{Screen.height}, foco={Application.isFocused}, {n} quadros em {now-measureStart:F2} s, {(n-1)/(now-measureStart):F1} FPS, p95={frameTimes[(n-1)*95/100]:F1} ms, corte={cutoff} m, {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576} MiB alocados, {SystemInfo.processorType}, {SystemInfo.graphicsDeviceName}");
            End(0);
        }
        static void PhotographUI(Menu16 menu,Cinematic15 cine)
        {
            if(!menu||!cine||Time.frameCount==previousFrame)return;
            previousFrame=Time.frameCount;
            Application.runInBackground=true;
            if(uiStage==3&&Profiling){
                ProfileGameView();return;
            }
            if(uiStage>=4){
                if(cine.Playing)cine.SendMessage("Finish");
                var page=Object.FindAnyObjectByType<Notebook107>();
                if(page){
                    var type=typeof(Notebook107);
                    type.GetProperty("IsOpen").SetValue(null,true);
                    type.GetField("open",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).SetValue(page,true);
                }
            }
            if(++uiFrame<25)return;
            uiFrame=0;
            Debug.Log($"RC156 Game View {Screen.width}×{Screen.height}, passo {uiStage}");
            switch(uiStage++){
                case 0:
                    if(!Profiling)
                        ScreenCapture.CaptureScreenshot(Folder+"menu.png");
                    break;
                case 1:
                    menu.SendMessage("Resume");
                    if(!cine.Playing)typeof(Cinematic15).GetMethod("Begin",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(cine,new object[]{0});
                    break;
                case 2:
                    if(cine.Playing)cine.SendMessage("Finish");
                    typeof(Cinematic15).GetField("next",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).SetValue(cine,9);
                    sampling=EditorApplication.timeSinceStartup;
                    break;
                case 3:
                    Debug.Log($"RC156 exploração Game View amostra 25 quadros {25/(EditorApplication.timeSinceStartup-sampling):F1} fps");
                    sampling=EditorApplication.timeSinceStartup;
                    var book=Object.FindAnyObjectByType<Notebook107>();
                    typeof(Notebook107).GetField("open",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).SetValue(book,true);
                    break;
                case 4:
                    Debug.Log($"RC156 Game View amostra 25 quadros {25/(EditorApplication.timeSinceStartup-sampling):F1} fps, memória alocada Unity {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576} MiB, {SystemInfo.graphicsDeviceName}");
                    Debug.Log($"RC156 livro={Notebook107.IsOpen} tempo={Time.timeScale} cinema={cine.Playing} foco={Application.isFocused}");
                    ScreenCapture.CaptureScreenshot(Folder+"diario.png");break;
                case 5:
                    var display=Object.FindAnyObjectByType<RetroDisplay36>();
                    if(display)display.SetFilter(2);
                    break;
                case 6: ScreenCapture.CaptureScreenshot(Folder+"diario-nativo.png");break;
                case 7: End(File.Exists(Folder+"menu.png")&&File.Exists(Folder+"diario.png")?0:1);break;
            }
        }
        const string Key="Colares.AudioQA";
        public static void Run()
        {
            var shader=AssetDatabase.LoadAssetAtPath<Shader>("Assets/Colares/Resources/ColaresHalo.shader");
            if(!shader||!shader.isSupported||ShaderUtil.ShaderHasError(shader))
                throw new InvalidDataException(!shader?"Shader ausente":string.Join(" | ",ShaderUtil.GetShaderMessages(shader).Select(m=>m.message)));
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"-register157")>=0)Village151.Register157();
            else Reconstruction150.Audit();
            var residents=Object.FindObjectsByType<VillageResident10>();
            Directory.CreateDirectory(Folder);
            if(Before&&GameObject.Find("Encomendas 156"))
                throw new InvalidDataException("A cena da ilha não pode substituir as capturas da RC155.");
            if(!Profiling)Village151.Portrait(residents,"island-"+Folder);
            File.WriteAllLines("QA/RC151-rig.tmp",residents.SelectMany(r=>r.GetComponentsInChildren<Transform>(true)
                .Select(t=>$"{r.name} {t.parent.name}/{t.name} {t.localPosition:F3} {t.localScale:F3} {(t.TryGetComponent<MeshFilter>(out var f)?f.sharedMesh.name:"-")} {(t.TryGetComponent<Renderer>(out var r1)?r1.sharedMaterial.name:"-")}")));
            SessionState.SetBool(Key,true);
            EditorApplication.EnterPlaymode();
        }

        static int phase;
        static int errors;
        static double start,next;
        static float[] buffer=new float[2048];
        static double sum,peak;
        static int frames;
        static AudioSource[] ambience;
        static int[] cursors;
        [InitializeOnLoadMethod]
        static void Boot()
        {
            if((!Application.isBatchMode&&!WithUI)||!SessionState.GetBool(Key,false))return;
            start=EditorApplication.timeSinceStartup;
            EditorApplication.update+=Tick;
        }

        static RadioBroadcast29 receiver;
        static Television106 television;
        static void Appliances()
        {
            var sets=Object.FindObjectsByType<RadioBroadcast29>();
            television=Object.FindAnyObjectByType<Television106>();
            if(sets.Length!=13||!television||television.Count!=7||sets.Any(r=>!r.staticNoise||r.broadcasts.Length!=3||r.broadcasts.Any(c=>!c||c.samples==0)))
                throw new InvalidDataException("Instalação dos aparelhos");
            receiver=sets[0];receiver.Toggle();receiver.Next();television.Switch(0);
        }
        static void CheckInterference(Phenomena12 signal)
        {
            var channels=receiver.GetComponents<AudioSource>();
            var crt=Object.FindObjectsByType<AudioSource>().FirstOrDefault(s=>s.clip&&s.clip.name=="CRT static"&&s.isPlaying);
            var dial=channels.First(s=>s.clip==receiver.broadcasts[1]);
            var hiss=channels.First(s=>s.clip==receiver.staticNoise);
            if(!crt||crt.pitch>=.99f||!dial.isPlaying||!hiss.isPlaying||hiss.volume<=.13f||dial.volume>=.64f||
                channels.Any(s=>s.spatialBlend!=1||!s.loop||!s.outputAudioMixerGroup))
                throw new InvalidDataException("Interferência em Play Mode");
            Debug.Log($"RC153 rádio {dial.clip.name} volume={dial.volume:F2} estática={hiss.volume:F2} CRT={crt.pitch:F2} fauna={Phenomena12.Wildlife:F2}");
            television.Switch(0);receiver.Toggle();
            if(crt.isPlaying||channels.Any(s=>s.isPlaying))throw new InvalidDataException("Desligamento dos aparelhos");
            Views(signal);
        }
        static void CheckWindow()
        {
            var atmosphere=Object.FindAnyObjectByType<CinematicAtmosphere133>();
            const System.Reflection.BindingFlags hidden=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
            var type=typeof(CinematicAtmosphere133);
            var detect=type.GetMethod("WindowView",hidden);
            var animate=type.GetMethod("Animate",hidden);
            var camera=new GameObject("Teste de janela").AddComponent<Camera>();
            var house=GameObject.Find("Casa 0").transform;
            var old=RenderTexture.active;
            var rt=RenderTexture.GetTemporary(960,540,24);
            var frame=new Texture2D(960,540,TextureFormat.RGB24,false);
            try{
                camera.transform.position=house.TransformPoint(-1.67f,2.37f,-1.44f);
                camera.transform.rotation=house.rotation;
                if((bool)detect.Invoke(atmosphere,new object[]{camera}))throw new InvalidDataException("Janela atrás da câmera");
                camera.transform.LookAt(house.TransformPoint(-1.88f,2.31f,-2.95f));
                if(!(bool)detect.Invoke(atmosphere,new object[]{camera}))throw new InvalidDataException("Visada da janela");
                type.GetField("window",hidden).SetValue(atmosphere,true);
                animate.Invoke(atmosphere,new object[]{4f});
                if(Phenomena12.Wildlife>.001f||CinematicAtmosphere133.Strength<.99f)throw new InvalidDataException("Silêncio da mata");
                camera.targetTexture=rt;camera.Render();camera.Render();RenderTexture.active=rt;
                frame.ReadPixels(new Rect(0,0,960,540),0,0);frame.Apply();
                File.WriteAllBytes(Folder+"janela.png",frame.EncodeToPNG());
                animate.Invoke(atmosphere,new object[]{8f});
                if(Phenomena12.Wildlife<.999f)throw new InvalidDataException("Retorno da mata");
                Debug.Log("RC153 janela, rejeição de olhar oposto, silêncio e retorno da fauna aprovados");
            }finally{
                camera.targetTexture=null;RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);
                Object.Destroy(camera.gameObject);Object.Destroy(frame);
            }
        }
        static void Views(Phenomena12 signal=null)
        {
            var sky=Object.FindAnyObjectByType<AtmosphericWeather26>();
            var view=new GameObject("Prova de luz").AddComponent<Camera>();
            var target=RenderTexture.GetTemporary(960,540,24);
            var old=RenderTexture.active;
            var photo=new Texture2D(960,540,TextureFormat.RGB24,false);
            void Shot(string file,Vector3 p,Vector3 look)
            {
                view.transform.position=p;view.transform.LookAt(look);
                view.Render();view.Render();
                RenderTexture.active=target;
                photo.ReadPixels(new Rect(0,0,960,540),0,0);
                photo.Apply();File.WriteAllBytes(Folder+file+".png",photo.EncodeToPNG());
            }
            try
            {
                view.targetTexture=target;
                if(signal){
                    sky.ApplyPeriod(0);
                    var eye=new Vector3(-63,2.2f,signal.apparition.position.z-15);
                    var aim=signal.apparition.position*.5f+new Vector3(0,-1,0);
                    aim.x=signal.apparition.position.x;aim.z=signal.apparition.position.z;
                    var halo=Resources.Load<Shader>("ColaresHalo");
                    if(!halo||!halo.isSupported||ShaderUtil.ShaderHasError(halo))
                        throw new InvalidDataException(!halo?"Shader do clarão ausente":"Shader do clarão "+string.Join(" | ",ShaderUtil.GetShaderMessages(halo).Select(m=>m.message)));
                    Shot("rio",eye,aim);
                    Shot("sinal",new Vector3(-64,1.85f,-32),new Vector3(-80,5,-13));
                    if(Shader.GetGlobalFloat("_CanoeCutCount")<1)throw new InvalidDataException("Recorte das canoas");
                    return;
                }
                foreach(int count in new[]{0,2,4})
                {
                    sky.ApplyPeriod(AtmosphericWeather26.Period(count));
                    string period=count==0?"dia":count==2?"tarde":"noite";
                    Shot(period,new Vector3(1,1.82f,-72),new Vector3(-11,2.1f,-60));
                    Shot("rua-"+period,new Vector3(-1,1.83f,-72),new Vector3(1,1.9f,-48));
                }
                var torch=Object.FindAnyObjectByType<Interaction17>().flashlight;
                if(torch){
                    var oldPos=torch.transform.position;
                    var oldRot=torch.transform.rotation;
                    var enabled=torch.enabled;
                    var eye=new Vector3(-3,1.71f,-65);
                    var aim=new Vector3(-10,1.3f,-65);
                    torch.enabled=true;
                    torch.transform.SetPositionAndRotation(eye+Vector3.down*.15f,Quaternion.LookRotation(aim-eye));
                    Debug.Log($"RC156 foco cd={torch.intensity:F2} alcance={torch.range} sombras={torch.shadows}");
                    Shot("lanterna",eye,aim);
                    torch.transform.SetPositionAndRotation(oldPos,oldRot);
                    torch.enabled=enabled;
                }
                sky.ApplyPeriod(1);
                Shot("fachada",new(-2,1.7f,-65),new(-11,2.1f,-65));
                Shot("margem",new(-51,1.66f,-31),new(-53,1,-14));
                Shot("encontro",new(-1.4f,1.65f,-35),new(-9,1.65f,-32));
                Shot("geral",new(5,5,-73),new(-4,1,-47));
                var home=GameObject.Find("Casa 0/RC06 Interior").transform;
                var canoe=GameObject.Find("RC07 Waterfront/Fishing canoe 2").transform;
                Shot("sala",home.TransformPoint(-.45f,1.58f,2.47f),home.TransformPoint(0,.96f,-.9f));
                Shot("cozinha",home.TransformPoint(.04f,1.54f,-2.55f),home.TransformPoint(0,.91f,1.87f));
                Shot("canoa",canoe.TransformPoint(-3,2.1f,-1.44f),canoe.TransformPoint(0,.02f,0));
                Shot("cais",new Vector3(-52,2.12f,-32),new Vector3(-65,1.15f,-34));
                foreach(var r in Object.FindObjectsByType<MeshRenderer>().Where(r=>r.enabled&&r.bounds.center.x>23&&r.bounds.center.x<70&&Mathf.Abs(r.bounds.center.z)<18&&r.bounds.center.y>3).GroupBy(r=>r.name)){
                    var f=r.First();Debug.Log($"RC156 mata {r.Key} {r.Count()} {f.bounds.size:F1} {f.transform.parent?.name}");
                }
                Shot("mata",new Vector3(31,1.72f,0),new Vector3(47,2.45f,0));
                Shot("trilha",new Vector3(64,1.75f,0),new Vector3(83,2.32f,0));
                Shot("venda",new Vector3(1,1.8f,104),new Vector3(12,2,115));
                if(!Before){
                    Shot("estiva",new Vector3(-45.35f,2.11f,-26),new Vector3(-56.6f,2,-24.11f));
                    Shot("banca",new Vector3(1,1.78f,-35),new(5.8f,1.32f,-32));
                    Shot("papeis",new Vector3(-58.94f,2.64f,-21.54f),new(-58.33f,1.64f,-20.45f));
                    Shot("peixaria",new Vector3(-57.38f,2.29f,-24.42f),new Vector3(-57.5f,1.99f,-20));
                    sky.ApplyPeriod(0);Encounters(view,Shot);sky.ApplyPeriod(1);
                }
                Shot("capela",new Vector3(-5,1.84f,170),new Vector3(0,2.8f,182));
                foreach(var actor in Object.FindObjectsByType<VillageResident10>())
                {
                    var p=actor.transform.position;
                    int id=Objectives1201.ResidentIndex(actor.residentName);
                    Debug.Log($"RC151 rotina {actor.name} {actor.RoutineState} {p}");
                    if(id>=6)Shot("morador-"+id,p+actor.transform.forward*1.92f+Vector3.up*1.49f,p+Vector3.up*1.24f);
                    if(id==0)Shot("pesca",p+new Vector3(-2,1.75f,2.7f),p+new Vector3(0,1,.45f));
                    if(id==5)Shot("posto",p+new Vector3(1.6f,1.35f,-2),p+Vector3.up*.92f);
                }
            }
            finally
            {
                sky.ApplyPeriod(sky.Daylight);
                view.targetTexture=null;RenderTexture.active=old;RenderTexture.ReleaseTemporary(target);
                Object.Destroy(photo);Object.Destroy(view.gameObject);
            }
        }
        // Isolate the score after the integrated scene checks. Drive the same envelopes
        // at fixed intervals so the tests don't depend on Editor frame rate.
        static int step, ticks, positionBeforePause;
        static AudioSource[] players;
        static System.Action<Track,bool,bool,bool,float> mix;
        static double settle;
        static float strongest;
        static readonly Track[] sequence = {
            Track.Menu, Track.Arrival, Track.Day, Track.Investigation, Track.Night,
            Track.Suspense, Track.Incident, Track.Lights, Track.Climax, Track.Ending,
            Track.Silence, Track.Day, Track.Night, Track.Day,
            Track.Wharf, Track.Room, Track.Canopy, Track.Crossing
        };

        static void CheckStoredLevels()
        {
            const System.Reflection.BindingFlags flags=System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic;
            var audio=typeof(AmbientSound130);
            var levels=(float[])audio.GetField("gains",flags).GetValue(null);
            var saved=(float[])levels.Clone();
            var prefix="QA.Music."+Guid.NewGuid().ToString("N")+".";
            int music=(int)AmbientSound130.Bus.Musica;
            try
            {
                levels[music]=.31f;
                audio.GetMethod("WriteLevels",flags).Invoke(null,new object[]{prefix});
                PlayerPrefs.Save();
                levels[music]=1;
                audio.GetMethod("ReadLevels",flags).Invoke(null,new object[]{prefix});
                if(!Mathf.Approximately(levels[music],.31f)||!Mathf.Approximately(PlayerPrefs.GetFloat(prefix+"Sound.Musica"),.31f))
                    throw new InvalidDataException("Preferência musical");
                for(int i=0;i<levels.Length;i++)
                    if(i!=music&&levels[i]!=saved[i])throw new InvalidDataException("Volumes vinculados");
                Debug.Log("RC152 volume musical persistido e recuperado com chave isolada");
            }
            finally
            {
                saved.CopyTo(levels,0);
                for(int i=0;i<levels.Length;i++)
                    PlayerPrefs.DeleteKey(prefix+(i==0?"Volume":"Sound."+(AmbientSound130.Bus)i));
                PlayerPrefs.Save();
                AmbientSound130.SetMix();
            }
        }

        static void StartMusicChecks(DynamicMusic director)
        {
            Track Pick(int total=0, int scene=-1, bool menu=false, bool study=false, bool incident=false,
                bool light=false, bool uneasy=false, bool quiet=false) =>
                DynamicMusic.Choose(menu,scene,total,AtmosphericWeather26.Period(total),light,incident,study,uneasy,quiet);
            if (Pick(menu:true)!=Track.Menu || Pick(scene:0)!=Track.Arrival ||
                Pick(1)!=Track.Day || Pick(5)!=Track.Night || Pick(10,uneasy:true)!=Track.Suspense ||
                Pick(4,study:true)!=Track.Investigation || Pick(3,incident:true)!=Track.Incident ||
                Pick(9,light:true,study:true)!=Track.Lights || Pick(14)!=Track.Climax ||
                Pick(0,scene:9)!=Track.Suspense||Pick(0,scene:9,light:true)!=Track.Lights||Pick(0,scene:9,quiet:true)!=Track.Silence||
                Pick(16)!=Track.Ending || Pick(5,quiet:true)!=Track.Silence ||
                Pick(15,quiet:true)!=Track.Silence || Pick(4,2,study:true)!=Track.Incident ||
                Pick(12,6,study:true)!=Track.Suspense)
                throw new InvalidDataException("Seleção de música");
            if(!Before){
                var methodArea=typeof(DynamicMusic).GetMethod("Landscape",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
                var area=(Func<Vector3,float,Track,Track>)methodArea.CreateDelegate(typeof(Func<Vector3,float,Track,Track>),director);
                if(area(new(-59,1,-32),1,Track.Day)!=Track.Wharf||
                   area(new(48,1,8),0,Track.Night)!=Track.Canopy||
                   area(Vector3.zero,1,Track.Day)!=Track.Day||
                   area(new(35,1,8),1,Track.Day)!=Track.Suspense||
                   area(new(27,1,8),1,Track.Day)!=Track.Suspense||
                   area(new(194,1,8),0,Track.Night)!=Track.Silence||
                   area(new(238,1,35),0,Track.Night)!=Track.Investigation||
                   area(Vector3.zero,.38f,Track.Day)!=Track.Night||
                   area(Vector3.zero,.46f,Track.Day)!=Track.Day)
                    throw new InvalidDataException("Música da mata, igarapé e cabana");
                Debug.Log("RC157 transições da mata, ponte, cabana e amanhecer aprovadas");
            }
            CheckStoredLevels();
            director.enabled=false;
            players=director.GetComponentsInChildren<AudioSource>().Where(s=>s.name.StartsWith("Música ")).ToArray();
            if(players.Length!=2)throw new InvalidDataException("Fontes de música");
            var method=typeof(DynamicMusic).GetMethod("Mix",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
            mix=(System.Action<Track,bool,bool,bool,float>)method.CreateDelegate(typeof(System.Action<Track,bool,bool,bool,float>),director);
            step=ticks=0;
            settle=0;
            phase=8;
        }

        static void MusicChecks(double now)
        {
            var cue=sequence[step];
            bool talk=step==11;
            bool important=cue==Track.Incident||cue==Track.Lights;
            var first=players[0];
            var second=players[1];
            float a=first.volume,b=second.volume;
            mix(cue,talk,false,important,.05f);
            ticks++;
            if(Mathf.Abs(first.volume-a)>.085f || Mathf.Abs(second.volume-b)>.085f)
                throw new InvalidDataException("Salto de volume "+cue);
            if(ticks==12 && step==12) {step++;ticks=0;return;}
            if(ticks==14 && step>=1 && step<=9 && !(first.volume>0 && second.volume>0))
                throw new InvalidDataException("Transição sem sobreposição "+cue);
            if(ticks<56)return;
            if(settle==0)settle=now+.55;
            var source=first.volume>second.volume?first:second;
            if(cue!=Track.Silence){
                var samples=new float[1024];
                source.GetOutputData(samples,0);
                foreach(var sample in samples)strongest=Mathf.Max(strongest,Mathf.Abs(sample));
            }
            if(now<settle)return;
            if(cue==Track.Silence){
                if(first.isPlaying||second.isPlaying||first.volume+second.volume>0)
                    throw new InvalidDataException("Silêncio");
            }else{
                if(!source.clip||!source.isPlaying||source.clip.name!=((int)cue).ToString("00")||
                   source.loop!=(cue!=Track.Arrival&&cue!=Track.Ending)||strongest<.00001f)
                    throw new InvalidDataException("Reprodução "+cue+" pico "+strongest);
                float expected=.28f*(talk?.19f:important?.45f:1);
                if(Mathf.Abs(source.volume-expected)>.002f)throw new InvalidDataException("Atenuação "+cue);
            }
            if(!Before&&cue!=Track.Silence&&
                source.clip!=(Resources.Load<AudioClip>("ColaresOST/Finais/"+((int)cue).ToString("00"))??
                                 Resources.Load<AudioClip>("ColaresOST/Ilha/"+((int)cue).ToString("00"))))
                throw new InvalidDataException("Trilha diferente da partitura "+cue);
            Debug.Log($"RC152 teste {step} {cue} pico={strongest:F5} volume={source.volume:F3}");
            ticks=0;settle=0;strongest=0;
            if(++step==sequence.Length){
                Debug.Log("RC152 seleção, 14 faixas, fades, reversão, atenuação e silêncio aprovados");
                if(Before)End(errors>0?1:0);else phase=9;
            }
        }

        static readonly AmbientSound130.Cue[] effects={
            AmbientSound130.Cue.Wake,AmbientSound130.Cue.Wire,AmbientSound130.Cue.Bell,
            AmbientSound130.Cue.Wood,AmbientSound130.Cue.Leaves,AmbientSound130.Cue.Wick,
            AmbientSound130.Cue.Static,AmbientSound130.Cue.Cricket,AmbientSound130.Cue.Grass,
            AmbientSound130.Cue.Creak,AmbientSound130.Cue.Step,AmbientSound130.Cue.Splash,
            AmbientSound130.Cue.Drip,AmbientSound130.Cue.Paddle,
            AmbientSound130.Cue.Assobio,AmbientSound130.Cue.Resposta,AmbientSound130.Cue.Brejo,
            AmbientSound130.Cue.Palha,AmbientSound130.Cue.Costado,AmbientSound130.Cue.Corrente,
            AmbientSound130.Cue.Copa,AmbientSound130.Cue.Fio,AmbientSound130.Cue.Veneziana
        };
        static int effectIndex;
        static AudioSource effect;
        static double effectStart;
        static void Effects(double now){
            var cue=effects[effectIndex];
            if(!effect){
                var ear=Object.FindObjectsByType<AudioListener>().Single(a=>a.isActiveAndEnabled);
                var bus=(int)cue>=(int)AmbientSound130.Cue.Corrente?AmbientSound130.Bus.Fenomenos:
                    (int)cue>=(int)AmbientSound130.Cue.Assobio?AmbientSound130.Bus.Natureza:AmbientSound130.Bus.Efeitos;
                AmbientSound130.Play(cue,bus,ear.transform.position+ear.transform.forward,.6f,true);
                var expected=cue==AmbientSound130.Cue.Wake?"Banzeiro156":cue.ToString();
                effect=Object.FindObjectsByType<AudioSource>().FirstOrDefault(a=>a.isPlaying&&a.clip&&a.clip.name==expected);
                if(!effect||effect.spatialBlend!=1||effect.outputAudioMixerGroup.name!=bus.ToString())throw new InvalidDataException("Efeito ou rota "+cue);
                effectStart=now;strongest=0;
            }
            effect.GetOutputData(buffer,0);
            foreach(float x in buffer)strongest=Mathf.Max(strongest,Mathf.Abs(x));
            if(now-effectStart<.17 || strongest<.000001f&&now-effectStart<.8)return;
            Debug.Log($"RC156 efeito {cue} pico={strongest:F6} mixer={effect.outputAudioMixerGroup.name}");
            if(strongest<.000001f)errors++;
            effect.Stop();effect=null;
            if(++effectIndex==effects.Length){
                var actor=Object.FindAnyObjectByType<FoundationPlayer>();
                var capsule=actor.GetComponent<CharacterController>();
                capsule.enabled=false;
                actor.transform.position=new Vector3(194.5f,1,8);
                capsule.enabled=true;
                effect=Object.FindObjectsByType<AudioSource>().Single(a=>a.name=="Igarapé");
                // Deliberately interrupt the loop to exercise recovery while the listener is near.
                effect.Stop();effectStart=now;strongest=0;phase=10;
            }
        }
        static void VerifyCreek(double now){
            if(effect.isPlaying&&!effect.isVirtual){
                effect.GetOutputData(buffer,0);
                foreach(float sample in buffer)strongest=Mathf.Max(strongest,Mathf.Abs(sample));
            }
            if(now-effectStart<2.5)return;
            var ear=Object.FindObjectsByType<AudioListener>().Single(a=>a.isActiveAndEnabled);
            float distance=Vector3.Distance(effect.transform.position,ear.transform.position);
            Debug.Log($"RC157 igarapé após interrupção, distância={distance:F1}, pico={strongest:F6}, volume={effect.volume:F3}");
            if(!effect.isPlaying || !effect.loop || effect.timeSamples<=0 || strongest<.00001f ||
               effect.outputAudioMixerGroup.name!="Natureza" || distance>6 || effect.spatialBlend<.99f)
                throw new InvalidDataException("Retomada do igarapé");
            End(errors>0?1:0);
        }

        static void Encounters(Camera view,Action<string,Vector3,Vector3> shot){
            var system=Object.FindAnyObjectByType<AnomalyDirector>();
            if(!system)throw new InvalidDataException("Diretor ausente");
            const System.Reflection.BindingFlags hidden=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
            object Invoke(string name,params object[] args)=>typeof(AnomalyDirector).GetMethod(name,hidden).Invoke(system,args);
            int checkedEvents=0;
            var saved=PlayerPrefs.GetInt(AnomalyDirector.Key,0);
            var t=view.transform;
            var random=UnityEngine.Random.state;
            foreach(AnomalyDirector.Area a in Enum.GetValues(typeof(AnomalyDirector.Area))){
                int pick=(int)Invoke("Choose",a,0,0f,0f);
                if(pick>=0&&AnomalyDirector.Catalog[pick].threshold>0)throw new InvalidDataException("Limiar incorreto");
                int end=(int)Invoke("Choose",a,15,1f,.35f);
                if(end<0||AnomalyDirector.Catalog[end].place!=a)throw new InvalidDataException("Local incorreto");
            }
            var positions=new[]{new Vector3(-1,1.8f,-72),new Vector3(-65,2,-32),new Vector3(61,1.75f,0),GameObject.Find("Casa 0/RC06 Interior").transform.TransformPoint(0,1.55f,1.84f)};
            var axes=new[]{new Vector3(-.15f,.25f,1),new Vector3(-1,.1f,.65f),new Vector3(1,.14f,0),new Vector3(0,0,-1)};
            for(int i=0;i<AnomalyDirector.Catalog.Length;i++){
                var entry=AnomalyDirector.Catalog[i];
                int place=(int)entry.place;
                var pos=positions[place];var axis=axes[place];
                switch(i){
                    case 24:pos=new(194.5f,1.75f,8);axis=new(0,-.075f,1);break;
                    case 25:pos=new(0,1.65f,164);axis=new(0,.18f,1);break;
                    case 26:pos=new(-65,1.75f,-32);axis=new(-1,.05f,-.24f);break;
                    case 27:pos=new(1.2f,1.75f,102);axis=new(-.49f,.32f,1);break;
                }
                t.SetPositionAndRotation(pos,Quaternion.LookRotation(axis));
                Invoke("Begin",i,view);
                if(AnomalyDirector.Current!=i)throw new InvalidDataException("Ativação "+i);
                Invoke("Paint",.29f);Invoke("Paint",.53f);
                if(AnomalyDirector.Hush<=0||!float.IsFinite(AnomalyDirector.Point.x))throw new InvalidDataException("Envoltória "+i);
                if(i==1||i==11||i==15||i==19||i>=24)shot("evento-"+i,pos,pos+axis);
                Invoke("Cancel");
                if(AnomalyDirector.Active||AnomalyDirector.Hush!=0||AnomalyDirector.Noise!=0)throw new InvalidDataException("Restauração "+i);
                checkedEvents++;
            }
            if(saved!=PlayerPrefs.GetInt(AnomalyDirector.Key,0))throw new InvalidDataException("O ensaio alterou o diário");
            UnityEngine.Random.state=random;
            Debug.Log($"RC156 eventos={checkedEvents} em quatro áreas, início, fase intermediária e restauração");
        }
        static void Tick()
        {
            try
            {
                double now=EditorApplication.timeSinceStartup;
                if(now-start>325)throw new TimeoutException();
                if(!EditorApplication.isPlaying||Time.frameCount<1)return;
                if(phase==10){VerifyCreek(now);return;}
                if(phase==9){Effects(now);return;}
                if(phase==8){MusicChecks(now);return;}
                var menu=Object.FindAnyObjectByType<Menu16>();
                var cine=Object.FindAnyObjectByType<Cinematic15>();
                if(WithUI){PhotographUI(menu,cine);return;}
                if(phase==0)
                {

                    Debug.Log($"RC151 áudio volume={AudioListener.volume}, pause={AudioListener.pause}, taxa={AudioSettings.outputSampleRate}");
                    phase=1;next=now+5;
                    return;
                }
                if(phase==3&&now>next-2&&cursors==null){
                    ambience=Object.FindObjectsByType<AudioSource>().Where(a=>a.clip&&
                        (a.name=="Forest"||a.name=="Wind"||a.name=="Canopy calls"||a.name=="River"||
                         a.name=="Rain texture"||a.name=="Atmospheric tone"||a.name=="Igarapé"||a.clip.name=="Amarra de canoa")).ToArray();
                    cursors=ambience.Select(a=>a.timeSamples).ToArray();
                }

                AudioListener.GetOutputData(buffer,0);
                if(now>next-1.8)
                    foreach(float s in buffer){sum+=s*s;peak=Math.Max(peak,Math.Abs(s));frames++;}
                if(now<next)return;
                int ears=Object.FindObjectsByType<AudioListener>().Count(l=>l.isActiveAndEnabled);
                var sources=Object.FindObjectsByType<AudioSource>().Where(a=>a.isPlaying).ToArray();
                Debug.Log($"RC151 fase {phase} ouvintes={ears} cine={cine.Playing} amostras={frames} RMS={Math.Sqrt(sum/Math.Max(1,frames)):F6} pico={peak:F5} fontes={sources.Length} "+string.Join(" ",sources.Select(a=>a.name+"="+a.volume.ToString("F2"))));
                if(phase==2&&!cine.Playing)throw new InvalidDataException("Introdução interrompida");
                if(phase!=6&&!AmbientSound130.SetMix())throw new InvalidDataException("Mixer");
                var director=Object.FindAnyObjectByType<DynamicMusic>();
                if(!director)throw new InvalidDataException("Diretor musical");
                var test=sources.FirstOrDefault(a=>a.transform.parent==director.transform&&a.name.StartsWith("Música ")&&a.volume>.001f);
                Debug.Log($"RC152 fase {phase} trilha={director.Current} volume={director.Duck:F2} arquivo={(test?test.clip.name:"-")}");
                if(phase==4 ? director.Duck!=0||test : !test||test.outputAudioMixerGroup.name!="Musica")
                    throw new InvalidDataException("Roteamento ou pausa da trilha");
                if(phase==1&&director.Current!=DynamicMusic.Track.Menu||
                   phase==2&&director.Current!=DynamicMusic.Track.Arrival||
                   phase==7&&director.Current!=DynamicMusic.Track.Lights)
                    throw new InvalidDataException("Trilha contextual");
                if(test){
                    var block=new float[2048];
                    test.GetOutputData(block,0);
                    Debug.Log($"RC151 DSP={AudioSettings.dspTime:F2} escala={Time.timeScale} amostra={test.timeSamples} saída da trilha={block.Max():F6} virtual={test.isVirtual} mix={test.outputAudioMixerGroup.name}");
                }
                if(frames==0||peak>=1||(phase!=6&&peak<.0005)||(phase==6&&peak>.00012))errors++;
                if(ears!=1)throw new InvalidDataException("Listener");
                sum=peak=frames=0;next=now+5;

                if(phase==1){menu.SendMessage("Resume");if(!cine.Playing)typeof(Cinematic15).GetMethod("Begin",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(cine,new object[]{0});}
                if(phase==2){cine.SendMessage("Finish");typeof(Cinematic15).GetField("next",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).SetValue(cine,9);}
                if(phase==3){
                    int advancing=ambience.Where((a,i)=>a&&a.isPlaying&&a.timeSamples!=cursors[i]).Count();
                    Debug.Log($"RC155 cursores de áudio em avanço {advancing}/{ambience.Length} "+string.Join(", ",ambience.Select(a=>a.name)));
                    int expected=Before?9:10;
                    if(advancing!=expected||ambience.Length!=expected)errors++;
                    if(Array.IndexOf(Environment.GetCommandLineArgs(),"-colaresViews")>=0){Views();}
                    positionBeforePause=test.timeSamples;menu.SendMessage("Pause");next=EditorApplication.timeSinceStartup+5;}
                if(phase==4){
                    var paused=director.GetComponentsInChildren<AudioSource>().First(s=>s.name.StartsWith("Música ")&&s.clip);
                    float drift=(paused.timeSamples-positionBeforePause)/(float)paused.clip.frequency;
                    if(drift<-.05f||drift>1.5f)throw new InvalidDataException("Posição de pausa "+drift);
                    Debug.Log($"RC152 pausa após rampa {drift:F2} s");
                    menu.SendMessage("Resume");
                }
                if(phase==5){
                    if(test.timeSamples<=positionBeforePause)throw new InvalidDataException("Posição de retomada");
                    var mixer=Resources.Load<UnityEngine.Audio.AudioMixer>("Colares151");
                    foreach(string bus in Enum.GetNames(typeof(AmbientSound130.Bus))){
                        if(!mixer.GetFloat(bus,out float db)||!mixer.SetFloat(bus,-17)||
                          !mixer.GetFloat(bus,out float result)||Math.Abs(result+17)>.01f||!mixer.SetFloat(bus,db))
                            throw new InvalidDataException("Controle do mixer "+bus);
                    }
                    Debug.Log("RC151 sete grupos do mixer verificados");
                    mixer.SetFloat("Master",-80);
                }
                if(phase==6){
                    AmbientSound130.SetMix();
                    Appliances();
                    // Force one short encounter without completing it or writing to the campaign.
                    var mode=typeof(Menu16).GetProperty("FreeExploration");
                    mode.SetValue(null,true);
                    cine.ResetStory();
                    var lights=Object.FindAnyObjectByType<Phenomena12>();
                    const System.Reflection.BindingFlags hidden=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
                    typeof(Phenomena12).GetField("stage",hidden).SetValue(lights,0);
                    typeof(Phenomena12).GetMethod("BeginSignal",hidden).Invoke(lights,new object[]{cine.gameplay});
                }
                if(phase==7){
                    var lights=Object.FindAnyObjectByType<Phenomena12>();
                    if(!lights.SignalActive||!lights.apparition.gameObject.activeSelf||lights.SignalStrength<.05f||
                        !lights.tone||!lights.tone.isPlaying||cine.Playing||!Menu16.FreeExploration)
                        throw new InvalidDataException("Fenômeno na exploração");
                    CheckInterference(lights);
                    lights.enabled=false;
                    if(lights.apparition.gameObject.activeSelf||lights.SignalStrength>0||lights.tone.isPlaying)
                        throw new InvalidDataException("Fim da luz");
                    Debug.Log("RC151 exploração livre, aparição, interferência, som e restauração aprovados");
                    CheckWindow();
                    StartMusicChecks(director);return;
                }
                phase++;
            }
            catch(Exception e){Debug.LogException(e);End(1);}
        }
        static void End(int code)
        {
            Debug.Log($"RC151 saída {code}, medições fora da faixa {errors}");
            EditorApplication.update-=Tick;
            SessionState.EraseBool(Key);
            EditorApplication.Exit(code);
        }
    }
}
