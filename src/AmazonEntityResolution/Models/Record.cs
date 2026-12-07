using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Extensions;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record Record
{
    /// <summary>
    /// The input source ARN of the record.
    /// </summary>
    [JsonPropertyName("inputSourceARN")]
    public required string InputSourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ID of the record.
    /// </summary>
    [JsonPropertyName("uniqueId")]
    public required string UniqueId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The record's attribute map.
    /// </summary>
    [JsonPropertyName("recordAttributeMap")]
    public required IReadOnlyDictionary<string, string> RecordAttributeMap
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Record? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InputSourceArn.ValueEquals(other.InputSourceArn)
            && UniqueId.ValueEquals(other.UniqueId)
            && RecordAttributeMap.ValueEquals(other.RecordAttributeMap)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InputSourceArn);
        hash.AddValue(UniqueId);
        hash.AddValue(RecordAttributeMap);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
