using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace LearningCraft
{
    public class LearningCraftGameManager : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private LearningCraftDatabase database;
        [SerializeField] private LearningCraftUI ui;

        [Header("Flujo")]
        [Tooltip("Tras una combinación correcta, coloca el resultado en el primer slot para facilitar cadenas.")]
        [SerializeField] private bool carryResultForward = true;

        private readonly HashSet<string> unlockedConceptIds =
            new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);

        private ConceptData selectedConceptA;
        private ConceptData selectedConceptB;

        private void Awake()
        {
            if (database == null || ui == null)
            {
                Debug.LogError(
                    "LearningCraftGameManager: faltan referencias al Database o a la UI.",
                    this);
                enabled = false;
                return;
            }

            database.Initialize();
            ui.Initialize(this);

            foreach (ConceptData concept in database.AllConcepts)
            {
                if (concept.unlockedAtStart)
                {
                    unlockedConceptIds.Add(concept.id);
                }
            }

            RefreshAllUI();
        }

        public void SelectConcept(ConceptData concept)
        {
            if (concept == null || !unlockedConceptIds.Contains(concept.id))
            {
                return;
            }

            if (selectedConceptA == null)
            {
                selectedConceptA = concept;
                ui.ShowStatus($"Primer concepto: {concept.displayName}.");
            }
            else if (selectedConceptB == null)
            {
                selectedConceptB = concept;
                ui.ShowStatus($"Segundo concepto: {concept.displayName}.");
            }
            else
            {
                // Cuando ambos slots están ocupados, mantener A y reemplazar B
                // permite probar rápidamente variaciones con el mismo primer concepto.
                selectedConceptB = concept;
                ui.ShowStatus($"Segundo concepto reemplazado por: {concept.displayName}.");
            }

            ui.SetSelectedConcepts(selectedConceptA, selectedConceptB);
        }

        public void TryCombineSelectedConcepts()
        {
            if (selectedConceptA == null || selectedConceptB == null)
            {
                ui.ShowStatus("Primero tenés que elegir dos conceptos.");
                return;
            }

            bool found = database.TryGetCombination(
                selectedConceptA.id,
                selectedConceptB.id,
                out CombinationData combination,
                out ConceptData result);

            if (!found)
            {
                ui.ShowCombinationFailure();
                return;
            }

            bool isNewDiscovery = unlockedConceptIds.Add(result.id);
            ui.ShowCombinationSuccess(result, combination, isNewDiscovery);

            if (isNewDiscovery)
            {
                RefreshLibrary();
            }

            if (carryResultForward)
            {
                selectedConceptA = result;
                selectedConceptB = null;
            }
            else
            {
                selectedConceptA = null;
                selectedConceptB = null;
            }

            ui.SetSelectedConcepts(selectedConceptA, selectedConceptB);
        }

        public void ClearSelection()
        {
            selectedConceptA = null;
            selectedConceptB = null;
            ui.SetSelectedConcepts(selectedConceptA, selectedConceptB);
            ui.ShowStatus("Selección limpiada.");
        }

        public void ClearSlotA()
        {
            selectedConceptA = null;
            ui.SetSelectedConcepts(selectedConceptA, selectedConceptB);
            ui.ShowStatus("Primer espacio liberado.");
        }

        public void ClearSlotB()
        {
            selectedConceptB = null;
            ui.SetSelectedConcepts(selectedConceptA, selectedConceptB);
            ui.ShowStatus("Segundo espacio liberado.");
        }

        private void RefreshAllUI()
        {
            RefreshLibrary();
            ui.SetSelectedConcepts(selectedConceptA, selectedConceptB);
        }

        private void RefreshLibrary()
        {
            IEnumerable<ConceptData> unlockedConcepts = database.AllConcepts
                .Where(concept => unlockedConceptIds.Contains(concept.id));

            ui.RefreshLibrary(
                unlockedConcepts,
                unlockedConceptIds.Count,
                database.ConceptCount);
        }
    }
}
