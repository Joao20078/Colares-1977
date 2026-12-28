using UnityEngine;

namespace Colares
{
    // A route is advice, never an unlock condition. The pairs in Investigation11
    // still describe what can be compared, including in a pre-director save.
    internal static class CampaignDirector174
    {
        static readonly int[] route = { 0,7, 6,1, 4,2, 5,9, 15,8, 11,10, 3,12, 14,13 };
        // Dramatic targets, not a measurement of the player. The last entry
        // belongs to the return trip, after the sixteenth document.
        static readonly float[] arc = { .045f, .14f, .245f, .405f, .49f, .63f, .78f, .91f, .105f };
        static readonly float[] secondCut = { .67f,.72f,.61f,.62f,.66f,.72f,.61f,.69f };
        static readonly float[] firstCut = { .30f,.27f,.29f,.24f,.33f,.25f,.23f,.32f };

        internal static float Pressure(int count) => arc[Mathf.Clamp(count / 2, 0, 8)];
        internal static float Cut(int scene, bool last) =>
            scene >= 0 && scene < 8 ? (last ? secondCut[scene] : firstCut[scene]) : (last ? .665f : .335f);

        internal static bool InLodging(Vector3 p, Investigation11 book)
        {
            if (!book || !book.Item(0) || !book.Item(7)) return false;
            Vector3 middle = (book.Item(0).position + book.Item(7).position) * .5f;
            return Mathf.Abs(p.x - middle.x) < 7.3f && Mathf.Abs(p.z - middle.z) < 5.2f;
        }

        // The charge sheet belongs to a chapter, not a document count. An
        // accepted observation never adds an unread document to the inventory.
        internal const string FieldRoute="Colares.FieldRoute13";
        static int Written=>Campaign163.Active<0||Menu16.FreeExploration?0:Campaign163.GetInt(FieldRoute);
        public static int RouteItem(int step) => route[step];
        internal static int Anchor(int chapter)=>chapter switch{5=>8,6=>10,_=>route[2*chapter-2]};
        internal static int Supplement(int chapter){
            int a=route[2*chapter-2];
            return a==Anchor(chapter)?route[2*chapter-1]:a;
        }
        static bool Signed(int chapter)=>(Written&(1<<(chapter-1)))!=0;
        internal static bool FieldSource(int chapter,int findings,int replies,int permissions,int heard)=>
            chapter==8?(replies&permissions&63)!=0:
            (findings&(1<<(chapter-1)))!=0&&(chapter!=2||(heard&1)!=0);
        static bool FieldSource(int chapter)=>FieldSource(chapter,StoryEvents1211.Recorded,
            Campaign163.GetInt(Replies),Campaign163.GetInt(VillageDialogue10.PrivateKey),Campaign163.GetInt("Colares.FieldWitness173"));
        internal static bool ByField(int chapter,Investigation11 book)=>Signed(chapter)||
            (book.Has(Anchor(chapter))&&!book.Has(Supplement(chapter))&&FieldSource(chapter));
        internal static bool ReadyToWrite(int chapter,Investigation11 book){
            if(!book||chapter<1||chapter>8||Menu16.FreeExploration)return false;
            return book.Has(Anchor(chapter))&&(book.Has(Supplement(chapter))||FieldSource(chapter));
        }
        internal static void Sign(int chapter,Investigation11 book){
            if(ByField(chapter,book))Campaign163.SetInt(FieldRoute,Written|(1<<(chapter-1)));
        }
        internal static string Note(int chapter){
            if(Signed(chapter))return Lex.Key("Pace.note"+chapter);
            // A written account can settle the chapter even if the player
            // declined to answer Bento. Never invent a gesture on that route.
            if(chapter==8&&Reply!=1)return Lex.Key(Reply==2?"Night.still":"Night.unsure");
            return Lex.Key("Thread."+chapter);
        }
        // A single lead for the HUD, journal and paper map. Optional papers
        // remain collectible out of order. A paper never stands in for a witness.
        internal static string Direction(int id)=>Lex.Key(id switch{
            0=>"Route.step0",6=>"Flow.pier",4=>"Flow.map",5=>"Flow.print",
            8=>"Flow.clinic",10=>"Flow.chapel",3=>"Flow.path",14=>"Flow.letter",
            15=>"Flow.report",13=>"Flow.last",_=>"Investigation.9"
        });
        internal static int LeadPaper(int chapter,Investigation11 book){
            int anchor=Anchor(chapter);
            if(!book.Has(anchor))return anchor;
            if(chapter==5&&!StoryEvents1211.Found(3)||chapter==8)return Supplement(chapter);
            return -1;
        }
        internal static string FieldHint(int chapter){
            if(chapter==4&&StoryEvents1211.RiverPlate&&PhotoArchive45.Guides)
                return Controls159.Label(Cmd.Camera)+"   "+Lex.Key("Trail.do3");
            return Lex.Key(chapter switch{
                1=>"Trail.where0",2=>"Trail.where1",3=>"Trail.where2",4=>"Trail.where3",
                5=>"Pace.note5",6=>"Trail.where5",7=>"Trail.where6",_=>"Flow.last"
            });
        }
        internal static int Destination(Investigation11 book)
        {
            if (book.Length != route.Length || Menu16.FreeExploration) return book.Suggestion();
            int accepted=Written;
            for(int i=0;i<route.Length;i++){
                if((accepted&(1<<(i/2)))!=0&&route[i]==Supplement(i/2+1))continue;
                if(!book.Has(route[i]))return route[i];
            }
            return -1;
        }
        internal static string Action(int count,int next,string fallback){
            if(Menu16.FreeExploration)return fallback;
            int step=System.Array.IndexOf(route,next);
            return step>=0?Lex.Key("Route.step"+step):fallback;
        }
        // Leave some clues completely ordinary. At the other locations the
        // paper can still answer Miguel, but a field action takes priority.
        internal static bool EchoChapter(int index)=>index is 1 or 3 or 5 or 7;

        // A favour has two independent sources. Old fieldwork counts even if
        // Miguel had not met the person yet. The two masks are local to a slot.
        const string Requests="Colares.Requests179", Replies="Colares.Replies179";
        static readonly int[] observation={1,0,2,5,6,3};
        static readonly int[] paper={6,0,2,10,12,5};
        const string Follow="Colares.Follow182", Market="Colares.Market182";
        internal static bool Asked(int i)=>i>=0&&i<8&&(Campaign163.GetInt(Requests)&(1<<i))!=0;
        internal static bool Returned(int i)=>Asked(i)&&(Campaign163.GetInt(Replies)&(1<<i))!=0;
        internal static bool Offered(int i,Investigation11 book)=>Campaign163.Active>=0&&book&&
            !Menu16.FreeExploration&&i>=0&&i<8&&(i>=6||Asked(i)||book.Pace>=observation[i]*2);

        // The market comparison and Nilo's wind test don't consume a campaign document.
        internal static void CompareMarket()=>Campaign163.SetInt(Market,1);
        internal static bool MarketSeen=>Campaign163.GetInt(Market)!=0;
        static bool WindNote=>(Campaign163.GetInt("colares.fieldarchive134")&2)!=0;
        static int Missing(int i)=>!StoryEvents1211.Found(observation[i])?observation[i]:
            i==5&&(!StoryEvents1211.Found(4)||Campaign163.GetInt("Colares.RiverPrint179")==1)?4:-1;
        internal static bool Ready(int i,Investigation11 book)=>Asked(i)&&book&&(i switch{
            6=>MarketSeen,7=>PhotoArchive45.Printed(0)&&WindNote,
            _=>book.Has(paper[i])&&Missing(i)<0
        });
        internal static string Topic(int i,Investigation11 book)=>Lex.Key(Returned(i)?"Dir.after":
            Ready(i,book)?"Dir.tell":Asked(i)?"Dir.review":"Dir.help");
        internal static int Following{
            get{
                int i=Campaign163.GetInt(Follow)-1;
                return Campaign163.Active>=0&&!Menu16.FreeExploration&&Asked(i)&&!Returned(i)?i:-1;
            }
        }
        internal static void Toggle(int i){
            if(!Asked(i)||Returned(i)||Campaign163.Active<0||Menu16.FreeExploration)return;
            Campaign163.SetInt(Follow,Following==i?0:i+1);
        }
        static string Exposure(int site)=>"["+Controls159.Label(Cmd.Camera)+"]  "+Lex.Key("Controls.10")+"  ·  "+
            Lex.Key("Photo."+site)+"  /  "+Lex.Key("FieldArchive."+site);
        internal static int CasePhoto(int i){
            if(!Asked(i))return -1;
            return i switch{
                5 when Campaign163.GetInt("Colares.RiverPrint179")>0=>4,
                6 when PhotoArchive45.Printed(2)=>2,
                6 when PhotoArchive45.Printed(3)=>3,
                7 when PhotoArchive45.Printed(0)=>0,
                _=>-1
            };
        }
        internal static string Clue(int i,Investigation11 book){
            if(Ready(i,book))return Lex.Key("Dir.tell")+"  /  "+Objectives1201.ResidentName(i);
            if(i==6){
                if(!PhotoArchive45.Printed(2))return Exposure(2);
                if(!PhotoArchive45.Printed(3))return Exposure(3);
                return Lex.Key("Polish.market");
            }
            if(i==7)return !WindNote?Lex.Key("Polish.wind"):Exposure(0);
            int task=Missing(i);
            if(task>=0&&task!=4)return Lex.Key("Trail.where"+task);
            if(!book.Has(paper[i]))return book.Title(paper[i])+"  /  "+book.Place(paper[i]);
            return Lex.Key("Polish.river");
        }
        internal static string[] Exchange(int i,Investigation11 book){
            if(Returned(i)||Ready(i,book))return new[]{Lex.Key("Dir.reply"+i)};
            Campaign163.SetInt(Requests,Campaign163.GetInt(Requests)|(1<<i));
            string request=Lex.Key("Dir.request"+i);
            // Let Miguel answer immediately if he did the work before they met.
            if(Ready(i,book))return new[]{request,Lex.Key("Dir.reply"+i)};
            return new[]{request};
        }
        internal static void FinishExchange(int i,Investigation11 book){
            if(!Ready(i,book)||Returned(i))return;
            if(Following==i)Campaign163.DeleteKey(Follow);
            Campaign163.SetInt(Replies,Campaign163.GetInt(Replies)|(1<<i));
            if(!Narrative121.Filed)Campaign163.SetInt("Colares.Confidant179",i+1);
        }
        internal static void DrawCase(int i,Investigation11 book,GUIStyle label,GUIStyle ink){
            if(!book||Campaign163.Active<0||!Asked(i))return;
            Lex.Line(Lex.Key(Returned(i)?"Polish.closed":"Polish.open"),label);
            Lex.Line(Lex.Key("Dir.request"+i),ink);
            if(i==6&&MarketSeen)Lex.Line(Lex.Key("Polish.sight"),ink);
            if(i==7&&Ready(i,book))Lex.Line(Lex.Key("Polish.calm"),ink);
            if(Returned(i))Lex.Line(Lex.Key("Dir.reply"+i),ink);
            else{
                Lex.Line(Clue(i,book),label);
                if(Notebook107.Stamp(Controls159.Label(Cmd.Goal)+"   "+
                   Lex.Key(Following==i?"Polish.remove":"Polish.track")))Toggle(i);
            }
            GUILayout.Space(10);
        }

        // These are private, optional interviews. A question counts only once the
        // player has read the reply. The last reader is frozen when the story goes to press.
        const string Interviews="Colares.Private181", Reader="Colares.Reader181";
        internal static bool CanListen(int i,Investigation11 book) =>
            i>=0&&i<6&&book&&book.Pace>=2&&Campaign163.Active>=0&&!Menu16.FreeExploration&&
            !Narrative121.Filed&&(Returned(i)||(Campaign163.GetInt("Colares.Interviews1201")&(1<<i))!=0);
        internal static bool Listened(int i)=>i>=0&&i<6&&(Campaign163.GetInt(Interviews)&(1<<i))!=0;
        internal static void Listen(int i,Investigation11 book){
            if(!CanListen(i,book)||Listened(i))return;
            Campaign163.SetInt(Interviews,Campaign163.GetInt(Interviews)|(1<<i));
            Campaign163.SetInt(Reader,i+1);
        }
        internal static int LastReader {
            get {
                if(Campaign163.Active<0||Menu16.FreeExploration)return -1;
                int i=Campaign163.GetInt(Reader)-1;
                return Listened(i)?i:-1;
            }
        }
        internal static string ReturnLine {
            get {
                int i=LastReader;
                return Lex.Key(i>=0?"Via.back"+i:
                    Campaign163.GetInt("Colares.Interviews1201")!=0||Campaign163.GetInt(Replies)!=0?
                    "Via.bench":"Via.alone");
            }
        }
        internal static void PrivateNotes(int i,GUIStyle label,GUIStyle ink){
            if(Campaign163.Active<0||Menu16.FreeExploration||!Listened(i))return;
            Lex.Line(Lex.Key("Via.ask"),label);
            Lex.Line(Lex.Key("Via.voice"+i),ink);
            GUILayout.Space(8);
        }

        // Time for the reader to look up. Only the end of this interval fades out.
        static readonly float[] hold={0,2.15f,3.2f,2.85f,3.8f,3.5f,2.8f,3.45f,4.25f};
        internal static float PauseBefore(int sequence)=>hold[Mathf.Clamp(sequence,0,8)];
        internal static float Recovery(int count) => Mathf.Lerp(34, 16, Pressure(count));
        internal static float ResponseDelay(int count) => Mathf.Lerp(4.2f, 1.65f, Pressure(count));
        internal static float RestInScore(int count) => Mathf.Lerp(36, 16, Pressure(count));

        // Remember Miguel's answer, not an objective truth about the crossing.
        const string ReplyKey = "Colares.Hull174";
        internal static int Reply => Campaign163.Active < 0 || Menu16.FreeExploration ? 0 :
            Mathf.Clamp(Campaign163.GetInt(ReplyKey), 0, 2);
        internal static bool CanAsk => Campaign163.Active >= 0 && !Menu16.FreeExploration &&
            !Narrative121.Filed && Reply == 0;
        internal static void Remember(int answer)
        {
            if (CanAsk && (answer == 1 || answer == 2)) Campaign163.SetInt(ReplyKey, answer);
        }
        internal static string Line(string moment) => Lex.Key("Hull." + moment + Reply);
    }
}
