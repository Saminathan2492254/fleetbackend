

 using System.Text.Json.Serialization; // Required for these attributes
namespace ScheduleService.DTOs
{
    public class MasterDataResponse
    {
        [JsonPropertyName("Type")]
        public string Type { get; set; }

        [JsonPropertyName("FreqDays")]
        public int FreqDays { get; set; }

        [JsonPropertyName("FreqKm")]
        public int FreqKm { get; set; }

        [JsonPropertyName("NameOfService")]
        public string NameOfService { get; set; }
    }
}