using System.Text.Json.Serialization;

namespace FoodyAPITests.DTO
{
    public class FoodDTO
    {
        [JsonPropertyName("foodId")]
        public string FoodId { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("url")]
        public string Url { get; set; }
    }
}