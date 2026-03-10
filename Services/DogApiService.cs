using System.Net.Http.Json;
using DogExplorer.Models;

namespace DogExplorer.Services
{
    public class DogApiService
    {
        private static readonly HttpClient httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://dog.ceo/api/")
        };

        public async Task<string> GetRandomImageAsync()
        {
            var result = await httpClient.GetFromJsonAsync<DogApiResponse<string>>("breeds/image/random");

            if (result == null || result.Status != "success" || string.IsNullOrWhiteSpace(result.Message))
                return string.Empty;

            return result.Message;
        }

        public async Task<List<BreedItem>> GetBreedsAsync()
        {
            var result = await httpClient.GetFromJsonAsync<DogApiResponse<Dictionary<string, List<string>>>>("breeds/list/all");

            var breeds = new List<BreedItem>();

            if (result == null || result.Status != "success" || result.Message == null)
                return breeds;

            foreach (var item in result.Message)
            {
                string breed = item.Key;
                List<string> subBreeds = item.Value;

                if (subBreeds == null || subBreeds.Count == 0)
                {
                    breeds.Add(new BreedItem
                    {
                        Breed = breed,
                        SubBreed = string.Empty
                    });
                }
                else
                {
                    foreach (var subBreed in subBreeds)
                    {
                        breeds.Add(new BreedItem
                        {
                            Breed = breed,
                            SubBreed = subBreed
                        });
                    }
                }
            }

            return breeds
                .OrderBy(b => b.DisplayName)
                .ToList();
        }

        public async Task<List<string>> GetBreedImagesAsync(string breed, string subBreed = "", int count = 6)
        {
            string endpoint;

            if (string.IsNullOrWhiteSpace(subBreed))
                endpoint = $"breed/{breed}/images/random/{count}";
            else
                endpoint = $"breed/{breed}/{subBreed}/images/random/{count}";

            var result = await httpClient.GetFromJsonAsync<DogApiResponse<List<string>>>(endpoint);

            if (result == null || result.Status != "success" || result.Message == null)
                return new List<string>();

            return result.Message;
        }
    }
}
