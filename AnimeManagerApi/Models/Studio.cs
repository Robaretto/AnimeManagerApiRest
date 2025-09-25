namespace AnimeManagerApi.Models
{
    public class Studio
    {
        public int Id { get; set; }                       // Clave primaria
        public string Nombre { get; set; } = string.Empty; // Nombre del estudio (ej: Pierrot, Toei)

        // Relación 1..* → un estudio tiene muchos animes
        public ICollection<Anime> Animes { get; set; } = new List<Anime>();
    }
}