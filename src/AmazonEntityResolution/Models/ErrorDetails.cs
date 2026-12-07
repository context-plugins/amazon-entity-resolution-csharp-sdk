using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record ErrorDetails
{
    /// <summary>
    /// The error message from the job, if there is one.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
