using System.Collections.Generic;
using System.Text;

namespace LearningCraft
{
    /// <summary>
    /// Parser CSV pequeño, suficiente para prototipos.
    /// Soporta comas dentro de campos entre comillas y comillas escapadas como "".
    /// </summary>
    public static class CsvParser
    {
        public static List<List<string>> Parse(string text)
        {
            var rows = new List<List<string>>();
            var currentRow = new List<string>();
            var currentField = new StringBuilder();
            bool insideQuotes = false;

            if (string.IsNullOrEmpty(text))
            {
                return rows;
            }

            for (int i = 0; i < text.Length; i++)
            {
                char current = text[i];

                if (current == '"')
                {
                    if (insideQuotes && i + 1 < text.Length && text[i + 1] == '"')
                    {
                        currentField.Append('"');
                        i++;
                    }
                    else
                    {
                        insideQuotes = !insideQuotes;
                    }

                    continue;
                }

                if (current == ',' && !insideQuotes)
                {
                    currentRow.Add(currentField.ToString().Trim());
                    currentField.Clear();
                    continue;
                }

                if ((current == '\n' || current == '\r') && !insideQuotes)
                {
                    if (current == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
                    {
                        i++;
                    }

                    currentRow.Add(currentField.ToString().Trim());
                    currentField.Clear();

                    if (!IsEmptyRow(currentRow))
                    {
                        rows.Add(currentRow);
                    }

                    currentRow = new List<string>();
                    continue;
                }

                currentField.Append(current);
            }

            currentRow.Add(currentField.ToString().Trim());
            if (!IsEmptyRow(currentRow))
            {
                rows.Add(currentRow);
            }

            return rows;
        }

        private static bool IsEmptyRow(List<string> row)
        {
            foreach (string value in row)
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
