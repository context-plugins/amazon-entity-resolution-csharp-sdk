using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Extensions;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record CreateSchemaMappingOutput
{
    /// <summary>
    /// The name of the schema.
    /// </summary>
    [JsonPropertyName("schemaName")]
    public required string SchemaName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN (Amazon Resource Name) that Entity Resolution generated for the SchemaMapping.
    /// </summary>
    [JsonPropertyName("schemaArn")]
    public required string SchemaArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the schema.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of MappedInputFields. Each MappedInputField corresponds to a column the source data table, and contains column name plus additional information that Entity Resolution uses for matching.
    /// </summary>
    [JsonPropertyName("mappedInputFields")]
    public required IReadOnlyList<SchemaInputAttribute> MappedInputFields
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateSchemaMappingOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SchemaName.ValueEquals(other.SchemaName)
            && SchemaArn.ValueEquals(other.SchemaArn)
            && Description.ValueEquals(other.Description)
            && MappedInputFields.ValueEquals(other.MappedInputFields)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SchemaName);
        hash.AddValue(SchemaArn);
        hash.AddValue(Description);
        hash.AddValue(MappedInputFields);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
