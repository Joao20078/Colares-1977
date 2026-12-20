using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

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
        static void Tick()
        {
            try
            {
                double now=EditorApplication.timeSinceStartup;
                if(now-start>140)throw new TimeoutException();
                if(!EditorApplication.isPlaying||Time.frameCount<1)return;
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
                var test=sources.FirstOrDefault(a=>a.name=="Travessia");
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
                if(phase==3){Views();menu.SendMessage("Pause");next=EditorApplication.timeSinceStartup+5;}
                if(phase==4){menu.SendMessage("Resume");}
                if(phase==5){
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
                    End(errors>0?1:0);return;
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
