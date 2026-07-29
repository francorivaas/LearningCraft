using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LearningCraft
{
    public class LearningCraftUI : MonoBehaviour
    {
        [Header("Biblioteca")]
        [SerializeField] private Transform libraryContent;
        [SerializeField] private ConceptButton conceptButtonPrefab;
        [SerializeField] private TMP_Text progressText;

        [Header("Zona de combinación")]
        [SerializeField] private Button slotAButton;
        [SerializeField] private TMP_Text slotAText;
        [SerializeField] private Button slotBButton;
        [SerializeField] private TMP_Text slotBText;
        [SerializeField] private Button combineButton;
        [SerializeField] private Button clearButton;

        [Header("Feedback")]
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private TMP_Text resultTitleText;
        [SerializeField] private TMP_Text resultNameText;
        [SerializeField] private TMP_Text resultExplanationText;
        [SerializeField] private TMP_Text statusText;

        [Header("Textos configurables")]
        [SerializeField] private string emptySlotLabel = "Elegir concepto";
        [SerializeField] private string newDiscoveryLabel = "¡Nuevo descubrimiento!";
        [SerializeField] private string knownDiscoveryLabel = "Combinación descubierta";

        private LearningCraftGameManager gameManager;
        private readonly List<ConceptButton> spawnedButtons = new List<ConceptButton>();

        public void Initialize(LearningCraftGameManager manager)
        {
            gameManager = manager;

            combineButton.onClick.RemoveAllListeners();
            combineButton.onClick.AddListener(gameManager.TryCombineSelectedConcepts);

            clearButton.onClick.RemoveAllListeners();
            clearButton.onClick.AddListener(gameManager.ClearSelection);

            slotAButton.onClick.RemoveAllListeners();
            slotAButton.onClick.AddListener(gameManager.ClearSlotA);

            slotBButton.onClick.RemoveAllListeners();
            slotBButton.onClick.AddListener(gameManager.ClearSlotB);

            if (resultPanel != null)
            {
                resultPanel.SetActive(false);
            }

            ShowStatus("Elegí dos conceptos para combinarlos.");
        }

        public void RefreshLibrary(
            IEnumerable<ConceptData> unlockedConcepts,
            int unlockedCount,
            int totalCount)
        {
            ClearSpawnedButtons();

            IEnumerable<ConceptData> orderedConcepts = unlockedConcepts
                .OrderBy(concept => concept.category)
                .ThenBy(concept => concept.displayName);

            foreach (ConceptData concept in orderedConcepts)
            {
                ConceptButton button = Instantiate(conceptButtonPrefab, libraryContent);
                button.Setup(concept, gameManager.SelectConcept);
                spawnedButtons.Add(button);
            }

            if (progressText != null)
            {
                progressText.text = $"Descubiertos: {unlockedCount}/{totalCount}";
            }
        }

        public void SetSelectedConcepts(ConceptData conceptA, ConceptData conceptB)
        {
            slotAText.text = conceptA != null ? conceptA.displayName : emptySlotLabel;
            slotBText.text = conceptB != null ? conceptB.displayName : emptySlotLabel;
            combineButton.interactable = conceptA != null && conceptB != null;
        }

        public void ShowCombinationSuccess(
            ConceptData result,
            CombinationData combination,
            bool isNewDiscovery)
        {
            if (resultPanel != null)
            {
                resultPanel.SetActive(true);
            }

            if (resultTitleText != null)
            {
                resultTitleText.text = isNewDiscovery
                    ? newDiscoveryLabel
                    : knownDiscoveryLabel;
            }

            if (resultNameText != null)
            {
                resultNameText.text = result.displayName;
            }

            if (resultExplanationText != null)
            {
                resultExplanationText.text = string.IsNullOrWhiteSpace(combination.explanation)
                    ? result.description
                    : combination.explanation;
            }

            ShowStatus(
                isNewDiscovery
                    ? $"Se desbloqueó: {result.displayName}."
                    : $"Ya conocías: {result.displayName}.");
        }

        public void ShowCombinationFailure()
        {
            if (resultPanel != null)
            {
                resultPanel.SetActive(false);
            }

            ShowStatus("Estos conceptos todavía no producen un resultado.");
        }

        public void ShowStatus(string message)
        {
            if (statusText != null)
            {
                statusText.text = message;
            }
        }

        private void ClearSpawnedButtons()
        {
            foreach (ConceptButton button in spawnedButtons)
            {
                if (button != null)
                {
                    Destroy(button.gameObject);
                }
            }

            spawnedButtons.Clear();
        }
    }
}
