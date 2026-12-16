using System.Text.Json.Serialization;

namespace KycAggregation.Api.Models;

public class ApiError
{
    public ApiError(string error)
    {
        Error = error;
    }

    [JsonPropertyName("error")]
    public string Error { get; }
}
