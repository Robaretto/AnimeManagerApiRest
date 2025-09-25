🎬 AnimeManager - Proyecto .NET MAUI Blazor Hybrid + API REST

Este proyecto fue creado como parte de una práctica educativa para aprender a desarrollar aplicaciones multiplataforma con .NET MAUI Blazor Hybrid, consumiendo una API REST en ASP.NET Core con autenticación JWT e integración de roles (Admin / Usuario).

El objetivo es construir una aplicación que permita gestionar una colección de animes con seguridad y diferenciación de permisos entre usuarios.

🧠 ¿Qué hace la aplicación?

Muestra una galería de animes en formato de cards con imagen, título, estudio y géneros.

Diferencia roles de usuario:
Si no estas logueado muestra la lista de animes y abajo te solicita registrarte e iniciar sesion para otras funciones.

👤 Usuario común: puede visualizar la lista de animes y usar el botón Play.

🔑 Administrador: además puede realizar ABM (Alta, Baja, Modificación) de animes desde la misma app.

Las imágenes de los animes se cargan desde URLs externas (ej: Cloudinary).

El menú principal cambia dinámicamente según si el usuario está logueado y qué rol posee.

Soporta detalle de anime individual con imagen y datos completos.

🔗 API REST

El backend está implementado con ASP.NET Core Web API y utiliza:

Entity Framework Core con migraciones y SQL Server.

Entidades: Anime, Studio, Genre, ApplicationUser.

DTOs para separar la capa de datos de la capa de exposición.

Autenticación con JWT.

Controladores:

AuthController → Registro e inicio de sesión.

AnimesController → CRUD de animes.

StudiosController → CRUD de estudios.

GenresController → CRUD de géneros.

🛠️ ¿Cómo funciona el login?

El login consume la API (/api/auth/login) con email y password.

Si las credenciales son correctas, la API devuelve un token JWT con datos del usuario (email, nombre, rol).

Ese token se guarda en memoria y se envía en cada request como Authorization: Bearer <token>.

Al iniciar sesión:

El Admin accede a /animelist con funciones de gestión.

El Usuario común también accede a /animelist, pero solo puede ver y usar el botón Play.

En el menú aparece el saludo y la opción Cerrar sesión.

📂 Estructura principal

AnimeManager (frontend Blazor Hybrid)

Pages/AnimeList.razor → Listado y ABM de animes.

Pages/AnimeDetalle.razor → Detalle individual de anime.

Pages/Login.razor → Inicio de sesión.

Services/AnimeService.cs → CRUD de animes vía API.

Services/AuthService.cs → Manejo de login y tokens.

AnimeManagerApi (backend ASP.NET Core)

Controllers/ → Auth, Animes, Studios, Genres.

Models/ → Entidades (Anime, Studio, Genre, ApplicationUser).

Dtos/ → DTOs para exponer datos a Blazor.

Data/AppDbContext.cs → Configuración de EF Core.