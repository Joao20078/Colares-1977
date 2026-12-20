using UnityEngine;
using UnityEngine.InputSystem;

namespace Colares
{
    public sealed class Investigation11 : MonoBehaviour
    {
        // IDs persist across scene revisions. The two serialized lists retain their original order.
        public Transform[] evidence;
        public string[] titles, descriptions, locations;
        public int collected;
        public Texture2D horizonPrint;
        public StoryExpansion19 expansion;
        const string SaveKey = "Documents150";
        int found, focus = -1;
        Cinematic15 cinema;
        FoundationPlayer player;
        public bool JournalOpen => Notebook107.IsOpen;
        public static int LastCollectionFrame { get; private set; } = -1;
        public int Total => collected + (expansion ? expansion.progress : 0);
        public int Length => (evidence?.Length ?? 0) + (expansion ? expansion.clues.Length : 0);
        public bool Has(int id) => id >= 0 && id < Length && (found & (1 << id)) != 0;
        public Transform Item(int id) => id < evidence.Length ? evidence[id] : expansion.clues[id-evidence.Length];
        public string Title(int id) => id < evidence.Length ? titles[id] : expansion.titles[id-evidence.Length];
        public string Text(int id) => id < evidence.Length ? descriptions[id] : expansion.notes[id-evidence.Length];
        public string Place(int id) => locations != null && id < locations.Length ? locations[id] : Title(id);
        public int DocumentAt(int row)
        {
            for (int id = 0; id < Length; id++)
                if (Has(id) && row-- == 0) return id;
            return -1;
        }

        void Start()
        {
            if (!expansion) expansion = FindFirstObjectByType<StoryExpansion19>();
            cinema = FindFirstObjectByType<Cinematic15>();
            player = FindFirstObjectByType<FoundationPlayer>();
            RestoreMask(0);
        }

        public void Restore(int count) => RestoreMask((1 << Mathf.Clamp(count, 0, evidence.Length)) - 1);

        public void LoadDocuments(string prefix = "Colares.")
        {
            int village = Mathf.Clamp(PlayerPrefs.GetInt(prefix+"Progress"), 0, evidence.Length);
            int district = Mathf.Clamp(PlayerPrefs.GetInt(prefix+"Expansion19"), 0, Length-evidence.Length);
            int legacy = ((1 << village)-1) | (((1 << district)-1) << evidence.Length);
            RestoreMask(PlayerPrefs.GetInt(prefix+SaveKey, legacy));
        }

        public void RestoreMask(int bits)
        {
            found = bits & ((1 << Length)-1);
            collected = 0;
            if (expansion) expansion.progress = 0;
            for (int i = 0; i < Length; i++)
            {
                bool taken = Has(i);
                if (Item(i)) Item(i).gameObject.SetActive(!taken);
                if (!taken) continue;
                if (i < evidence.Length) collected++;
                else expansion.progress++;
            }
            focus = -1;
        }

        public void SaveDocuments(string prefix = "Colares.")
        {
            PlayerPrefs.SetInt(prefix+SaveKey, found);
            PlayerPrefs.SetInt(prefix+"Progress", collected);
            PlayerPrefs.SetInt(prefix+"Expansion19", expansion ? expansion.progress : 0);
        }

        public bool Register(int id)
        {
            if (id < 0 || id >= Length || Has(id) || !Item(id)) return false;
            found |= 1 << id;
            if (id < evidence.Length) collected++;
            else expansion.progress++;
            Item(id).gameObject.SetActive(false);
            focus = -1;
            return true;
        }

        public int Aim(Camera camera)
        {
            focus = -1;
            if (!camera || JournalOpen || (cinema && cinema.Playing)) return -1;
            var eye = camera.transform.position;
            float best = .965f;
            for (int i = 0; i < Length; i++)
            {
                if (Has(i)) continue;
                var paper = Item(i);
                if (!paper || !paper.gameObject.activeInHierarchy) continue;
                var delta = paper.position - eye;
                if (delta.sqrMagnitude > 7.84f) continue;
                float score = Vector3.Dot(camera.transform.forward, delta.normalized);
                if (score <= best) continue;
                if (Physics.Raycast(eye, delta.normalized, delta.magnitude-.025f, ~0, QueryTriggerInteraction.Ignore)) continue;
                best = score;
                focus = i;
            }
            return focus;
        }

        void Update()
        {
            var keys = Keyboard.current;
            if (keys == null || !(keys.eKey.wasPressedThisFrame || keys.gKey.wasPressedThisFrame)) return;
            if (VillageDialogue10.ClosedFrame == Time.frameCount || InteractionFocus120.Target() != this || focus < 0) return;
            Vector3 position = Item(focus).position;
            if (!Register(focus)) return;
            LastCollectionFrame = Time.frameCount;
            SaveDocuments();
            if (player) player.SaveCheckpoint();
            PlayerPrefs.Save();
            InteractionFeedback1203.Evidence(position);
        }

        void OnGUI()
        {
            if (InteractionFocus120.Target() == this && focus >= 0)
                RetroPrompt143.Draw("E", "Guardar " + Title(focus).ToLowerInvariant());
        }
    }
}
