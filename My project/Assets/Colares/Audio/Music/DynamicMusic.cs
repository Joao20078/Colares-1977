using UnityEngine;

namespace Colares
{
    [DisallowMultipleComponent]
    public sealed class DynamicMusic : MonoBehaviour
    {
        public enum Track
        {
            Silence, Menu, Arrival, Day, Suspense, Incident, Lights,
            Investigation, Night, Climax, Ending
        }

        public static readonly string[] Titles = {
            "Silêncio", "Colares, 1977", "Às Margens do Rio", "A Vila",
            "Além das Árvores", "Frequência Desconhecida", "Luzes no Horizonte",
            "A Ilha em Silêncio", "O Rio à Noite", "O Mistério de Colares", "O Que Vimos Naquela Noite"
        };

        const float Level = .28f;
        readonly AudioClip[] clips = new AudioClip[11];
        readonly AudioSource[] decks = new AudioSource[2];
        readonly Track[] assigned = new Track[2];
        readonly float[] weights = new float[2];
        Menu16 menu;
        Cinematic15 film;
        Investigation11 journal;
        AtmosphericWeather26 weather;
        Phenomena12 signal;
        float duck = 1, rest, reading, exploreTime;
        bool wasEvent, ended, suspended;
        public Track Current { get; private set; }
        public float Duck => duck;

        void Start()
        {
            menu = FindAnyObjectByType<Menu16>();
            film = FindAnyObjectByType<Cinematic15>();
            journal = FindAnyObjectByType<Investigation11>();
            weather = FindAnyObjectByType<AtmosphericWeather26>();
            signal = FindAnyObjectByType<Phenomena12>();
            for (int i = 1; i < clips.Length; i++)
            {
                string id = i.ToString("00");
                clips[i] = Resources.Load<AudioClip>("ColaresOST/Finais/" + id);
                if(!clips[i]&&i!=2&&i!=10)clips[i]=Resources.Load<AudioClip>("ColaresOST/Ilha/"+id);
                if (!clips[i] || clips[i].samples == 0 || clips[i].loadState == AudioDataLoadState.Failed)
                    clips[i] = Resources.Load<AudioClip>("ColaresOST/Provisorias/" + id);
                if (!clips[i]) Debug.LogError("Faixa ausente " + id + " " + Titles[i]);
            }
            for (int i = 0; i < decks.Length; i++)
            {
                var go = new GameObject("Música " + (i + 1));
                go.transform.SetParent(transform, false);
                var speaker = decks[i] = go.AddComponent<AudioSource>();
                speaker.playOnAwake = false;
                speaker.ignoreListenerPause = true;
                speaker.spatialBlend = 0;
                speaker.dopplerLevel = 0;
                speaker.reverbZoneMix = 0;
                speaker.priority = 24;
                speaker.volume = 0;
                AmbientSound130.Route(speaker, AmbientSound130.Bus.Musica);
            }
        }

        public static Track Choose(bool main, int scene, int total, float daylight,
            bool light, bool incident, bool study, bool uneasy, bool quiet)
        {
            if (main) return Track.Menu;
            if (scene == 0) return Track.Arrival;
            if (scene == 8) return Track.Ending;
            if (light) return Track.Lights;
            if (scene == 9) return quiet ? Track.Silence : Track.Suspense;
            if (incident) return Track.Incident;
            if (scene == 7) return Track.Climax;
            if (study) return Track.Investigation;
            if (total >= 16) return Track.Ending;
            if (total >= 14) return Track.Climax;
            if (quiet && scene < 0) return Track.Silence;
            if (uneasy || scene == 2 || scene == 3 || scene == 5 || scene == 6)
                return Track.Suspense;
            if (scene == 4) return Track.Investigation;
            return daylight > .35f ? Track.Day : Track.Night;
        }

        void LateUpdate()
        {
            bool main = menu && menu.InTitle;
            bool paused = !main && Time.timeScale <= 0;
            bool speaking = VillageDialogue10.Speaking;
            bool light = signal && signal.SignalActive || CinematicAtmosphere133.Visible;
            bool incident = StoryEvents1211.Active || AnomalyDirector.Noise>.08f;
            int scene = film ? film.ActiveSequence : -1;
            int total = journal ? journal.Total : 0;
            if (main || total < 16) ended = false;
            if (main)
            {
                rest = reading = exploreTime = 0;
                wasEvent = false;
            }
            else if (!paused)
            {
                if (Investigation11.LastCollectionFrame == Time.frameCount) reading = 9;
                if (wasEvent && !light && !incident) rest = 7;
                wasEvent = light || incident;
                if (scene < 0 && !speaking && !wasEvent && !Notebook107.IsOpen)
                {
                    reading = Mathf.Max(0, reading - Time.deltaTime);
                    rest = Mathf.Max(0, rest - Time.deltaTime);
                    if (reading == 0 && rest == 0)
                    {
                        exploreTime += Time.deltaTime;
                        if (exploreTime > 45 + total % 4 * 5)
                        {
                            exploreTime = 0;
                            rest = 23 + total % 3 * 6;
                        }
                    }
                }
            }
            bool study = Notebook107.IsOpen || OptionalArchive68.IsOpen || FieldArchive134.IsOpen || reading > 0;
            bool uneasy = total >= 9 && exploreTime % 43 > 31;
            var target = paused ? Current : Choose(main, scene, total, weather ? weather.Daylight : 0,
                light, incident, study, uneasy, rest > 0);
            if(!main&&!paused&&scene<0&&!study&&!light&&!incident&&total<14){
                if(AnomalyDirector.Hush>.56f)target=Track.Silence;
                else if(rest<=0&&Camera.main&&Camera.main.transform.position.x>27)
                    target=Track.Suspense;
            }
            if (target == Track.Ending && ended) target = Track.Silence;
            if (target != Track.Silence && clips[(int)target] && clips[(int)target].loadState == AudioDataLoadState.Failed)
            {
                int slot = (int)target;
                clips[slot] = Resources.Load<AudioClip>("ColaresOST/Provisorias/" + slot.ToString("00"));
                for (int i=0;i<2;i++) if(assigned[i]==target) assigned[i]=Track.Silence;
                if (!clips[slot] || clips[slot].loadState==AudioDataLoadState.Failed){
                    Debug.LogError("Falha ao carregar música "+Titles[slot]);clips[slot]=null;
                }
            }
            Mix(target, speaking, paused, light || incident || (scene > 0 && scene < 7), Mathf.Min(.1f, Time.unscaledDeltaTime));
        }

        // Two independent envelopes allow a reversal without restarting the audible clip.
        void Mix(Track target, bool talking, bool paused, bool important, float dt)
        {
            float attenuation = paused ? 0 : talking ? .19f : important ? .45f : 1;
            duck = Mathf.MoveTowards(duck, attenuation, dt * (attenuation < duck ? 3.2f : .65f));
            if (paused && duck <= 0)
            {
                if (!suspended)
                    foreach (var source in decks) if (source.isPlaying) source.Pause();
                suspended = true;
                return;
            }
            if (!paused && suspended)
            {
                foreach (var source in decks) source.UnPause();
                suspended = false;
            }
            Current = target;
            int desired = target == Track.Silence ? -1 :
                assigned[0] == target ? 0 : assigned[1] == target ? 1 : -1;
            if (desired < 0 && target != Track.Silence && clips[(int)target])
            {
                int slot = weights[0] <= weights[1] ? 0 : 1;
                // A third cue interrupted a crossfade. Free the quieter deck first.
                if (weights[slot] > 0)
                {
                    weights[slot] = Mathf.MoveTowards(weights[slot], 0, dt * 5);
                    ApplyLevels();
                    return;
                }
                var source = decks[slot];
                source.Stop();
                source.clip = clips[(int)target];
                source.loop = target != Track.Arrival && target != Track.Ending;
                source.volume = 0;
                source.Play();
                assigned[slot] = target;
                desired = slot;
            }
            for (int i = 0; i < 2; i++)
            {
                var source = decks[i];
                float seconds = target == Track.Lights || target == Track.Incident ? 1.1f :
                    target == Track.Silence ? 1.85f : target == Track.Investigation ? 2.15f : 2.6f;
                weights[i] = Mathf.MoveTowards(weights[i], i == desired ? 1 : 0, dt / seconds);
                if (i != desired && weights[i] == 0 && assigned[i] != Track.Silence)
                {
                    source.Stop();
                    source.clip = null;
                    assigned[i] = Track.Silence;
                }
                if(i==desired && source.loop && !source.isPlaying && source.clip &&
                   source.clip.loadState==AudioDataLoadState.Loaded && !AudioListener.pause)
                    source.Play();
                if (i == desired && target == Track.Ending && weights[i] == 1 &&
                    !source.isPlaying && !paused && source.clip.loadState == AudioDataLoadState.Loaded)
                    ended = true;
            }
            ApplyLevels();
        }

        void ApplyLevels()
        {
            for (int i = 0; i < 2; i++)
                decks[i].volume = Level * duck * Mathf.Sin(Mathf.SmoothStep(0, 1, weights[i]) * Mathf.PI * .5f);
        }

        void OnDisable()
        {
            for (int i = 0; i < 2; i++)
            {
                if (decks[i]) { decks[i].Stop(); decks[i].volume = 0; }
                weights[i] = 0;
                assigned[i] = Track.Silence;
            }
            suspended = false;
            duck = 1;
        }
    }
}
