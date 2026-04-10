using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace mvvm_api_client.Models
{
    public class Joke
    {
        public string category { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("joke")]
        public string? JokeText { get; set; }

        [JsonPropertyName("setup")]
        public string? Setup { get; set; }

        [JsonPropertyName("delivery")]
        public string? Delivery { get; set; }
        public int id { get; set; }
        public bool safe { get; set; }
        public string lang { get; set; }

        public override string ToString()
        {
            return $"{category}: {Type} {JokeText} {Setup} {Delivery} {id} {safe} {lang}";
        }
    }
}
