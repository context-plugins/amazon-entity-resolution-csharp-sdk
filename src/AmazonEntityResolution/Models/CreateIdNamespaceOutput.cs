using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Extensions;
using AmazonEntityResolution.Core.Models;
using AmazonEntityResolution.Models.Enums;

namespace AmazonEntityResolution.Models;

public record CreateIdNamespaceOutput
{
    /// <summary>
    /// The name of the ID namespace.
    /// </summary>
    [JsonPropertyName("idNamespaceName")]
    public required string IdNamespaceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the ID namespace.
    /// </summary>
    [JsonPropertyName("idNamespaceArn")]
    public required string IdNamespaceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the ID namespace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// A list of InputSource objects, which have the fields InputSourceARN and SchemaName.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputSourceConfig")]
    public IReadOnlyList<IdNamespaceInputSource>? InputSourceConfig { get; init; }

    /// <summary>
    /// Determines the properties of IdMappingWorkflow where this IdNamespace can be used as a Source or a Target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idMappingWorkflowProperties")]
    public IReadOnlyList<IdNamespaceIdMappingWorkflowProperties>? IdMappingWorkflowProperties { get; init; }

    /// <summary>
    /// The type of ID namespace. There are two types: SOURCE and TARGET. The SOURCE contains configurations for sourceId data that will be processed in an ID mapping workflow. The TARGET contains a configuration of targetId to which all sourceIds will resolve to.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeAwsEntityResolutionIdnamespacesApi Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role. Entity Resolution assumes this role to access the resources defined in inputSourceConfig on your behalf as part of the workflow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The timestamp of when the ID namespace was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp of when the ID namespace was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required string UpdatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tags used to organize, track, or control access for this resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateIdNamespaceOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IdNamespaceName.ValueEquals(other.IdNamespaceName)
            && IdNamespaceArn.ValueEquals(other.IdNamespaceArn)
            && Description.ValueEquals(other.Description)
            && InputSourceConfig.ValueEquals(other.InputSourceConfig)
            && IdMappingWorkflowProperties.ValueEquals(other.IdMappingWorkflowProperties)
            && Type.ValueEquals(other.Type)
            && RoleArn.ValueEquals(other.RoleArn)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IdNamespaceName);
        hash.AddValue(IdNamespaceArn);
        hash.AddValue(Description);
        hash.AddValue(InputSourceConfig);
        hash.AddValue(IdMappingWorkflowProperties);
        hash.AddValue(Type);
        hash.AddValue(RoleArn);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
