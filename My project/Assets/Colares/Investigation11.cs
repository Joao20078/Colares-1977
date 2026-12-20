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
        // Pairs follow Miguel's questions. Neither interviews nor the river excursion gate collection.
        static readonly int[] itinerary = { 0,7, 1,6, 2,9, 5,4, 8,15, 3,10, 11,12, 13,14 };
        public static readonly string[] CrossChecks = {
            "A chave do quarto veio com dois endereços. Bento está no rio e as famílias do norte procuraram o posto.",
            "Na bancada, o pescador escreveu que o motor parou. Na caixa do trapiche, duas pessoas apontam direções opostas.",
            "O rádio falhou numa casa, mas tocava perto da venda. Falta saber se os relógios batiam juntos.",
            "O verso da foto diz ‘poente’. A curva no mapa permite olhar de volta para o rio. Uma mancha não dá a distância.",
            "Separei a data da consulta da noite descrita pela família. Confundir as duas mudaria a ordem dos relatos.",
            "O desenho do zelador mostra um intervalo entre árvores. Da porta da capela, a venda esconde a água.",
            "Uma família ouviu uma canoa. A outra anotação indica o caminho do igarapé. Preciso ouvir o que chega até a cabana.",
            "A folha da cabana não tem hora. No texto para Belém vou omitir o nome pedido e deixar a origem da luz em aberto."
        };
        public int Latest { get; private set; } = -1;
        public int PairMember(int pair, int side) => itinerary[pair*2+side];
        public int Suggestion()
        {
            // Follow a lead already opened, even if the first find was in the last district.
            for(int i=0;i<itinerary.Length;i+=2){
                int a=itinerary[i], b=itinerary[i+1];
                if(Has(a)!=Has(b))return Has(a)?b:a;
            }
            foreach(int id in itinerary)if(id<Length&&!Has(id))return id;
            for(int id=0;id<Length;id++)if(!Has(id))return id;
            return -1;
        }
        public string Lead()
        {
            int id=Suggestion();
            return id<0?"Relato entregue. Releia as conclusões no caderno.":Place(id);
        }
        public string Reflection()
        {
            for(int i=0;i<itinerary.Length;i++)
                if(itinerary[i]==Latest&&Has(itinerary[i^1]))return CrossChecks[i/2];
            return "Próxima visita sugerida • "+Lead();
        }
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
            Latest = -1;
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
            Latest = id;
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
