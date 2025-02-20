using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using proyecto.Models; 

namespace proyecto.Services
{
    public interface IAuthService
    {
        Task<bool> Login(string usuario, string password); // Cambiado a Task para manejar operaciones asíncronas
        Task Logout(); 
        string GetRol(); // obtener el rol del usuario autenticado
    }

    public class AuthService : IAuthService
    {
        private readonly IUsuariosRepository _usuarioRepository;
        private readonly IHttpContextAccessor _contextAccessor;

        public AuthService(IUsuariosRepository usuarioRepository, IHttpContextAccessor contextAccessor)
        {
            _usuarioRepository = usuarioRepository;
            _contextAccessor = contextAccessor;
        }

        public async Task<bool> Login(string username, string password)
        {
            var user = _usuarioRepository.ObtenerUsuario(username, password);

            if (user != null)
            {
                string userId = user.Id.ToString();
                string rol = user.Rol.ToString();
                var claims = new List<Claim>
                {
                    //LOS CLAIMS guardan STRINGS 
                    new Claim("UserId", userId ),
                    new Claim(ClaimTypes.NameIdentifier, username),
                    new Claim(ClaimTypes.Role, rol),
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                await _contextAccessor.HttpContext!.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    claimsPrincipal);

                return true;
            }

            return false;
        }

        public async Task Logout()
        {
            // Cerrar sesión (eliminar la cookie)
            await _contextAccessor.HttpContext!.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }

        public string GetRol()
        {
            // Obtener el rol del usuario autenticado desde los claims
            var rolClaim = _contextAccessor.HttpContext!.User.FindFirst(ClaimTypes.Role)?.Value;
            return rolClaim ?? string.Empty;
        }
    }
}