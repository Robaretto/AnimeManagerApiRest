namespace AnimeManager.Models
{
    public class AnimeDto
    {
        // 🔹 Identificador único del anime
        public int Id { get; set; }

        // 🔹 Título del anime (ej: "Naruto", "Bleach")
        public string Titulo { get; set; } = string.Empty;

        // =============================
        // 🔹 Relación con Estudio
        // =============================
        public int StudioId { get; set; }                // Id del estudio (FK en la DB)
        public string StudioNombre { get; set; } = string.Empty; // Nombre del estudio (para mostrar en UI)

        // =============================
        // 🔹 Relación con Géneros
        // =============================
        public List<int> GenresIds { get; set; } = new();     // Ids de géneros (FKs en la DB)
        public List<string> Genres { get; set; } = new();     // Nombres de géneros (para mostrar en UI)

        // =============================
        // 🔹 Imagen asociada
        // =============================
        public string Imagen { get; set; } = string.Empty; // Ruta/archivo/URL de la imagen
    }
}