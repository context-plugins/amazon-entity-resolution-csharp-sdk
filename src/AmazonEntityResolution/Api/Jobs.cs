using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonEntityResolution.Core;
using AmazonEntityResolution.Core.Exceptions;
using AmazonEntityResolution.Core.Models;
using AmazonEntityResolution.Core.Request;
using AmazonEntityResolution.Core.Response;
using AmazonEntityResolution.Errors;
using AmazonEntityResolution.Models;
using AmazonEntityResolution.Requests.Jobs;

namespace AmazonEntityResolution.Api;

public sealed class Jobs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Jobs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Id Mapping Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetIdMappingJobOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetIdMappingJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the status, metrics, and errors (if there are any) that are associated with a job.
    /// </remarks>
    public Task<GetIdMappingJobOutput> GetIdMappingJob(GetIdMappingJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/idmappingworkflows/{workflowName}/jobs/{jobId}"),
            [new TemplateParam("workflowName", request.WorkflowName), new TemplateParam("jobId", request.JobId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetIdMappingJobOutput>(),
            GetIdMappingJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Id Mapping Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetIdMappingJobOutput"/> of <see cref="GetIdMappingJobError"/> instance.</returns>
    /// <remarks>
    /// Returns the status, metrics, and errors (if there are any) that are associated with a job.
    /// </remarks>
    public Task<ApiResult<GetIdMappingJobOutput, GetIdMappingJobError>> GetIdMappingJobAsResult(GetIdMappingJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/idmappingworkflows/{workflowName}/jobs/{jobId}"),
            [new TemplateParam("workflowName", request.WorkflowName), new TemplateParam("jobId", request.JobId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetIdMappingJobOutput>(),
            GetIdMappingJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Matching Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetMatchingJobOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMatchingJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the status, metrics, and errors (if there are any) that are associated with a job.
    /// </remarks>
    public Task<GetMatchingJobOutput> GetMatchingJob(GetMatchingJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/matchingworkflows/{workflowName}/jobs/{jobId}"),
            [new TemplateParam("workflowName", request.WorkflowName), new TemplateParam("jobId", request.JobId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetMatchingJobOutput>(),
            GetMatchingJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Matching Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetMatchingJobOutput"/> of <see cref="GetMatchingJobError"/> instance.</returns>
    /// <remarks>
    /// Returns the status, metrics, and errors (if there are any) that are associated with a job.
    /// </remarks>
    public Task<ApiResult<GetMatchingJobOutput, GetMatchingJobError>> GetMatchingJobAsResult(GetMatchingJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/matchingworkflows/{workflowName}/jobs/{jobId}"),
            [new TemplateParam("workflowName", request.WorkflowName), new TemplateParam("jobId", request.JobId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetMatchingJobOutput>(),
            GetMatchingJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Id Mapping Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListIdMappingJobsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListIdMappingJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all ID mapping jobs for a given workflow.
    /// </remarks>
    public Task<ListIdMappingJobsOutput> ListIdMappingJobs(ListIdMappingJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/idmappingworkflows/{workflowName}/jobs"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIdMappingJobsOutput>(),
            ListIdMappingJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Id Mapping Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListIdMappingJobsOutput"/> of <see cref="ListIdMappingJobsError"/> instance.</returns>
    /// <remarks>
    /// Lists all ID mapping jobs for a given workflow.
    /// </remarks>
    public Task<ApiResult<ListIdMappingJobsOutput, ListIdMappingJobsError>> ListIdMappingJobsAsResult(ListIdMappingJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/idmappingworkflows/{workflowName}/jobs"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIdMappingJobsOutput>(),
            ListIdMappingJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Matching Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListMatchingJobsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListMatchingJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all jobs for a given workflow.
    /// </remarks>
    public Task<ListMatchingJobsOutput> ListMatchingJobs(ListMatchingJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/matchingworkflows/{workflowName}/jobs"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListMatchingJobsOutput>(),
            ListMatchingJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Matching Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListMatchingJobsOutput"/> of <see cref="ListMatchingJobsError"/> instance.</returns>
    /// <remarks>
    /// Lists all jobs for a given workflow.
    /// </remarks>
    public Task<ApiResult<ListMatchingJobsOutput, ListMatchingJobsError>> ListMatchingJobsAsResult(ListMatchingJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/matchingworkflows/{workflowName}/jobs"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListMatchingJobsOutput>(),
            ListMatchingJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Id Mapping Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartIdMappingJobOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartIdMappingJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts the IdMappingJob of a workflow. The workflow must have previously been created using the CreateIdMappingWorkflow endpoint.
    /// </remarks>
    public Task<StartIdMappingJobOutput> StartIdMappingJob(StartIdMappingJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/idmappingworkflows/{workflowName}/jobs"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartIdMappingJobOutput>(),
            StartIdMappingJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Id Mapping Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartIdMappingJobOutput"/> of <see cref="StartIdMappingJobError"/> instance.</returns>
    /// <remarks>
    /// Starts the IdMappingJob of a workflow. The workflow must have previously been created using the CreateIdMappingWorkflow endpoint.
    /// </remarks>
    public Task<ApiResult<StartIdMappingJobOutput, StartIdMappingJobError>> StartIdMappingJobAsResult(StartIdMappingJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/idmappingworkflows/{workflowName}/jobs"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartIdMappingJobOutput>(),
            StartIdMappingJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Matching Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartMatchingJobOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartMatchingJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts the MatchingJob of a workflow. The workflow must have previously been created using the CreateMatchingWorkflow endpoint.
    /// </remarks>
    public Task<StartMatchingJobOutput> StartMatchingJob(StartMatchingJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/matchingworkflows/{workflowName}/jobs"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<StartMatchingJobOutput>(),
            StartMatchingJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Matching Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartMatchingJobOutput"/> of <see cref="StartMatchingJobError"/> instance.</returns>
    /// <remarks>
    /// Starts the MatchingJob of a workflow. The workflow must have previously been created using the CreateMatchingWorkflow endpoint.
    /// </remarks>
    public Task<ApiResult<StartMatchingJobOutput, StartMatchingJobError>> StartMatchingJobAsResult(StartMatchingJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/matchingworkflows/{workflowName}/jobs"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<StartMatchingJobOutput>(),
            StartMatchingJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
