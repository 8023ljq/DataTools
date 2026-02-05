using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DataTools.WinForms.Models
{
    public class PcasDto
    {
        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("children")]
        public List<PcasDto> Children { get; set; }
    }
}
