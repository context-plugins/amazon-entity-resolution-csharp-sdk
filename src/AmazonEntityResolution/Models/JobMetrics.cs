using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record JobMetrics
{
    /// <summary>
    /// The total number of input records.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputRecords")]
    public int? InputRecords { get; init; }

    /// <summary>
    /// The total number of records processed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalRecordsProcessed")]
    public int? TotalRecordsProcessed { get; init; }

    /// <summary>
    /// The total number of records that did not get processed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordsNotProcessed")]
    public int? RecordsNotProcessed { get; init; }

    /// <summary>
    /// The number of records processed that were marked for deletion (DELETE = True) in the input file. This metric tracks records flagged for removal during the job execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteRecordsProcessed")]
    public int? DeleteRecordsProcessed { get; init; }

    /// <summary>
    /// The total number of matchIDs generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchIDs")]
    public int? MatchIDs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
