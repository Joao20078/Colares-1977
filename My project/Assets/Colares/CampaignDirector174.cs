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
        static readonly float[] arc = { .15f, .25f, .45f, .55f, .75f, .85f, .90f, 1f, .35f };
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

        internal static int Destination(Investigation11 book)
        {
            if (book.Length != route.Length || Menu16.FreeExploration) return book.Suggestion();
            foreach (int id in route) if (!book.Has(id)) return id;
            return -1;
        }

        internal static string Action(int count, int next, string fallback)
        {
            // An early discovery can put a different document at the front.
            // Never describe an event as having happened in that case.
            if (Menu16.FreeExploration || count < 0 || count >= route.Length || route[count] != next)
                return fallback;
            return Lex.Key("Route.step" + count);
        }

        // A favour has two independent sources. Old fieldwork counts even if
        // Miguel had not met the person yet. The two masks are local to a slot.
        const string Requests="Colares.Requests179", Replies="Colares.Replies179";
        static readonly int[] observation={1,0,2,5,6,3};
        static readonly int[] paper={6,0,2,10,12,5};
        internal static bool Asked(int i)=>i>=0&&i<6&&(Campaign163.GetInt(Requests)&(1<<i))!=0;
        internal static bool Returned(int i)=>Asked(i)&&(Campaign163.GetInt(Replies)&(1<<i))!=0;
        internal static bool Offered(int i,Investigation11 book)=>Campaign163.Active>=0&&book&&
            !Menu16.FreeExploration&&i>=0&&i<6&&(Asked(i)||book.Total>=observation[i]*2);
        static int Missing(int i)=>!StoryEvents1211.Found(observation[i])?observation[i]:
            // Before RC179 the river negative had no suffix. Keep those comparisons valid.
            i==5&&(!StoryEvents1211.Found(4)||Campaign163.GetInt("Colares.RiverPrint179")==1)?4:-1;
        internal static bool Ready(int i,Investigation11 book)=>Asked(i)&&book&&book.Has(paper[i])&&Missing(i)<0;
        internal static string Topic(int i,Investigation11 book)=>Lex.Key(Returned(i)?"Dir.after":
            Ready(i,book)?"Dir.tell":Asked(i)?"Dir.review":"Dir.help");
        internal static string Clue(int i,Investigation11 book){
            int task=Missing(i);
            if(task>=0)return Lex.Key("Trail.where"+task);
            if(!book.Has(paper[i]))return book.Title(paper[i])+"  /  "+book.Place(paper[i]);
            return Lex.Key("Dir.tell");
        }
        internal static string[] Exchange(int i,Investigation11 book){
            if(Returned(i))return new[]{Lex.Key("Dir.reply"+i)};
            if(Ready(i,book))return new[]{Lex.Key("Dir.reply"+i)};
            Campaign163.SetInt(Requests,Campaign163.GetInt(Requests)|(1<<i));
            return new[]{Lex.Key("Dir.request"+i)};
        }
        internal static void FinishExchange(int i,Investigation11 book){
            if(!Ready(i,book)||Returned(i))return;
            Campaign163.SetInt(Replies,Campaign163.GetInt(Replies)|(1<<i));
            if(!Narrative121.Filed)Campaign163.SetInt("Colares.Confidant179",i+1);
        }
        internal static void DrawCases(Investigation11 book,GUIStyle label,GUIStyle ink){
            if(!book||Campaign163.Active<0)return;
            for(int pass=0;pass<2;pass++)for(int i=0;i<6;i++){
                if(!Asked(i)||Returned(i)!=(pass==1))continue;
                Lex.Line(Objectives1201.ResidentName(i)+"  /  "+Topic(i,book),label);
                Lex.Line(Lex.Key("Dir.request"+i),ink);
                if(Returned(i))Lex.Line(Lex.Key("Dir.reply"+i),ink);
                else Lex.Line(Clue(i,book),label);
                GUILayout.Space(10);
            }
        }

        internal static float Recovery(int count) => Mathf.Lerp(31, 10, Pressure(count));
        internal static float ResponseDelay(int count) => Mathf.Lerp(2.65f, .85f, Pressure(count));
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
