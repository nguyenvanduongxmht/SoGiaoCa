using SoGiaoCa.Application.DTOs.ViTriCongTac;
using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.Interfaces.Services
{
    public interface ISharedService
    {

        public Task<T?> GetAsync<T>(string url);
        public Task<List<Person?>> GetPersonAsync();
        public Task<T?> PostAsync<T>(string url, object data);
        public Task<bool> DeleteAsync(string url);
        public Task<T?> PutAsync<T>(string url, object data);


    }
}
