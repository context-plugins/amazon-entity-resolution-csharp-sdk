using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Extensions;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record CreateMatchingWorkflowOutput
{
    /// <summary>
    /// The name of the workflow.
    /// </summary>
    [JsonPropertyName("workflowName")]
    public required string WorkflowName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN (Amazon Resource Name) that Entity Resolution generated for the MatchingWorkflow.
    /// </summary>
    [JsonPropertyName("workflowArn")]
    public required string WorkflowArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// A list of InputSource objects, which have the fields InputSourceARN and SchemaName.
    /// </summary>
    [JsonPropertyName("inputSourceConfig")]
    public required IReadOnlyList<InputSource> InputSourceConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of OutputSource objects, each of which contains fields outputS3Path, applyNormalization, KMSArn, and output.
    /// </summary>
    [JsonPropertyName("outputSourceConfig")]
    public required IReadOnlyList<OutputSource> OutputSourceConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("resolutionTechniques")]
    public required ResolutionTechniques ResolutionTechniques
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("incrementalRunConfig")]
    public IncrementalRunConfig? IncrementalRunConfig { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role. Entity Resolution assumes this role to create resources on your behalf as part of workflow execution.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateMatchingWorkflowOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WorkflowName.ValueEquals(other.WorkflowName)
            && WorkflowArn.ValueEquals(other.WorkflowArn)
            && Description.ValueEquals(other.Description)
            && InputSourceConfig.ValueEquals(other.InputSourceConfig)
            && OutputSourceConfig.ValueEquals(other.OutputSourceConfig)
            && ResolutionTechniques.ValueEquals(other.ResolutionTechniques)
            && IncrementalRunConfig.ValueEquals(other.IncrementalRunConfig)
            && RoleArn.ValueEquals(other.RoleArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WorkflowName);
        hash.AddValue(WorkflowArn);
        hash.AddValue(Description);
        hash.AddValue(InputSourceConfig);
        hash.AddValue(OutputSourceConfig);
        hash.AddValue(ResolutionTechniques);
        hash.AddValue(IncrementalRunConfig);
        hash.AddValue(RoleArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
