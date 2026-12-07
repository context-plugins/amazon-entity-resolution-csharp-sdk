using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record IdMappingJobMetrics
{
    /// <summary>
    /// The total number of records that were input for processing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputRecords")]
    public int? InputRecords { get; init; }

    /// <summary>
    /// The total number of records that were processed.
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
    /// The number of records processed that were marked for deletion in the input file using the DELETE schema mapping field. These are the records to be removed from the ID mapping table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteRecordsProcessed")]
    public int? DeleteRecordsProcessed { get; init; }

    /// <summary>
    /// The total number of records that were mapped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalMappedRecords")]
    public int? TotalMappedRecords { get; init; }

    /// <summary>
    /// The total number of mapped source records.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalMappedSourceRecords")]
    public int? TotalMappedSourceRecords { get; init; }

    /// <summary>
    /// The total number of distinct mapped target records.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalMappedTargetRecords")]
    public int? TotalMappedTargetRecords { get; init; }

    /// <summary>
    /// The number of de-duplicated processed records across all runs, excluding deletion-related records. Duplicates are determined by the field marked as UNIQUE_ID in your schema mapping. Records sharing the same value in this field are considered duplicates. For example, if you specified "customer_id" as a UNIQUE_ID field and had three records with the same customer_id value, they would count as one unique record in this metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uniqueRecordsLoaded")]
    public int? UniqueRecordsLoaded { get; init; }

    /// <summary>
    /// The number of new mapped records.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("newMappedRecords")]
    public int? NewMappedRecords { get; init; }

    /// <summary>
    /// The number of new source records mapped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("newMappedSourceRecords")]
    public int? NewMappedSourceRecords { get; init; }

    /// <summary>
    /// The number of new mapped target records.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("newMappedTargetRecords")]
    public int? NewMappedTargetRecords { get; init; }

    /// <summary>
    /// The number of new unique records processed in the current job run, after removing duplicates. This metric excludes deletion-related records. Duplicates are determined by the field marked as UNIQUE_ID in your schema mapping. Records sharing the same value in this field are considered duplicates. For example, if your current run processes five new records with the same UNIQUE_ID value, they would count as one new unique record in this metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("newUniqueRecordsLoaded")]
    public int? NewUniqueRecordsLoaded { get; init; }

    /// <summary>
    /// The number of mapped records removed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mappedRecordsRemoved")]
    public int? MappedRecordsRemoved { get; init; }

    /// <summary>
    /// The number of source records removed due to ID mapping.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mappedSourceRecordsRemoved")]
    public int? MappedSourceRecordsRemoved { get; init; }

    /// <summary>
    /// The number of mapped target records removed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mappedTargetRecordsRemoved")]
    public int? MappedTargetRecordsRemoved { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
