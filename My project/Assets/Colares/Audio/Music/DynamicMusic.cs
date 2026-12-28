using UnityEngine;

namespace Colares
{
    [DisallowMultipleComponent]
    public sealed class DynamicMusic : MonoBehaviour
    {
        public enum Track
        {
            Silence, Menu, Arrival, Day, Suspense, Incident, Lights,
            Investigation, Night, Climax, Ending, Wharf, Room, Canopy, Crossing, Credits
        }

        public static readonly string[] Titles = {
            "Silêncio", "Colares, 1977", "Às Margens do Rio", "A Vila",
            "Além das Árvores", "Frequência Desconhecida", "Luzes no Horizonte",
            "A Ilha em Silêncio", "O Rio à Noite", "O Mistério de Colares", "O Que Vimos Naquela Noite",
            "Linha de maré", "Retrato na cristaleira", "Sob a copa fechada", "Dois remos no escuro", "Depois da última página"
        };

        const float Level = .28f;
        readonly AudioClip[] clips = new AudioClip[Titles.Length];
        readonly AudioSource[] decks = new AudioSource[2];
        readonly Track[] assigned = new Track[2];
        readonly float[] weights = new float[2];
        Menu16 menu;
        int lastCue=-1;
        Cinematic15 film;
        Investigation11 journal;
        AtmosphericWeather26 weather;
        Phenomena12 signal;
        readonly int[] resumes = new int[Titles.Length];
        float returnToLandscape;
        float shelter, duck = 1, rest, reading, exploreTime;
        bool wasEvent, ended, suspended, inForest, dusk, pier, room;
        Transform player;
        public Track Current { get; private set; }
        public float Duck => duck;

        void Start()
        {
            menu = FindAnyObjectByType<Menu16>();
            film = FindAnyObjectByType<Cinematic15>();
            journal = FindAnyObjectByType<Investigation11>();
            weather = FindAnyObjectByType<AtmosphericWeather26>();
            signal = FindAnyObjectByType<Phenomena12>();
            var reporter = FindAnyObjectByType<FoundationPlayer>();
            if (reporter) player = reporter.transform;
            for (int i = 1; i < clips.Length; i++)
            {
                string id = i.ToString("00");
                clips[i] = Resources.Load<AudioClip>("ColaresOST/Finais/" + id);
                if (!clips[i] || clips[i].samples == 0 || clips[i].loadState == AudioDataLoadState.Failed)
                    clips[i] = Resources.Load<AudioClip>("ColaresOST/Ilha/" + id);
                if (!clips[i] || clips[i].samples == 0 || clips[i].loadState == AudioDataLoadState.Failed)
                    clips[i] = Resources.Load<AudioClip>("ColaresOST/Provisorias/" + id);
                if (!clips[i]){
                    if(i<(int)Track.Wharf)Debug.LogError("Faixa ausente " + id + " " + Titles[i]);
                    else Debug.LogWarning("Arranjo ausente, usando tema regional " + Titles[i]);
                }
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
            if (scene == 2) return Track.Incident;
            if (scene == 4) return Track.Investigation;
            if (scene == 3 || scene == 5 || scene == 6) return Track.Suspense;
            if (study) return Track.Investigation;
            if (total >= 16) return Track.Ending;
            if (quiet && scene < 0) return Track.Silence;
            if (total >= 14) return Track.Climax;
            if (uneasy) return Track.Suspense;
            return daylight > .35f ? Track.Day : Track.Night;
        }

        // Keep the forest motif across small steps back and forth along the path.
        // At the creek the close water and wood take over from the drone.
        Track Landscape(Vector3 p, float daylight, Track fallback)
        {
            inForest = p.x > (inForest ? 24 : 31);
            dusk = daylight < (dusk ? .42f : .32f);
            if (inForest)
            {
                bool bridge = Mathf.Abs(p.x - 194.5f) < 8 && Mathf.Abs(p.z - 8) < 4;
                bool darkroom = Mathf.Abs(p.x - 238) < 3 && Mathf.Abs(p.z - 35) < 3;
                if (bridge) return Track.Silence;
                return darkroom ? Track.Investigation : dusk ? Track.Canopy : Track.Day;
            }
            // The mouth of the trail and the jetty have different enter/leave thresholds.
            pier = p.x < (pier ? -38 : -44) && Mathf.Abs(p.z+32)<(pier ? 24 : 18);
            if (fallback == Track.Suspense) return fallback;
            if (pier && !dusk) return Track.Wharf;
            if (room && Mathf.Abs(p.x)<22 && p.z<58) return Track.Room;
            return dusk ? Track.Night : Track.Day;
        }

        void LateUpdate()
        {
            if (menu && menu.ShowingCredits && clips[(int)Track.Credits])
            {
                if (menu.EndingRoll) ended = true;
                Mix(Track.Credits, false, menu.ReadingNotices, false, Mathf.Min(.1f, Time.unscaledDeltaTime));
                if (!menu.ReadingNotices && lastCue != menu.MusicCue)
                {
                    for (int i=0; i<decks.Length; i++)
                    {
                        var source = decks[i];
                        if (assigned[i]!=Track.Credits || source.clip.loadState!=AudioDataLoadState.Loaded) continue;
                        if (!source.isPlaying) source.Play();
                        source.time = Mathf.Min(menu.CreditPosition, source.clip.length-.05f);
                        lastCue=menu.MusicCue;
                    }
                }
                return;
            }
            bool main = menu && menu.InTitle;
            bool paused = !main && Time.timeScale <= 0;
            bool speaking = VillageDialogue10.Speaking;
            bool light = signal && signal.SignalActive || CinematicAtmosphere133.Visible;
            bool incident = StoryEvents1211.Active || AnomalyDirector.Noise>.08f;
            int scene = film ? film.ActiveSequence : -1;
            int total = journal ? journal.Pace : 0;
            if (main || total < 16) ended = false;
            // Ordinary interviews leave both decks and the environmental bed in place.
            if (main || scene >= 0) returnToLandscape = 0;
            else if (speaking) returnToLandscape = 2.5f;
            else if (!paused) returnToLandscape = Mathf.Max(0,returnToLandscape-Time.deltaTime);
            if (main)
            {
                rest = reading = exploreTime = shelter = 0;
                pier = room = inForest = false;
                wasEvent = false;
            }
            else if (!paused)
            {
                if (Investigation11.LastCollectionFrame == Time.frameCount && total is 5 or 9 or 13) reading = 8;
                shelter = Mathf.MoveTowards(shelter, weather && weather.indoors ? 1 : 0, Time.deltaTime*.65f);
                room = shelter > (room ? .25f : .8f);
                if (wasEvent && !light && !incident) {
                    // Let the real room return before the next phrase.
                    rest = Mathf.Max(rest, room ? 13 : 10);
                    exploreTime = 0;
                }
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
                            rest = Menu16.FreeExploration ? 23 + total % 3 * 6 : CampaignDirector174.RestInScore(total);
                        }
                    }
                }
            }
            bool study = Notebook107.IsOpen || OptionalArchive68.IsOpen || FieldArchive134.IsOpen || reading > 0;
            bool uneasy = !Menu16.FreeExploration && total>=10 && AnomalyDirector.Witness;
            float daylight = weather ? weather.Daylight : 0;
            var target = paused ? Current : Choose(main, scene, total, daylight,
                light, incident, study, uneasy, rest > 0);
            if (!main && !paused && scene < 0 && !study && !light && !incident && total < 16)
            {
                if (AnomalyDirector.Hush > .56f || rest>0) target = Track.Silence;
                else if(total>=14 && !uneasy) target = daylight>.35f?Track.Day:Track.Night;
                else if (rest <= 0 && total < 14 && player)
                    target = Landscape(player.position, daylight, target);
            }
            if (!main && !paused && scene == 9 && target == Track.Suspense) target = Track.Crossing;
            if (!main && !paused && scene < 0 && StoryEvents1211.Passage >= 0)
                target = StoryEvents1211.Passage switch {
                    1 => Track.Wharf, 2 => Track.Incident, 3 => Track.Lights,
                    4 => Track.Investigation, 7 => Track.Climax, _ => Track.Silence
                };
            // Leave a hole in the score when the natural chorus drops out.
            if (!main && !paused && scene < 0 && !light && !study && AnomalyDirector.Hush > .85f)
                target = Track.Silence;
            if (scene < 0 && !paused && !main && StoryEvents1211.InField)
            {
                target = StoryEvents1211.FieldQuiet > .68f ? Track.Silence :
                    StoryEvents1211.FieldNoise > .12f ? Track.Incident :
                    light ? Track.Lights : Track.Investigation;
            }
            if (!main && scene < 0 && !paused && total<16) {
                if (speaking || returnToLandscape>0 && !light && !incident && !study)
                    target = Current;
                else if (StoryEvents1211.InField && !light && !incident && StoryEvents1211.FieldNoise<.12f)
                    target = StoryEvents1211.FieldQuiet>.55f ? Track.Silence : Current;
            }
            // Let the sound in the scene tell the player which way to turn.
            // A passing glint must not select a new track every time it flickers.
            if (!paused && !main && scene < 0 && AnomalyDirector.Mystery && !speaking && !study)
                target = AnomalyDirector.MysteryScore ? Track.Suspense : Track.Silence;
            // A bell in an empty chapel and an answering footstep need room.
            if (!paused && !main && scene < 0 && !speaking && StoryEvents1211.Stillness > .66f)
                target = Track.Silence;
            // Between scenes the river carries the scene. Reading, walking
            // and leaving an interview must not start a fresh music cue.
            if (!main && !paused && scene < 0 && !Menu16.FreeExploration && total < 16)
            {
                bool reveal = light || StoryEvents1211.Passage is 1 or 3 or 7 ||
                              AnomalyDirector.MysteryScore;
                if (speaking || returnToLandscape > 0 || !reveal || AnomalyDirector.Hush > .54f)
                    target = Track.Silence;
            }
            if (target == Track.Ending && ended) target = Track.Silence;
            if (target != Track.Silence && clips[(int)target] && clips[(int)target].loadState == AudioDataLoadState.Failed)
            {
                int slot = (int)target;
                var score = Resources.Load<AudioClip>("ColaresOST/Ilha/" + slot.ToString("00"));
                clips[slot] = score && score.loadState != AudioDataLoadState.Failed && score.samples > 0 ?
                    score : Resources.Load<AudioClip>("ColaresOST/Provisorias/" + slot.ToString("00"));
                for (int i=0;i<2;i++) if(assigned[i]==target) assigned[i]=Track.Silence;
                if (!clips[slot] || clips[slot].loadState==AudioDataLoadState.Failed){
                    Debug.LogError("Falha ao carregar música "+Titles[slot]);clips[slot]=null;
                }
            }
            if ((int)target >= (int)Track.Wharf && !clips[(int)target])
                target = target == Track.Crossing || target == Track.Canopy ? Track.Suspense : dusk ? Track.Night : Track.Day;
            Mix(target, speaking, paused, light || incident || (scene > 0 && scene < 7), Mathf.Min(.1f, Time.unscaledDeltaTime));
        }

        // Two independent envelopes allow a reversal without restarting the audible clip.
        void Mix(Track target, bool talking, bool paused, bool important, float dt)
        {
            // Leave a bed under written testimony. Ease back out of a quiet beat
            // without competing with rain or the short positional cues.
            float attenuation = paused ? 0 : talking ? .65f : important ? .39f : 1;
            if (!Menu16.FreeExploration && film && film.Playing && film.ActiveSequence!=8)
                attenuation *= .78f;
            if (!paused && (AnomalyDirector.Active || StoryEvents1211.InField))
                attenuation *= Mathf.Lerp(1, .36f, Mathf.Max(AnomalyDirector.Noise, AnomalyDirector.Hush));
            if (!paused && !talking && !important && film && film.WaitingForCut) attenuation *= .27f;
            if (!paused && film && film.Playing) attenuation *= film.ScoreRoom;
            duck = Mathf.MoveTowards(duck, attenuation, dt * (attenuation < duck ? 2.5f : .47f));
            if (paused && duck <= 0)
            {
                if (!suspended)
                {
                    ApplyLevels();
                    foreach (var source in decks) if (source.isPlaying) source.Pause();
                }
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
                    weights[slot] = Mathf.MoveTowards(weights[slot], 0, dt * 3.7f);
                    ApplyLevels();
                    return;
                }
                var source = decks[slot];
                source.Stop();
                source.clip = clips[(int)target];
                source.loop = target != Track.Arrival && target != Track.Ending && target != Track.Credits;
                source.volume = 0;
                int pos=resumes[(int)target];
                if(source.loop && pos>0 && source.clip.loadState==AudioDataLoadState.Loaded && pos<source.clip.samples)
                    source.timeSamples=pos;
                source.Play();
                assigned[slot] = target;
                desired = slot;
            }
            for (int i = 0; i < 2; i++)
            {
                var source = decks[i];
                bool roaming = target is Track.Day or Track.Night or Track.Room or Track.Canopy or Track.Wharf;
                float seconds = roaming ? 3.42f : target == Track.Credits ? .92f : target == Track.Lights || target == Track.Incident ? 1.1f :
                    target == Track.Silence ? 1.85f : target == Track.Investigation ? 2.15f : 2.6f;
                weights[i] = Mathf.MoveTowards(weights[i], i == desired ? 1 : 0, dt / seconds);
                if (i != desired && weights[i] == 0 && assigned[i] != Track.Silence)
                {
                    if(source.loop && source.clip && source.isPlaying) resumes[(int)assigned[i]]=source.timeSamples;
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
            // Normalise power during interrupted fades. Preserve the fade to silence.
            float Envelope(int i) => Mathf.Sin(Mathf.SmoothStep(0, 1, weights[i]) * Mathf.PI * .5f);
            float a = Envelope(0), b = Envelope(1);
            float space = film && film.Playing ? 1 : Mathf.Lerp(1,.76f,shelter);
            float gain = Level * duck * space / Mathf.Max(1, Mathf.Sqrt(a * a + b * b));
            decks[0].volume = a * gain;
            decks[1].volume = b * gain;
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
