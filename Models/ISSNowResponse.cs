using System.Text.Json.Serialization;

namespace ISSTracking.Models;
public record IssPosition(
    [property: JsonPropertyName("latitude")] string Latitude,
    [property: JsonPropertyName("longitude")] string Longitude
);

public record IssNowResponse(
    [property: JsonPropertyName("message")] string Message,
    [property: JsonPropertyName("iss_position")] IssPosition IssPosition,
    [property: JsonPropertyName("timestamp")] long Timestamp
);