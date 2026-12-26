using UnityEngine;
using static Colares.Controls159;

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
        public string Title(int id) => Lex.Scene(id < evidence.Length ? titles[id] : expansion.titles[id-evidence.Length]);
        public string Text(int id) => id < evidence.Length ? descriptions[id] : expansion.notes[id-evidence.Length];
        public string Place(int id)
        {
            if(id==6)return Lex.T("Route.bento");
            return locations!=null && id<locations.Length ? Lex.Scene(locations[id]) : Title(id);
        }
        // Pairs follow Miguel's questions. Neither interviews nor the river excursion gate collection.
        static readonly int[] itinerary = { 0,7, 1,6, 2,9, 5,4, 8,15, 3,10, 11,12, 13,14 };
        public static readonly string[] CrossChecks = {
            Lex.Key("Investigation.1"),
            Lex.Key("Investigation.2"),
            Lex.Key("Investigation.3"),
            Lex.Key("Investigation.4"),
            Lex.Key("Investigation.5"),
            Lex.Key("Investigation.6"),
            Lex.Key("Investigation.7"),
            Lex.Key("Investigation.8")
        };
        public int Latest { get; private set; } = -1;
        public int PairMember(int pair, int side) => itinerary[pair*2+side];
        const string LastPage="Colares.LastPage168";
        public int Suggestion()
        {
            // Rejoin the most recent unfinished comparison, even after a detour or a reload.
            int latest=System.Array.IndexOf(itinerary,Latest);
            if(latest>=0&&Has(Latest)){
                int other=itinerary[latest^1];
                if(other<Length&&!Has(other))return other;
            }
            // Follow a lead already opened, even if the first find was in the last district.
            for(int i=0;i<itinerary.Length;i+=2){
                int a=itinerary[i], b=itinerary[i+1];
                if(a<Length&&b<Length&&Has(a)!=Has(b))return Has(a)?b:a;
            }
            foreach(int id in itinerary)if(id<Length&&!Has(id))return id;
            for(int id=0;id<Length;id++)if(!Has(id))return id;
            return -1;
        }
        public int Destination() => CampaignDirector174.Destination(this);
        internal int StoryChapter=>cinema&&!Menu16.FreeExploration?Mathf.Clamp(cinema.NextFilm,1,8):Narrative121.Chapter(Total,0)+1;
        // Progress for sound, lighting and encounters. It cannot be raised by
        // collecting unrelated papers and is independent of inventory size.
        internal int Pace {
            get {
                if(!cinema||Menu16.FreeExploration||Campaign163.Active<0)return Total;
                int chapter=cinema.NextFilm;
                if(chapter<1)return 0;
                if(chapter>8)return 16;
                int step=2*(chapter-1);
                return step+(Has(CampaignDirector174.RouteItem(step))?1:0)+(Has(CampaignDirector174.RouteItem(step+1))?1:0);
            }
        }
        internal bool LeavingRoom=>cinema&&cinema.AtFirstRoom;
        public string Lead()
        {
            if(LeavingRoom)return Lex.Key("Dir.depart");
            if(cinema&&cinema.ReviewReady)return cinema.ReviewHint;
            int id=Destination();
            return id<0?Lex.Key("Investigation.9"):Place(id);
        }
        public string NextStep()
        {
            int id=Destination();
            if(LeavingRoom||id<0||cinema&&cinema.ReviewReady)return Lead();
            if(Total==0)return CampaignDirector174.Action(0,id,Lead());
            if(cinema&&!Menu16.FreeExploration&&cinema.NextFilm is >=1 and <=8){
                int chapter=cinema.NextFilm,anchor=CampaignDirector174.Anchor(chapter);
                // An absent negative is not a reason to send Miguel back across the island.
                if(chapter==5&&Has(anchor)&&!StoryEvents1211.Found(3))
                    return Title(15)+"  /  "+Place(15);
                if(Has(anchor))return CampaignDirector174.FieldHint(chapter)+"\n"+
                    Lex.Key("Pace.or")+"  "+Place(CampaignDirector174.Supplement(chapter));
                if(chapter==5||chapter==6)return Title(anchor)+"  /  "+Place(anchor);
            }
            string place=Place(id);
            // Keep the exact room and surface in every language, even when the
            // route changes after collecting an item out of order.
            // Several consecutive stops share a building. The first landmark alone
            // used to send Miguel outside his own house in search of another address.
            if(id==7||id==8||id==3||id==11||id==12||id==14)
                return Title(id)+"  /  "+place;
            return CampaignDirector174.Action(Total,id,Title(id))+"  /  "+place;
        }
        // Use the same branch for the notebook map and the on-foot objective.
        // No map pin for a decision, a conversation without a fixed address or the album.
        internal bool ChartLead(out Vector3 world,out string label){
            world=default;label=null;
            if(cinema&&!Menu16.FreeExploration&&(LeavingRoom||cinema.ReviewReady||cinema.NextFilm>=9))return false;
            int id=Destination();
            if(cinema&&!Menu16.FreeExploration&&cinema.NextFilm is >=1 and <=8){
                int c=cinema.NextFilm;
                id=CampaignDirector174.Anchor(c);
                if(Has(id)){
                    if(c==5&&!StoryEvents1211.Found(3))id=15;
                    else{
                        if(c==5||c==8)return false;
                        world=c switch{
                            1=>Item(7).position,2=>new(-56,0,-32),3=>new(-11,0,-45),
                            4=>new(-64,0,-32),6=>new(0,0,174),_=>new(0,0,196)
                        };
                        label=CampaignDirector174.FieldHint(c);
                        return true;
                    }
                }
            }
            if(id<0||!Item(id))return false;
            world=Item(id).position;label=Title(id);return true;
        }
        public string Reflection()
        {
            for(int i=0;i<itinerary.Length;i++)
                if(itinerary[i]==Latest&&Has(itinerary[i^1]))return CrossChecks[i/2];
            return Lex.Key("Investigation.10")+NextStep();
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
            if(Campaign163.Active>=0&&prefix=="Colares."){var data=Campaign163.Slot(Campaign163.Active);RestoreMask(data==null?0:Campaign163.EvidenceMask(data));return;}
            int village = Mathf.Clamp(PlayerPrefs.GetInt(prefix+"Progress"), 0, evidence.Length);
            int district = Mathf.Clamp(PlayerPrefs.GetInt(prefix+"Expansion19"), 0, Length-evidence.Length);
            int legacy = ((1 << village)-1) | (((1 << district)-1) << evidence.Length);
            RestoreMask(PlayerPrefs.GetInt(prefix+SaveKey, legacy));
        }

        public void RestoreMask(int bits)
        {
            found = bits & ((1 << Length)-1);
            int last=Campaign163.GetInt(LastPage)-1;
            Latest=Has(last)?last:-1;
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
            if(Campaign163.Active>=0&&prefix=="Colares."){Campaign163.Request();return;}
            PlayerPrefs.SetInt(prefix+SaveKey, found);
            PlayerPrefs.SetInt(prefix+"Progress", collected);
            PlayerPrefs.SetInt(prefix+"Expansion19", expansion ? expansion.progress : 0);
        }

        public bool Register(int id)
        {
            if (id < 0 || id >= Length || Has(id) || !Item(id)) return false;
            Latest = id;
            if(Campaign163.Active>=0)Campaign163.SetInt(LastPage,id+1);
            Campaign163.Request();
            found |= 1 << id;
            if (id < evidence.Length) collected++;
            else expansion.progress++;
            Item(id).gameObject.SetActive(false);
            focus = -1;
            return true;
        }

        System.Func<int,bool> collectedItem;
        System.Func<int,Transform> byId;
        public int Aim(Camera camera){
            float best=float.PositiveInfinity;
            return Focus(camera,ref best);
        }
        internal int Focus(Camera camera,ref float best){
            if(!camera||JournalOpen||(cinema&&cinema.Playing))return focus=-1;
            return focus=InteractionFocus120.Paper(camera,null,Length,collectedItem??=Has,byId??=Item,ref best);
        }

        void Update()
        {
            if (!Tap(Cmd.Use)) return;
            if (VillageDialogue10.ClosedFrame == Time.frameCount || InteractionFocus120.Target() != this || focus < 0) return;
            Vector3 position = Item(focus).position;
            if (!Register(focus)) return;
            Arrival159.Done(Lesson.Record);
            Objectives1201.DismissNotice();
            LastCollectionFrame = Time.frameCount;
            SaveDocuments();
            if (player) player.SaveCheckpoint();
            PlayerPrefs.Save();
            InteractionFeedback1203.Evidence(position);
            AmbientSound130.Play(AmbientSound130.Cue.Paper,AmbientSound130.Bus.Efeitos,position,.26f,true,.91f);
        }

        void OnGUI()
        {
            if (InteractionFocus120.Target() == this && focus >= 0)
                RetroPrompt143.Draw(Label(Cmd.Use), Lex.Key("Investigation.13") + Title(focus).ToLowerInvariant());
        }
    }
}
