using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Models;
using AmazonEntityResolution.Models.Enums;

namespace AmazonEntityResolution.Models;

public record MatchingWorkflowSummary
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
    /// The timestamp of when the workflow was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp of when the workflow was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required string UpdatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The method that has been specified for data matching, either using matching provided by Entity Resolution or through a provider service.
    /// </summary>
    [JsonPropertyName("resolutionType")]
    public required ResolutionTypeMatchingWorkflowSummary ResolutionType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
