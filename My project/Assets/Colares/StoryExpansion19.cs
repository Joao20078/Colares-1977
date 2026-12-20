using UnityEngine;

namespace Colares
{
    // Serialized companion to the village records. Investigation11 owns pickup and persistence.
    public sealed class StoryExpansion19 : MonoBehaviour
    {
        public Investigation11 original;
        public Transform[] clues;
        public string[] titles, notes;
        public int progress;
        public bool JournalOpen => Notebook107.IsOpen;
    }
}
