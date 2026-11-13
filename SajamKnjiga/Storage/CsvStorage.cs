
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.VisualBasic.FileIO;

namespace SajamKnjiga.Storage
{
    public static class CsvStorage
    {
        private static string Putanja(string nazivFajla)
        {
            string folder = "Data";

            Directory.CreateDirectory(folder);

            return folder
                + Path.DirectorySeparatorChar
                + nazivFajla;
        }

        public static void Sacuvaj(
            string nazivFajla,
            List<string[]> redovi)
        {
            string putanja = Putanja(nazivFajla);

            List<string> linije = new List<string>();

            foreach (string[] red in redovi)
            {
                string linija = string.Join(",",
                    red.Select(Escape));

                linije.Add(linija);
            }

            File.WriteAllLines(
                putanja, linije, Encoding.UTF8);
        }

        private static string Escape(string vrednost)
        {
            vrednost ??= "";

            return "\"" +
                vrednost.Replace("\"", "\"\"") +
                "\"";
        }

        public static List<string[]> Ucitaj(
            string nazivFajla)
        {
            string putanja = Putanja(nazivFajla);

            List<string[]> redovi = new List<string[]>();

            if (!File.Exists(putanja))
            {
                return redovi;
            }

            using TextFieldParser parser =
                new TextFieldParser(putanja, Encoding.UTF8);

            parser.TextFieldType = FieldType.Delimited;
            parser.SetDelimiters(",");
            parser.HasFieldsEnclosedInQuotes = true;

            while (!parser.EndOfData)
            {
                string[]? polja = parser.ReadFields();

                if (polja != null)
                {
                    redovi.Add(polja);
                }
            }

            return redovi;
        }
    }
}

