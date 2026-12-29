namespace StayholmAirbnb.Constants
{
    public static class HouseOptions
    {
        public static readonly List<string> Districts = new()
        {
            "Gamla Stan", "Södermalm", "Östermalm", "Norrmalm",
            "Vasastan", "Kungsholmen", "Djurgården", "Hammarby Sjöstad"
        };

        public static readonly List<string> Amenities = new()
        {
            "Wifi", "Mutfak", "Çamaşır makinesi", "Bulaşık makinesi", "Sauna",
            "Balkon", "Asansör", "Çalışma alanı", "Evcil hayvan kabul",
            "Ücretsiz otopark", "Deniz manzarası", "Şömine"
        };
    }
}