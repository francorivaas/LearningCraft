using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LearningCraft
{
    public class ConceptButton : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text conceptNameText;
        [SerializeField] private TMP_Text categoryText;

        private ConceptData concept;

        public void Setup(ConceptData conceptData, Action<ConceptData> onClicked)
        {
            concept = conceptData;

            if (button == null)
            {
                button = GetComponent<Button>();
            }

            if (conceptNameText != null)
            {
                conceptNameText.text = concept.displayName;
            }

            if (categoryText != null)
            {
                categoryText.text = concept.category;
                categoryText.gameObject.SetActive(!string.IsNullOrWhiteSpace(concept.category));
            }

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onClicked?.Invoke(concept));
        }
    }
}
