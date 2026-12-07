using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record IdMappingJobOutputSource
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role. Entity Resolution assumes this role to access Amazon Web Services resources on your behalf as part of workflow execution.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The S3 path to which Entity Resolution will write the output table.
    /// </summary>
    [JsonPropertyName("outputS3Path")]
    public required string OutputS3Path
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Customer KMS ARN for encryption at rest. If not provided, system will use an Entity Resolution managed KMS key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KMSArn")]
    public string? KmsArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
