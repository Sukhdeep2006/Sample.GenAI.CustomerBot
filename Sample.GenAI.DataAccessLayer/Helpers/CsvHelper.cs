using System.Globalization;
using System.Reflection;
using System.Text;

namespace Sample.GenAI.DataAccessLayer.Helpers
{
    public class CsvHelper<T> where T : class, new()
    {
        private readonly string _filePath;
        private readonly object _lockObject = new();

        public CsvHelper(string filePath)
        {
            _filePath = filePath;
        }

        public List<T> ReadAll()
        {
            lock (_lockObject)
            {
                if (!File.Exists(_filePath))
                {
                    return new List<T>();
                }

                var records = new List<T>();
                var lines = File.ReadAllLines(_filePath);

                if (lines.Length == 0)
                    return records;

                var headers = ParseCsvLine(lines[0]);
                var properties = typeof(T).GetProperties();

                for (int i = 1; i < lines.Length; i++)
                {
                    var values = ParseCsvLine(lines[i]);
                    var record = new T();

                    for (int j = 0; j < headers.Length && j < values.Length; j++)
                    {
                        var property = properties.FirstOrDefault(p =>
                            p.Name.Equals(headers[j], StringComparison.OrdinalIgnoreCase));

                        if (property != null && property.CanWrite)
                        {
                            property.SetValue(record, values[j]);
                        }
                    }

                    records.Add(record);
                }

                return records;
            }
        }

        public void WriteAll(List<T> records)
        {
            lock (_lockObject)
            {
                var properties = typeof(T).GetProperties();
                var lines = new List<string>();

                var header = string.Join(",", properties.Select(p => p.Name));
                lines.Add(header);

                foreach (var record in records)
                {
                    var values = properties.Select(p =>
                    {
                        var value = p.GetValue(record)?.ToString() ?? string.Empty;
                        return EscapeCsvField(value);
                    });
                    lines.Add(string.Join(",", values));
                }

                File.WriteAllLines(_filePath, lines);
            }
        }

        public void Add(T record)
        {
            lock (_lockObject)
            {
                var records = ReadAll();
                records.Add(record);
                WriteAll(records);
            }
        }

        public void Update(Func<T, bool> predicate, Action<T> updateAction)
        {
            lock (_lockObject)
            {
                var records = ReadAll();
                var recordsToUpdate = records.Where(predicate).ToList();

                foreach (var record in recordsToUpdate)
                {
                    updateAction(record);
                }

                WriteAll(records);
            }
        }

        public void Delete(Func<T, bool> predicate)
        {
            lock (_lockObject)
            {
                var records = ReadAll();
                records.RemoveAll(r => predicate(r));
                WriteAll(records);
            }
        }

        public T? FindFirst(Func<T, bool> predicate)
        {
            var records = ReadAll();
            return records.FirstOrDefault(predicate);
        }

        public List<T> FindAll(Func<T, bool> predicate)
        {
            var records = ReadAll();
            return records.Where(predicate).ToList();
        }

        private string[] ParseCsvLine(string line)
        {
            var values = new List<string>();
            var currentValue = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        currentValue.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    values.Add(currentValue.ToString());
                    currentValue.Clear();
                }
                else
                {
                    currentValue.Append(c);
                }
            }

            values.Add(currentValue.ToString());
            return values.ToArray();
        }

        private string EscapeCsvField(string field)
        {
            if (field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r'))
            {
                return $"\"{field.Replace("\"", "\"\"")}\"";
            }
            return field;
        }
    }
}
