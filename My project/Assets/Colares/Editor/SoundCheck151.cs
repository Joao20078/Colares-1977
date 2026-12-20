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
        const string Key="Colares.AudioQA";
        public static void Run()
        {
            Reconstruction150.Audit();
            var residents=Object.FindObjectsByType<VillageResident10>();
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
        [InitializeOnLoadMethod]
        static void Boot()
        {
            if(!Application.isBatchMode||!SessionState.GetBool(Key,false))return;
            start=EditorApplication.timeSinceStartup;
            EditorApplication.update+=Tick;
        }

        static void Views()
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
                photo.Apply();File.WriteAllBytes("QA/RC151-"+file+".png",photo.EncodeToPNG());
            }
            try
            {
                view.targetTexture=target;
                foreach(int count in new[]{0,2,4})
                {
                    sky.ApplyPeriod(AtmosphericWeather26.Period(count));
                    Shot(count==0?"dia":count==2?"tarde":"noite",new Vector3(0,1.75f,-68),new Vector3(-3,2,-48));
                }
                sky.ApplyPeriod(1);
                foreach(var actor in Object.FindObjectsByType<VillageResident10>())
                {
                    var p=actor.transform.position;
                    int id=Objectives1201.ResidentIndex(actor.residentName);
                    Debug.Log($"RC151 rotina {actor.name} {actor.RoutineState} {p}");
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
            Track.Silence, Track.Day, Track.Night, Track.Day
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
                Pick(16)!=Track.Ending || Pick(5,quiet:true)!=Track.Silence)
                throw new InvalidDataException("Seleção de música");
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
            Debug.Log($"RC152 teste {step} {cue} pico={strongest:F5} volume={source.volume:F3}");
            ticks=0;settle=0;strongest=0;
            if(++step==sequence.Length){
                Debug.Log("RC152 seleção, 10 faixas, fades, reversão, atenuação e silêncio aprovados");
                End(errors>0?1:0);
            }
        }

        static void Tick()
        {
            try
            {
                double now=EditorApplication.timeSinceStartup;
                if(now-start>210)throw new TimeoutException();
                if(!EditorApplication.isPlaying||Time.frameCount<1)return;
                if(phase==8){MusicChecks(now);return;}
                var menu=Object.FindAnyObjectByType<Menu16>();
                var cine=Object.FindAnyObjectByType<Cinematic15>();
                if(phase==0)
                {

                    Debug.Log($"RC151 áudio volume={AudioListener.volume}, pause={AudioListener.pause}, taxa={AudioSettings.outputSampleRate}");
                    phase=1;next=now+5;
                    return;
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
                    if(Array.IndexOf(Environment.GetCommandLineArgs(),"-colaresViews")>=0)Views();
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
                    lights.enabled=false;
                    if(lights.apparition.gameObject.activeSelf||lights.SignalStrength>0||lights.tone.isPlaying)
                        throw new InvalidDataException("Fim da luz");
                    Debug.Log("RC151 exploração livre, aparição, interferência, som e restauração aprovados");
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
