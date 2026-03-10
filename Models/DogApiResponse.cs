using System.Text.Json.Serialization;

namespace DogExplorer.Models
{
    public class DogApiResponse<T>
    {
        [JsonPropertyName("message")]
        public T Message { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;
    }
}