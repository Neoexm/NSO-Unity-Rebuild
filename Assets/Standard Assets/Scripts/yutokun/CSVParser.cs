using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace yutokun
{
    public static class CSVParser
    {
        public static List<List<string>> LoadFromPath(string path, Delimiter delimiter = Delimiter.Auto, Encoding encoding = null)
        {
            encoding ??= Encoding.UTF8;

            if (delimiter == Delimiter.Auto)
            {
                delimiter = EstimateDelimiter(path);
            }

            return Parse(File.ReadAllText(path, encoding), delimiter);
        }

        public static Task<List<List<string>>> LoadFromPathAsync(string path, Delimiter delimiter = Delimiter.Auto, Encoding encoding = null)
        {
            return Task.Run(() => LoadFromPath(path, delimiter, encoding));
        }

        private static Delimiter EstimateDelimiter(string path)
        {
            string extension = Path.GetExtension(path);

            if (extension.Equals(".csv", StringComparison.OrdinalIgnoreCase))
            {
                return Delimiter.Comma;
            }

            if (extension.Equals(".tsv", StringComparison.OrdinalIgnoreCase))
            {
                return Delimiter.Tab;
            }

            throw new Exception("Delimiter estimation failed. Unknown Extension: " + extension);
        }

        public static List<List<string>> LoadFromString(string data, Delimiter delimiter = Delimiter.Comma)
        {
            if (delimiter == Delimiter.Auto)
            {
                throw new InvalidEnumArgumentException("Delimiter estimation from string is not supported.");
            }

            return Parse(data, delimiter);
        }

        private static List<List<string>> Parse(string data, Delimiter delimiter)
        {
            ConvertToCrlf(ref data);

            List<List<string>> sheet = new List<List<string>>();
            List<string> row = new List<string>();
            StringBuilder cell = new StringBuilder();

            bool inQuotes = false;
            int index = 0;

            ReadOnlySpan<char> delimiterSpan = delimiter.ToChar().ToString().AsSpan();
            ReadOnlySpan<char> crlfSpan = "\r\n".AsSpan();
            ReadOnlySpan<char> quoteSpan = "\"".AsSpan();
            ReadOnlySpan<char> doubleQuoteSpan = "\"\"".AsSpan();

            while (index < data.Length)
            {
                int length = (index > data.Length - 2) ? 1 : 2;
                ReadOnlySpan<char> span = data.AsSpan(index, length);

                if (span.StartsWith(delimiterSpan))
                {
                    if (inQuotes)
                    {
                        cell.Append(delimiter.ToChar());
                    }
                    else
                    {
                        AddCell(row, cell);
                    }

                    index++;
                }
                else if (span.StartsWith(crlfSpan))
                {
                    if (inQuotes)
                    {
                        cell.Append("\r\n");
                    }
                    else
                    {
                        AddCell(row, cell);
                        AddRow(sheet, ref row);
                    }

                    index += 2;
                }
                else if (span.StartsWith(doubleQuoteSpan))
                {
                    cell.Append("\"");
                    index += 2;
                }
                else if (span.StartsWith(quoteSpan))
                {
                    inQuotes = !inQuotes;
                    index++;
                }
                else
                {
                    cell.Append(span[0]);
                    index++;
                }
            }

            if (row.Count > 0 || cell.Length > 0)
            {
                AddCell(row, cell);
                AddRow(sheet, ref row);
            }

            return sheet;
        }

        private static void AddCell(List<string> row, StringBuilder cell)
        {
            row.Add(cell.ToString());
            cell.Length = 0;
        }

        private static void AddRow(List<List<string>> sheet, ref List<string> row)
        {
            sheet.Add(row);
            row = new List<string>();
        }

        private static void ConvertToCrlf(ref string data)
        {
            data = Regex.Replace(data, "\\r\\n|\\r|\\n", "\r\n");
        }
    }
}
