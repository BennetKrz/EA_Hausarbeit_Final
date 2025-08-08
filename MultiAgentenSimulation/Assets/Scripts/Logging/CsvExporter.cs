namespace Logging
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    public class CsvExporter
    {
        private static readonly CultureInfo GermanCulture = new CultureInfo("de-DE");

        public static void WriteEpochData(string filePath, List<EpochData> data)
        {
            using (var writer = new StreamWriter(filePath, false))
            {
                writer.WriteLine(
                    "Epoche;Überlebende;Reproduktionen;Verhungert (%);Getötet (%);TTL (%);Dauer (s);Wiederholungen");

                foreach (var epoch in data)
                {
                    writer.WriteLine(string.Join(";",
                        epoch.Epoche,
                        epoch.AnzahlUeberlebende,
                        epoch.AnzahlReproduktionen,
                        epoch.ProzentVerhungert.ToString("F2", GermanCulture),
                        epoch.ProzentGetoetet.ToString("F2", GermanCulture),
                        epoch.ProzentTTL.ToString("F2", GermanCulture),
                        epoch.DauerEpoche.ToString("F2", GermanCulture),
                        epoch.Wiederholungen
                    ));
                }
            }
        }
    }
}