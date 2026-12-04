using System.Globalization;
using System.Text;
using FestivalOperationSystem.Models;

namespace FestivalOperationSystem.Services
{
    /// <summary>
    /// Turns a list of people into a CSV file that Excel can open (extension feature: export to CSV).
    /// CSV = comma-separated values: one line per person, one comma between columns.
    /// </summary>
    public static class CsvExporter
    {
        /// <summary>First line of the file: the column names.</summary>
        private const string HeaderLine = "PersonID,Name,Role,Telephone,Email,Details,EstimatedCost";

        /// <summary>Builds the whole CSV text for the given people.</summary>
        public static string BuildCsv(IEnumerable<Person> people)
        {
            StringBuilder csv = new StringBuilder();
            csv.AppendLine(HeaderLine);
            foreach (Person person in people)
            {
                // Polymorphism again: GetRoleDetails() and EstimateCost() give the right values for each role.
                // The cost uses InvariantCulture so it is always written as 1234.50, never 1234,50.
                string[] fields =
                {
                    person.PersonId.ToString(CultureInfo.InvariantCulture),
                    person.Name,
                    person.Role.ToString(),
                    person.Telephone,
                    person.Email,
                    person.GetRoleDetails(),
                    person.EstimateCost().ToString("0.00", CultureInfo.InvariantCulture)
                };
                csv.AppendLine(string.Join(",", fields.Select(EscapeField)));
            }
            return csv.ToString();
        }

        /// <summary>Writes the CSV file. A file that already exists at the path is replaced.</summary>
        public static void WriteFile(string filePath, IEnumerable<Person> people)
        {
            // UTF-8 with a byte order mark (BOM): Excel needs the BOM to show Vietnamese names such as
            // "Trương Vĩnh Ký" correctly instead of garbled characters.
            File.WriteAllText(filePath, BuildCsv(people), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }

        /// <summary>Makes one value safe to put between commas.</summary>
        private static string EscapeField(string value)
        {
            // CSV injection protection (OWASP): Excel treats a cell that starts with = + - or @ as a formula.
            // A leading apostrophe makes Excel show it as plain text, e.g. a phone number "+44 7700 900123".
            if (value.Length > 0 && "=+-@".Contains(value[0]))
            {
                value = "'" + value;
            }

            // A value containing a comma, a quote or a line break must be wrapped in double quotes,
            // and any quote inside it is doubled: Tom "TJ" Baker -> "Tom ""TJ"" Baker".
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            {
                value = "\"" + value.Replace("\"", "\"\"") + "\"";
            }
            return value;
        }
    }
}
