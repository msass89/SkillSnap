using System.Net.Http.Json;
using SkillSnap.Shared;
using Microsoft.AspNetCore.Components.Authorization;
using Blazored.LocalStorage;
using System.Text.Json;
using System.Net.Http.Headers;
using System.Text;

namespace SkillSnap.Client.Services 
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _options;
        private readonly AuthenticationStateProvider _authStateProvider; 
        private readonly ILocalStorageService _localStorage;

        public AuthService(HttpClient httpClient, AuthenticationStateProvider authStateProvider, ILocalStorageService localStorage)
        {
            _httpClient = httpClient;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            _authStateProvider = authStateProvider; 
            _localStorage = localStorage;
        }

        
        public async Task<bool> RegisterAsync(RegisterRequestDto registerRequest)
        {
            try
            {
                HttpResponseMessage response = await _httpClient.PostAsJsonAsync(
                    "http://localhost:5029/server/user/register",
                    registerRequest
                );

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error: {response.StatusCode} - {error}");
                    return false;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Exception accured: {e.Message}");
                return false;
            }
        }

        public async Task<TokenResponseDto> LoginAsync(LoginRequestDto loginRequest)
        {
            try
            {
                // send the request to the login endpoint and deserialize the response
                var content = JsonSerializer.Serialize(loginRequest);
                var bodyContent = new StringContent(content, Encoding.UTF8, "application/json");
                var authResult = await _httpClient.PostAsync("http://localhost:5029/server/auth/login", bodyContent);
                
                var authContent = await authResult.Content.ReadAsStringAsync();
                
                var result = JsonSerializer.Deserialize<TokenResponseDto>(authContent, _options);
                
                //if it is not successful, return that response containing the error message
                if (!authResult.IsSuccessStatusCode)
                    return new TokenResponseDto { IsAuthSuccessful = false, ErrorMessage = "Login was not successful" };
                
                Console.WriteLine("Token result: " + result.Token);

                // otherwise set the token in the local storage
                await _localStorage.SetItemAsync("authToken", result.Token);
                await _localStorage.SetItemAsync("refreshToken", result.RefreshToken);

                ((AuthStateProvider)_authStateProvider).NotifyUserAuthentication(result.Token);
                
                // add the token as a default authorization header for the HttpClient and return the successful result
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", result.Token);
                
                return new TokenResponseDto { IsAuthSuccessful = true };
            }
            catch (Exception e)
            {                
                return new TokenResponseDto { IsAuthSuccessful = false, ErrorMessage = e.Message };
            }
        }

        public async Task LogoutAsync()
        {
            // remove the token from the local storage and from the default authorization header
            await _localStorage.RemoveItemAsync("authToken");
            await _localStorage.RemoveItemAsync("refreshToken");
            ((AuthStateProvider)_authStateProvider).NotifyUserLogout();
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }

        public async Task<string> RefreshToken()
        {
            // fetching the tokens from the storage and placing them in the tokenDto variable
            var token = await _localStorage.GetItemAsync<string>("authToken");
            var refreshToken = await _localStorage.GetItemAsync<string>("refreshToken");

            var tokenDto = JsonSerializer.Serialize(new RefreshTokenDto { Token = token, RefreshToken = refreshToken });
            var bodyContent = new StringContent(tokenDto, Encoding.UTF8, "application/json");

            //send the request and deserialize the response from the API
            var refreshResult = await _httpClient.PostAsync("http://localhost:5029/server/token/refresh", bodyContent);
            var refreshContent = await refreshResult.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<TokenResponseDto>(refreshContent, _options);

            if (!refreshResult.IsSuccessStatusCode)
                throw new ApplicationException("Something went wrong during the refresh token action");

            // If successful, store the new tokens in the storage
            await _localStorage.SetItemAsync("authToken", result.Token);
            await _localStorage.SetItemAsync("refreshToken", result.RefreshToken);
            
            // set the Authorization header for the Client with a new access token
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", result.Token);

            return result.Token;
        }

    }
}
