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
using AmazonEntityResolution.Requests.Matchingworkflows;

namespace AmazonEntityResolution.Api;

public sealed class Matchingworkflows
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Matchingworkflows(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Matching Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateMatchingWorkflowOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateMatchingWorkflowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a matching workflow that defines the configuration for a data processing job. The workflow name must be unique. To modify an existing workflow, use UpdateMatchingWorkflow. For workflows where resolutionType is PROVIDER, incremental processing is not supported.
    /// </remarks>
    public Task<CreateMatchingWorkflowOutput> CreateMatchingWorkflow(CreateMatchingWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/matchingworkflows"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateMatchingWorkflowOutput>(),
            CreateMatchingWorkflowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Matching Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateMatchingWorkflowOutput"/> of <see cref="CreateMatchingWorkflowError"/> instance.</returns>
    /// <remarks>
    /// Creates a matching workflow that defines the configuration for a data processing job. The workflow name must be unique. To modify an existing workflow, use UpdateMatchingWorkflow. For workflows where resolutionType is PROVIDER, incremental processing is not supported.
    /// </remarks>
    public Task<ApiResult<CreateMatchingWorkflowOutput, CreateMatchingWorkflowError>> CreateMatchingWorkflowAsResult(CreateMatchingWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/matchingworkflows"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateMatchingWorkflowOutput>(),
            CreateMatchingWorkflowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Matching Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteMatchingWorkflowOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteMatchingWorkflowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the MatchingWorkflow with a given name. This operation returns a ResourceNotFoundException if a workflow with the given name does not exist.
    /// </remarks>
    public Task<DeleteMatchingWorkflowOutput> DeleteMatchingWorkflow(DeleteMatchingWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/matchingworkflows/{workflowName}"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteMatchingWorkflowOutput>(),
            DeleteMatchingWorkflowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Matching Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteMatchingWorkflowOutput"/> of <see cref="DeleteMatchingWorkflowError"/> instance.</returns>
    /// <remarks>
    /// Deletes the MatchingWorkflow with a given name. This operation returns a ResourceNotFoundException if a workflow with the given name does not exist.
    /// </remarks>
    public Task<ApiResult<DeleteMatchingWorkflowOutput, DeleteMatchingWorkflowError>> DeleteMatchingWorkflowAsResult(DeleteMatchingWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/matchingworkflows/{workflowName}"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteMatchingWorkflowOutput>(),
            DeleteMatchingWorkflowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Match Id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetMatchIdOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMatchIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the corresponding Match ID of a customer record if the record has been processed in a rule-based matching workflow. You can call this API as a dry run of an incremental load on the rule-based matching workflow.
    /// </remarks>
    public Task<GetMatchIdOutput> GetMatchId(GetMatchIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/matchingworkflows/{workflowName}/matches"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetMatchIdOutput>(),
            GetMatchIdError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Match Id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetMatchIdOutput"/> of <see cref="GetMatchIdError"/> instance.</returns>
    /// <remarks>
    /// Returns the corresponding Match ID of a customer record if the record has been processed in a rule-based matching workflow. You can call this API as a dry run of an incremental load on the rule-based matching workflow.
    /// </remarks>
    public Task<ApiResult<GetMatchIdOutput, GetMatchIdError>> GetMatchIdAsResult(GetMatchIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/matchingworkflows/{workflowName}/matches"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetMatchIdOutput>(),
            GetMatchIdError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="GetMatchingJob2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the status, metrics, and errors (if there are any) that are associated with a job.
    /// </remarks>
    public Task<GetMatchingJobOutput> GetMatchingJob2(GetMatchingJob2Request request,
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
            GetMatchingJob2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Matching Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetMatchingJobOutput"/> of <see cref="GetMatchingJob2Error"/> instance.</returns>
    /// <remarks>
    /// Returns the status, metrics, and errors (if there are any) that are associated with a job.
    /// </remarks>
    public Task<ApiResult<GetMatchingJobOutput, GetMatchingJob2Error>> GetMatchingJob2AsResult(GetMatchingJob2Request request,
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
            GetMatchingJob2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Matching Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetMatchingWorkflowOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMatchingWorkflowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the MatchingWorkflow with a given name, if it exists.
    /// </remarks>
    public Task<GetMatchingWorkflowOutput> GetMatchingWorkflow(GetMatchingWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/matchingworkflows/{workflowName}"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetMatchingWorkflowOutput>(),
            GetMatchingWorkflowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Matching Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetMatchingWorkflowOutput"/> of <see cref="GetMatchingWorkflowError"/> instance.</returns>
    /// <remarks>
    /// Returns the MatchingWorkflow with a given name, if it exists.
    /// </remarks>
    public Task<ApiResult<GetMatchingWorkflowOutput, GetMatchingWorkflowError>> GetMatchingWorkflowAsResult(GetMatchingWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/matchingworkflows/{workflowName}"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetMatchingWorkflowOutput>(),
            GetMatchingWorkflowError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListMatchingJobs2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all jobs for a given workflow.
    /// </remarks>
    public Task<ListMatchingJobsOutput> ListMatchingJobs2(ListMatchingJobs2Request request,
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
            ListMatchingJobs2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Matching Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListMatchingJobsOutput"/> of <see cref="ListMatchingJobs2Error"/> instance.</returns>
    /// <remarks>
    /// Lists all jobs for a given workflow.
    /// </remarks>
    public Task<ApiResult<ListMatchingJobsOutput, ListMatchingJobs2Error>> ListMatchingJobs2AsResult(ListMatchingJobs2Request request,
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
            ListMatchingJobs2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Matching Workflows
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListMatchingWorkflowsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListMatchingWorkflowsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all the MatchingWorkflows that have been created for an Amazon Web Services account.
    /// </remarks>
    public Task<ListMatchingWorkflowsOutput> ListMatchingWorkflows(ListMatchingWorkflowsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/matchingworkflows"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListMatchingWorkflowsOutput>(),
            ListMatchingWorkflowsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Matching Workflows
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListMatchingWorkflowsOutput"/> of <see cref="ListMatchingWorkflowsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of all the MatchingWorkflows that have been created for an Amazon Web Services account.
    /// </remarks>
    public Task<ApiResult<ListMatchingWorkflowsOutput, ListMatchingWorkflowsError>> ListMatchingWorkflowsAsResult(ListMatchingWorkflowsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/matchingworkflows"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListMatchingWorkflowsOutput>(),
            ListMatchingWorkflowsError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="StartMatchingJob2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts the MatchingJob of a workflow. The workflow must have previously been created using the CreateMatchingWorkflow endpoint.
    /// </remarks>
    public Task<StartMatchingJobOutput> StartMatchingJob2(StartMatchingJob2Request request,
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
            StartMatchingJob2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Matching Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartMatchingJobOutput"/> of <see cref="StartMatchingJob2Error"/> instance.</returns>
    /// <remarks>
    /// Starts the MatchingJob of a workflow. The workflow must have previously been created using the CreateMatchingWorkflow endpoint.
    /// </remarks>
    public Task<ApiResult<StartMatchingJobOutput, StartMatchingJob2Error>> StartMatchingJob2AsResult(StartMatchingJob2Request request,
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
            StartMatchingJob2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Matching Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateMatchingWorkflowOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateMatchingWorkflowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing matching workflow. The workflow must already exist for this operation to succeed. For workflows where resolutionType is PROVIDER, incremental processing is not supported.
    /// </remarks>
    public Task<UpdateMatchingWorkflowOutput> UpdateMatchingWorkflow(UpdateMatchingWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/matchingworkflows/{workflowName}"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateMatchingWorkflowOutput>(),
            UpdateMatchingWorkflowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Matching Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateMatchingWorkflowOutput"/> of <see cref="UpdateMatchingWorkflowError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing matching workflow. The workflow must already exist for this operation to succeed. For workflows where resolutionType is PROVIDER, incremental processing is not supported.
    /// </remarks>
    public Task<ApiResult<UpdateMatchingWorkflowOutput, UpdateMatchingWorkflowError>> UpdateMatchingWorkflowAsResult(UpdateMatchingWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/matchingworkflows/{workflowName}"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateMatchingWorkflowOutput>(),
            UpdateMatchingWorkflowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
