using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using NewsStore.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace NewsBlazor.Services
{
    public class NewsApiService
    {
        private readonly HttpClient _http;
        private readonly ILocalStorageService _localStorage;
        private readonly AuthenticationStateProvider _authStateProvider;

        public NewsApiService(HttpClient http, ILocalStorageService localStorage, AuthenticationStateProvider authStateProvider)
        {
            _http = http;
            _localStorage = localStorage;
            _authStateProvider = authStateProvider;
        }

        private async Task SetAuthorizationHeader()
        {
            var token = await _localStorage.GetItemAsync<string>("authToken");
            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<bool> RegisterAsync(string username, string password)
        {
            var registerRequest = new { Name = username, Password = password };
            var response = await _http.PostAsJsonAsync("api/auth/register", registerRequest);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> LoginAsync(string username, string password)
        {
            var loginRequest = new { Name = username, Password = password };
            var response = await _http.PostAsJsonAsync("api/auth/login", loginRequest);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadFromJsonAsync<JsonElement>();
                var token = content.GetProperty("token").GetString();
                await _localStorage.SetItemAsync("authToken", token!);
                ((CustomAuthStateProvider)_authStateProvider).NotifyUserAuthentication(token!);
                return true;
            }
            return false;
        }

        public async Task LogoutAsync()
        {
            await _localStorage.RemoveItemAsync("authToken");
            _http.DefaultRequestHeaders.Authorization = null;
            ((CustomAuthStateProvider)_authStateProvider).NotifyUserLogout();
        }

        public async Task<bool> IsLoggedInAsync()
        {
            var token = await _localStorage.GetItemAsync<string>("authToken");
            return !string.IsNullOrEmpty(token);
        }

        public async Task<List<Article>> GetArticlesAsync()
        {
            return await _http.GetFromJsonAsync<List<Article>>("api/articles") ?? new List<Article>();
        }

        public async Task<Article?> GetArticleAsync(long id)
        {
            return await _http.GetFromJsonAsync<Article>($"api/articles/{id}");
        }

        public async Task<bool> CreateArticleAsync(Article article)
        {
            await SetAuthorizationHeader();
            var response = await _http.PostAsJsonAsync("api/articles", article);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateArticleAsync(Article article)
        {
            await SetAuthorizationHeader();
            var response = await _http.PutAsJsonAsync($"api/articles/{article.ArticleID}", article);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteArticleAsync(long id)
        {
            await SetAuthorizationHeader();
            var response = await _http.DeleteAsync($"api/articles/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
