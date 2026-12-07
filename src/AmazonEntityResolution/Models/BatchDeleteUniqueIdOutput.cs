using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Extensions;
using AmazonEntityResolution.Core.Models;
using AmazonEntityResolution.Models.Enums;

namespace AmazonEntityResolution.Models;

public record BatchDeleteUniqueIdOutput
{
    /// <summary>
    /// The status of the batch delete unique ID operation.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAwsEntityResolutionOperationsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The errors from deleting multiple unique IDs.
    /// </summary>
    [JsonPropertyName("errors")]
    public required IReadOnlyList<DeleteUniqueIdError> Errors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique IDs that were deleted.
    /// </summary>
    [JsonPropertyName("deleted")]
    public required IReadOnlyList<DeletedUniqueId> Deleted
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique IDs that were disconnected.
    /// </summary>
    [JsonPropertyName("disconnectedUniqueIds")]
    public required IReadOnlyList<string> DisconnectedUniqueIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchDeleteUniqueIdOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && Errors.ValueEquals(other.Errors)
            && Deleted.ValueEquals(other.Deleted)
            && DisconnectedUniqueIds.ValueEquals(other.DisconnectedUniqueIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(Errors);
        hash.AddValue(Deleted);
        hash.AddValue(DisconnectedUniqueIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
