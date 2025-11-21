using Azure.Core;
using HoangThach.AccountShared.Services;
using Microsoft.AspNetCore.Components;
using SoGiaoCa.Application.Interfaces.Services;
using SoGiaoCa.Domain.Entities;
using System.Net.Http;
using System.Net.Http.Headers;

namespace SoGiaoCa.Application.Services
{
    public class SharedService : ISharedService
    {
        [Inject] private IAuthService _authService { get; set; }

        [Inject] private NavigationManager _navigationManager { get; set; }
     
     
       

        public string accessToken = "";
        private readonly HttpClient _http;
        public SharedService(HttpClient http, IAuthService auth, IAuthService authService, NavigationManager navigationManager)
        {
            _http = http;
            _authService = authService;
            _navigationManager = navigationManager;
        }

        private async Task AddBearerTokenAsync()
        {
            accessToken= await _authService.CheckTokenAndRefresh(_navigationManager.BaseUri);
           
        }

        public async Task<List<Person?>> GetPersonAsync()
        {
            await AddBearerTokenAsync();
            if (string.IsNullOrEmpty(accessToken)) return null;

            var request = new HttpRequestMessage(HttpMethod.Get, $"api/Person");
     
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _http.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var userResponses = await response.Content.ReadFromJsonAsync<List<Person>?>();
                return  userResponses?.ToList();
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Lỗi: {response.StatusCode}, Nội dung: {error}");
                return null;
            }

        }
        public async Task<T?> GetAsync<T>(string url)
        {
            await AddBearerTokenAsync();
            return await _http.GetFromJsonAsync<T>(url);
        }

        public async Task<T?> PostAsync<T>(string url, object data)
        {
            await AddBearerTokenAsync();
            var res = await _http.PostAsJsonAsync(url, data);

            return await res.Content.ReadFromJsonAsync<T>();
        }

        public async Task<T?> PutAsync<T>(string url, object data)
        {
            await AddBearerTokenAsync();
            var res = await _http.PutAsJsonAsync(url, data);

            return await res.Content.ReadFromJsonAsync<T>();
        }

        public async Task<bool> DeleteAsync(string url)
        {
            await AddBearerTokenAsync();
            var res = await _http.DeleteAsync(url);
            return res.IsSuccessStatusCode;
        }
    }
}
