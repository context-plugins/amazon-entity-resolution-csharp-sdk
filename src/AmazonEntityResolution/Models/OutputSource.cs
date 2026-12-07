using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Extensions;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record OutputSource
{
    /// <summary>
    /// Customer KMS ARN for encryption at rest. If not provided, system will use an Entity Resolution managed KMS key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KMSArn")]
    public string? KmsArn { get; init; }

    /// <summary>
    /// The S3 path to which Entity Resolution will write the output table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputS3Path")]
    public string? OutputS3Path { get; init; }

    /// <summary>
    /// A list of OutputAttribute objects, each of which have the fields Name and Hashed. Each of these objects selects a column to be included in the output table, and whether the values of the column should be hashed.
    /// </summary>
    [JsonPropertyName("output")]
    public required IReadOnlyList<OutputAttribute> Output
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Normalizes the attributes defined in the schema in the input data. For example, if an attribute has an AttributeType of PHONE_NUMBER, and the data in the input table is in a format of 1234567890, Entity Resolution will normalize this field in the output to (123)-456-7890.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applyNormalization")]
    public bool? ApplyNormalization { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customerProfilesIntegrationConfig")]
    public CustomerProfilesIntegrationConfig? CustomerProfilesIntegrationConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OutputSource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KmsArn.ValueEquals(other.KmsArn)
            && OutputS3Path.ValueEquals(other.OutputS3Path)
            && Output.ValueEquals(other.Output)
            && ApplyNormalization.ValueEquals(other.ApplyNormalization)
            && CustomerProfilesIntegrationConfig.ValueEquals(other.CustomerProfilesIntegrationConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KmsArn);
        hash.AddValue(OutputS3Path);
        hash.AddValue(Output);
        hash.AddValue(ApplyNormalization);
        hash.AddValue(CustomerProfilesIntegrationConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
