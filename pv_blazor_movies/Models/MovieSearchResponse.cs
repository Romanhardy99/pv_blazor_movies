using System.Text.Json.Serialization;

namespace pv_blazor_movies.Models
{
    public class MovieSearchResponse
    {
        public List<Movie> Search { get; set; } = new();

        [JsonPropertyName("totalResults")]
        public string TotalResults { get; set; } = "0";
    }
}
