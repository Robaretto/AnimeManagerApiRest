namespace AnimeManagerApi.Models
{
    public class Genre
    {
        public int Id { get; set; }          // Clave primaria
        public string Nombre { get; set; } = string.Empty;   // Nombre del género (Ej: Acción, Romance)

        // Relación M:N → un género puede estar en muchos animes
        public List<Anime> Animes { get; set; } = new();
    }
}