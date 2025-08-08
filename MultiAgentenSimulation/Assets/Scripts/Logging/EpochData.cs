namespace Logging
{
    public record EpochData
    {
        public int Epoche;
        public int AnzahlUeberlebende;
        public int AnzahlReproduktionen;
        public double ProzentVerhungert;
        public double ProzentGetoetet;
        public double ProzentTTL;
        public double DauerEpoche;
        public int Wiederholungen;
        
        public EpochData(int epoche, int anzahlUeberlebende, int anzahlReproduktionen, double prozentVerhungert, double prozentGetoetet, double prozentTTL, double dauerEpoche, int wiederholungen)
        {
            Epoche = epoche;
            AnzahlUeberlebende = anzahlUeberlebende;
            AnzahlReproduktionen = anzahlReproduktionen;
            ProzentVerhungert = prozentVerhungert;
            ProzentGetoetet = prozentGetoetet;
            ProzentTTL = prozentTTL;
            DauerEpoche = dauerEpoche;
            Wiederholungen = wiederholungen;
        }
    }
    
}