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
