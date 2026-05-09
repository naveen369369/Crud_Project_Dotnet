using System.Net.Http.Json;
using User.DTOs;
using User.Interfaces;

namespace User.Services
{
    public class DetailService : IDetailService
    {
        private readonly HttpClient _http;

        public DetailService(HttpClient http)
        {
            _http = http;
        }

        public async Task<DetailsDto> AddDetails(DetailsDto details)
        {
            var response = await _http.PostAsJsonAsync("api/details",details);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<DetailsDto>();

                return result ?? new DetailsDto();
            }

            return new DetailsDto();
        }
    }
}