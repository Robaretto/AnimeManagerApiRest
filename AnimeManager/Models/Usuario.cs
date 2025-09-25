namespace AnimeManager.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Imagen { get; set; } = "default.jpg";

        // 🔹 Rol del usuario (Usuario o Admin)
        public string Rol { get; set; } = "Usuario";

        // 🔹 Helper opcional
        public bool EsAdmin => Rol == "Admin";
    }
}