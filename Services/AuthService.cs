using FrontEnd_RyD_BodegaPro.DTO;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.IdentityModel.Tokens.Jwt;
using System.Runtime.CompilerServices;

namespace FrontEnd_RyD_BodegaPro.Services
{
    public class AuthService
    {
        private readonly ProtectedBrowserStorage _localStorage;
        private readonly HttpClient _httpClient;
        private string? _token;

        public AuthService(ProtectedBrowserStorage localStorage, HttpClient httpClient)
        {
            _localStorage = localStorage;
            _httpClient = httpClient;
        }

        //enviar datos a endpoint
        public async Task<string> Login(UserDTO userDTO)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Auth/login", userDTO);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<string>();
                return result;
            }
            else
            {
                return null;
            }
        }

        //metodo guardar token en el navegador
        public async Task SetToken(string token)
        {
            _token = token;
            await _localStorage.SetAsync("token", token);
        }

        //obtener token del navegador
        public async Task<string> GetToken()
        {
            var localStorageResult = await _localStorage.GetAsync<string>("token");

            if (string.IsNullOrEmpty(_token))
            {
                if (!localStorageResult.Success || string.IsNullOrEmpty(localStorageResult.Value))
                {
                    _token = null;
                    return null;
                }
              _token = localStorageResult.Value;
            }
            return _token;
        }

        //verificar si el usuario esta autenticado
        public async Task<bool> IsAuthenticated()
        {
            var token = await GetToken();
            return !string.IsNullOrEmpty(token) && !IsTokenExpired(token);
        }

        //verificar si el token ha expirado
        public bool IsTokenExpired(string token) 
        {
            var jwtToken = new JwtSecurityToken(token);
            return jwtToken.ValidTo < DateTime.UtcNow;
        }

        //cerras sesion
        public async Task Logout()
        {
            _token = null;
            await _localStorage.DeleteAsync("token");
        }
    }
}