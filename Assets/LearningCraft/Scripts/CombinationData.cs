using System;

namespace LearningCraft
{
    [Serializable]
    public class CombinationData
    {
        public string conceptAId;
        public string conceptBId;
        public string resultId;
        public string explanation;

        public CombinationData(
            string conceptAId,
            string conceptBId,
            string resultId,
            string explanation)
        {
            this.conceptAId = conceptAId;
            this.conceptBId = conceptBId;
            this.resultId = resultId;
            this.explanation = explanation;
        }
    }
}
