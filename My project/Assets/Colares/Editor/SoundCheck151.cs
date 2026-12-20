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
            var residents=Object.FindObjectsByType<VillageResident10>(FindObjectsSortMode.None);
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

        static void Tick()
        {
            try
            {
                double now=EditorApplication.timeSinceStartup;
                if(now-start>140)throw new TimeoutException();
                if(!EditorApplication.isPlaying||Time.frameCount<1)return;
                var menu=Object.FindFirstObjectByType<Menu16>();
                var cine=Object.FindFirstObjectByType<Cinematic15>();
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
                int ears=Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Count(l=>l.isActiveAndEnabled);
                var sources=Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Where(a=>a.isPlaying).ToArray();
                Debug.Log($"RC151 fase {phase} ouvintes={ears} cine={cine.Playing} amostras={frames} RMS={Math.Sqrt(sum/Math.Max(1,frames)):F6} pico={peak:F5} fontes={sources.Length} "+string.Join(" ",sources.Select(a=>a.name+"="+a.volume.ToString("F2"))));
                if(phase==2&&!cine.Playing)throw new InvalidDataException("Introdução interrompida");
                if(!AmbientSound130.SetMix())throw new InvalidDataException("Mixer");
                var test=sources.FirstOrDefault(a=>a.name=="Travessia");
                if(test){
                    var block=new float[2048];
                    test.GetOutputData(block,0);
                    Debug.Log($"RC151 DSP={AudioSettings.dspTime:F2} escala={Time.timeScale} amostra={test.timeSamples} saída da trilha={block.Max():F6} virtual={test.isVirtual} mix={test.outputAudioMixerGroup.name}");
                }
                if(frames==0||peak<.0005||peak>=1)errors++;
                if(ears!=1)throw new InvalidDataException("Listener");
                sum=peak=frames=0;next=now+5;
                if(phase==1){menu.SendMessage("Resume");if(!cine.Playing)typeof(Cinematic15).GetMethod("Begin",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(cine,new object[]{0});}
                if(phase==2){cine.SendMessage("Finish");typeof(Cinematic15).GetField("next",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).SetValue(cine,9);}
                if(phase==3)menu.SendMessage("Pause");
                if(phase==4){menu.SendMessage("Resume");}
                if(phase==5){End(errors>0?1:0);return;}
                phase++;
            }
            catch(Exception e){Debug.LogException(e);End(1);}
        }
        static void End(int code)
        {
            EditorApplication.update-=Tick;
            SessionState.EraseBool(Key);
            EditorApplication.Exit(code);
        }
    }
}
