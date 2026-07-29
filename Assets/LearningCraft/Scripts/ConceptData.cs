using System;

namespace LearningCraft
{
    [Serializable]
    public class ConceptData
    {
        public string id;
        public string displayName;
        public string description;
        public string category;
        public bool unlockedAtStart;

        public ConceptData(
            string id,
            string displayName,
            string description,
            string category,
            bool unlockedAtStart)
        {
            this.id = id;
            this.displayName = displayName;
            this.description = description;
            this.category = category;
            this.unlockedAtStart = unlockedAtStart;
        }
    }
}
