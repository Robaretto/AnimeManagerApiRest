
    namespace AnimeManagerApi.Dtos
    {
        public class AnimeDto
        {
            public int Id { get; set; }                     // Id del anime
            public string Titulo { get; set; } = string.Empty; // Título obligatorio

            // Relación con Studio
            public int StudioId { get; set; }               // Id del estudio (FK)
            public string StudioNombre { get; set; } = string.Empty; // Solo lectura al traer datos

            // Relación con Géneros
            public List<int> GenresIds { get; set; } = new();        // Para POST/PUT (IDs de géneros)
            public List<string> Genres { get; set; } = new();        // Para GET (nombres de géneros)

          // 🔹 Nueva propiedad
            public string Imagen { get; set; } = string.Empty;
    }
    }

