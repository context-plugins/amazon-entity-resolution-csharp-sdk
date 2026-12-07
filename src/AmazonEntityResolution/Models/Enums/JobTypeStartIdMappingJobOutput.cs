using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Enum;

namespace AmazonEntityResolution.Models.Enums;

/// <summary>
/// The job type for the started ID mapping job. A value of INCREMENTAL indicates that only new or changed data was processed since the last job run. This is the default job type if the workflow was created with an incrementalRunConfig. A value of BATCH indicates that all data was processed from the input source, regardless of previous job runs. This is the default job type if the workflow wasn't created with an incrementalRunConfig. A value of DELETE_ONLY indicates that only deletion requests from BatchDeleteUniqueIds were processed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<JobTypeStartIdMappingJobOutput>))]
public sealed class JobTypeStartIdMappingJobOutput : OpenStringEnum<JobTypeStartIdMappingJobOutput>
{
    private JobTypeStartIdMappingJobOutput(string value) : base(value)
    {
    }

    public static readonly JobTypeStartIdMappingJobOutput Batch = new("BATCH");

    public static readonly JobTypeStartIdMappingJobOutput Incremental = new("INCREMENTAL");

    public static readonly JobTypeStartIdMappingJobOutput DeleteOnly = new("DELETE_ONLY");

    public TResult Match<TResult>(Func<TResult> onBatch,
        Func<TResult> onIncremental,
        Func<TResult> onDeleteOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Batch => onBatch(),
            _ when this == Incremental => onIncremental(),
            _ when this == DeleteOnly => onDeleteOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onBatch, Action onIncremental, Action onDeleteOnly, Action<string> otherwise)
    {
        if (this == Batch) onBatch();
        else if (this == Incremental) onIncremental();
        else if (this == DeleteOnly) onDeleteOnly();
        else otherwise(Value);
    }
}
