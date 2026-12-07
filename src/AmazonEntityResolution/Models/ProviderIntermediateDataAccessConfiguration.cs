using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Extensions;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record ProviderIntermediateDataAccessConfiguration
{
    /// <summary>
    /// The Amazon Web Services account that provider can use to read or write data into the customer's intermediate S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsAccountIds")]
    public IReadOnlyList<string>? AwsAccountIds { get; init; }

    /// <summary>
    /// The S3 bucket actions that the provider requires permission for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requiredBucketActions")]
    public IReadOnlyList<string>? RequiredBucketActions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProviderIntermediateDataAccessConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AwsAccountIds.ValueEquals(other.AwsAccountIds)
            && RequiredBucketActions.ValueEquals(other.RequiredBucketActions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AwsAccountIds);
        hash.AddValue(RequiredBucketActions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
