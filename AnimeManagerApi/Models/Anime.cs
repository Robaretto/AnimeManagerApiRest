using CloudinaryDotNet.Actions;

namespace AnimeManagerApi.Models
{
    public class Anime
    {
        public int Id { get; set; }                // Clave primaria

        public string Titulo { get; set; } = string.Empty;   // Nombre del anime

        // 🔹 Clave foránea al Estudio
        public int StudioId { get; set; }          // FK hacia Studio
        public Studio? Studio { get; set; }        // Relación 1..1 → cada anime tiene un estudio

        // 🔹 Relación muchos a muchos con Géneros
        public ICollection<Genre> Genres { get; set; } = new List<Genre>();

        // 🔹 Imagen asociada
        public string Imagen { get; set; } = string.Empty;
    }
}
