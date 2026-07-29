using System;
using System.Collections.Generic;
using UnityEngine;

namespace LearningCraft
{
    public class LearningCraftDatabase : MonoBehaviour
    {
        [Header("Archivo de contenido")]
        [SerializeField] private TextAsset learningCraftCsv;

        private readonly Dictionary<string, ConceptData> conceptsById =
            new Dictionary<string, ConceptData>(StringComparer.OrdinalIgnoreCase);

        private readonly Dictionary<string, CombinationData> combinationsByKey =
            new Dictionary<string, CombinationData>(StringComparer.OrdinalIgnoreCase);

        private readonly List<ConceptData> allConcepts = new List<ConceptData>();
        private readonly List<CombinationData> allCombinations = new List<CombinationData>();

        public IReadOnlyList<ConceptData> AllConcepts => allConcepts;
        public IReadOnlyList<CombinationData> AllCombinations => allCombinations;
        public int ConceptCount => allConcepts.Count;

        public void Initialize()
        {
            conceptsById.Clear();
            combinationsByKey.Clear();
            allConcepts.Clear();
            allCombinations.Clear();

            if (learningCraftCsv == null)
            {
                Debug.LogError("LearningCraftDatabase: no se asignó el archivo CSV.", this);
                return;
            }

            List<List<string>> rows = CsvParser.Parse(learningCraftCsv.text);
            if (rows.Count < 2)
            {
                Debug.LogError("LearningCraftDatabase: el CSV está vacío o no tiene datos.", this);
                return;
            }

            Dictionary<string, int> header = BuildHeaderMap(rows[0]);
            ValidateRequiredHeaders(header);

            var pendingCombinations = new List<CombinationData>();

            for (int rowIndex = 1; rowIndex < rows.Count; rowIndex++)
            {
                List<string> row = rows[rowIndex];
                string rowType = GetValue(row, header, "rowType").Trim();

                if (string.Equals(rowType, "concept", StringComparison.OrdinalIgnoreCase))
                {
                    ParseConceptRow(row, header, rowIndex + 1);
                }
                else if (string.Equals(rowType, "combination", StringComparison.OrdinalIgnoreCase))
                {
                    CombinationData combination = ParseCombinationRow(row, header, rowIndex + 1);
                    if (combination != null)
                    {
                        pendingCombinations.Add(combination);
                    }
                }
                else
                {
                    Debug.LogWarning(
                        $"LearningCraftDatabase: tipo de fila desconocido '{rowType}' en la línea {rowIndex + 1}.",
                        this);
                }
            }

            foreach (CombinationData combination in pendingCombinations)
            {
                RegisterCombination(combination);
            }

            Debug.Log(
                $"LearningCraftDatabase: cargados {allConcepts.Count} conceptos y {allCombinations.Count} combinaciones.",
                this);
        }

        public bool TryGetConcept(string conceptId, out ConceptData concept)
        {
            concept = null;
            if (string.IsNullOrWhiteSpace(conceptId))
            {
                return false;
            }

            return conceptsById.TryGetValue(conceptId.Trim(), out concept);
        }

        public bool TryGetCombination(
            string conceptAId,
            string conceptBId,
            out CombinationData combination,
            out ConceptData result)
        {
            combination = null;
            result = null;

            if (string.IsNullOrWhiteSpace(conceptAId) || string.IsNullOrWhiteSpace(conceptBId))
            {
                return false;
            }

            string key = CreateCombinationKey(conceptAId, conceptBId);
            if (!combinationsByKey.TryGetValue(key, out combination))
            {
                return false;
            }

            return conceptsById.TryGetValue(combination.resultId, out result);
        }

        private void ParseConceptRow(List<string> row, Dictionary<string, int> header, int csvLine)
        {
            string id = GetValue(row, header, "id").Trim();
            string displayName = GetValue(row, header, "name").Trim();
            string description = GetValue(row, header, "description").Trim();
            string category = GetValue(row, header, "category").Trim();
            string unlockedRaw = GetValue(row, header, "unlockedAtStart").Trim();

            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(displayName))
            {
                Debug.LogError(
                    $"LearningCraftDatabase: concepto inválido en la línea {csvLine}. Debe tener id y name.",
                    this);
                return;
            }

            if (conceptsById.ContainsKey(id))
            {
                Debug.LogError(
                    $"LearningCraftDatabase: el concepto '{id}' está duplicado en la línea {csvLine}.",
                    this);
                return;
            }

            bool unlockedAtStart = ParseBool(unlockedRaw);
            var concept = new ConceptData(id, displayName, description, category, unlockedAtStart);

            conceptsById.Add(id, concept);
            allConcepts.Add(concept);
        }

        private CombinationData ParseCombinationRow(
            List<string> row,
            Dictionary<string, int> header,
            int csvLine)
        {
            string conceptA = GetValue(row, header, "conceptA").Trim();
            string conceptB = GetValue(row, header, "conceptB").Trim();
            string result = GetValue(row, header, "result").Trim();
            string explanation = GetValue(row, header, "explanation").Trim();

            if (string.IsNullOrWhiteSpace(conceptA)
                || string.IsNullOrWhiteSpace(conceptB)
                || string.IsNullOrWhiteSpace(result))
            {
                Debug.LogError(
                    $"LearningCraftDatabase: combinación inválida en la línea {csvLine}. " +
                    "Debe tener conceptA, conceptB y result.",
                    this);
                return null;
            }

            return new CombinationData(conceptA, conceptB, result, explanation);
        }

        private void RegisterCombination(CombinationData combination)
        {
            if (!conceptsById.ContainsKey(combination.conceptAId))
            {
                Debug.LogError(
                    $"LearningCraftDatabase: la combinación usa un conceptA inexistente: " +
                    $"'{combination.conceptAId}'.",
                    this);
                return;
            }

            if (!conceptsById.ContainsKey(combination.conceptBId))
            {
                Debug.LogError(
                    $"LearningCraftDatabase: la combinación usa un conceptB inexistente: " +
                    $"'{combination.conceptBId}'.",
                    this);
                return;
            }

            if (!conceptsById.ContainsKey(combination.resultId))
            {
                Debug.LogError(
                    $"LearningCraftDatabase: la combinación produce un resultado inexistente: " +
                    $"'{combination.resultId}'.",
                    this);
                return;
            }

            string key = CreateCombinationKey(combination.conceptAId, combination.conceptBId);
            if (combinationsByKey.ContainsKey(key))
            {
                Debug.LogError(
                    $"LearningCraftDatabase: combinación duplicada para " +
                    $"'{combination.conceptAId}' + '{combination.conceptBId}'.",
                    this);
                return;
            }

            combinationsByKey.Add(key, combination);
            allCombinations.Add(combination);
        }

        private static string CreateCombinationKey(string firstId, string secondId)
        {
            string first = firstId.Trim().ToLowerInvariant();
            string second = secondId.Trim().ToLowerInvariant();

            return string.CompareOrdinal(first, second) <= 0
                ? $"{first}|{second}"
                : $"{second}|{first}";
        }

        private static Dictionary<string, int> BuildHeaderMap(List<string> headerRow)
        {
            var header = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < headerRow.Count; i++)
            {
                string columnName = headerRow[i].Trim().TrimStart('\uFEFF');
                if (!string.IsNullOrWhiteSpace(columnName) && !header.ContainsKey(columnName))
                {
                    header.Add(columnName, i);
                }
            }

            return header;
        }

        private static void ValidateRequiredHeaders(Dictionary<string, int> header)
        {
            string[] requiredHeaders =
            {
                "rowType", "id", "name", "description", "category", "unlockedAtStart",
                "conceptA", "conceptB", "result", "explanation"
            };

            foreach (string requiredHeader in requiredHeaders)
            {
                if (!header.ContainsKey(requiredHeader))
                {
                    Debug.LogError(
                        $"LearningCraftDatabase: falta la columna obligatoria '{requiredHeader}' en el CSV.");
                }
            }
        }

        private static string GetValue(
            List<string> row,
            Dictionary<string, int> header,
            string columnName)
        {
            if (!header.TryGetValue(columnName, out int index))
            {
                return string.Empty;
            }

            return index >= 0 && index < row.Count ? row[index] : string.Empty;
        }

        private static bool ParseBool(string value)
        {
            return string.Equals(value, "true", StringComparison.OrdinalIgnoreCase)
                   || string.Equals(value, "1", StringComparison.OrdinalIgnoreCase)
                   || string.Equals(value, "yes", StringComparison.OrdinalIgnoreCase)
                   || string.Equals(value, "si", StringComparison.OrdinalIgnoreCase)
                   || string.Equals(value, "sí", StringComparison.OrdinalIgnoreCase);
        }
    }
}
