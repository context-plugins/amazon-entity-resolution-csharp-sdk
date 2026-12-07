using System;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Enum;

namespace AmazonEntityResolution.Models.Enums;

/// <summary>
/// The job type for the ID mapping job. If the jobType value is set to INCREMENTAL, only new or changed data is processed since the last job run. This is the default value if the CreateIdMappingWorkflow API is configured with an incrementalRunConfig. If the jobType value is set to BATCH, all data is processed from the input source, regardless of previous job runs. This is the default value if the CreateIdMappingWorkflow API isn't configured with an incrementalRunConfig. If the jobType value is set to DELETE_ONLY, only deletion requests from BatchDeleteUniqueIds are processed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<JobTypeIdmappingworkflowsJobsRequest>))]
public sealed class JobTypeIdmappingworkflowsJobsRequest : OpenStringEnum<JobTypeIdmappingworkflowsJobsRequest>
{
    private JobTypeIdmappingworkflowsJobsRequest(string value) : base(value)
    {
    }

    public static readonly JobTypeIdmappingworkflowsJobsRequest Batch = new("BATCH");

    public static readonly JobTypeIdmappingworkflowsJobsRequest Incremental = new("INCREMENTAL");

    public static readonly JobTypeIdmappingworkflowsJobsRequest DeleteOnly = new("DELETE_ONLY");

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
