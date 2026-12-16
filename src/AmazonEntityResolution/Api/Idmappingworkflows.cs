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
using AmazonEntityResolution.Requests.Idmappingworkflows;

namespace AmazonEntityResolution.Api;

public sealed class Idmappingworkflows
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Idmappingworkflows(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Id Mapping Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateIdMappingWorkflowOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateIdMappingWorkflowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an IdMappingWorkflow object which stores the configuration of the data processing job to be run. Each IdMappingWorkflow must have a unique workflow name. To modify an existing workflow, use the UpdateIdMappingWorkflow API. Incremental processing is not supported for ID mapping workflows.
    /// </remarks>
    public Task<CreateIdMappingWorkflowOutput> CreateIdMappingWorkflow(CreateIdMappingWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/idmappingworkflows"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateIdMappingWorkflowOutput>(),
            CreateIdMappingWorkflowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Id Mapping Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateIdMappingWorkflowOutput"/> of <see cref="CreateIdMappingWorkflowError"/> instance.</returns>
    /// <remarks>
    /// Creates an IdMappingWorkflow object which stores the configuration of the data processing job to be run. Each IdMappingWorkflow must have a unique workflow name. To modify an existing workflow, use the UpdateIdMappingWorkflow API. Incremental processing is not supported for ID mapping workflows.
    /// </remarks>
    public Task<ApiResult<CreateIdMappingWorkflowOutput, CreateIdMappingWorkflowError>> CreateIdMappingWorkflowAsResult(CreateIdMappingWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/idmappingworkflows"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateIdMappingWorkflowOutput>(),
            CreateIdMappingWorkflowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Id Mapping Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteIdMappingWorkflowOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteIdMappingWorkflowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the IdMappingWorkflow with a given name. This operation returns a ResourceNotFoundException if a workflow with the given name does not exist.
    /// </remarks>
    public Task<DeleteIdMappingWorkflowOutput> DeleteIdMappingWorkflow(DeleteIdMappingWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/idmappingworkflows/{workflowName}"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteIdMappingWorkflowOutput>(),
            DeleteIdMappingWorkflowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Id Mapping Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteIdMappingWorkflowOutput"/> of <see cref="DeleteIdMappingWorkflowError"/> instance.</returns>
    /// <remarks>
    /// Deletes the IdMappingWorkflow with a given name. This operation returns a ResourceNotFoundException if a workflow with the given name does not exist.
    /// </remarks>
    public Task<ApiResult<DeleteIdMappingWorkflowOutput, DeleteIdMappingWorkflowError>> DeleteIdMappingWorkflowAsResult(DeleteIdMappingWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/idmappingworkflows/{workflowName}"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteIdMappingWorkflowOutput>(),
            DeleteIdMappingWorkflowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Id Mapping Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetIdMappingWorkflowOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetIdMappingWorkflowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the IdMappingWorkflow with a given name, if it exists.
    /// </remarks>
    public Task<GetIdMappingWorkflowOutput> GetIdMappingWorkflow(GetIdMappingWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/idmappingworkflows/{workflowName}"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetIdMappingWorkflowOutput>(),
            GetIdMappingWorkflowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Id Mapping Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetIdMappingWorkflowOutput"/> of <see cref="GetIdMappingWorkflowError"/> instance.</returns>
    /// <remarks>
    /// Returns the IdMappingWorkflow with a given name, if it exists.
    /// </remarks>
    public Task<ApiResult<GetIdMappingWorkflowOutput, GetIdMappingWorkflowError>> GetIdMappingWorkflowAsResult(GetIdMappingWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/idmappingworkflows/{workflowName}"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetIdMappingWorkflowOutput>(),
            GetIdMappingWorkflowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Id Mapping Workflows
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListIdMappingWorkflowsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListIdMappingWorkflowsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all the IdMappingWorkflows that have been created for an Amazon Web Services account.
    /// </remarks>
    public Task<ListIdMappingWorkflowsOutput> ListIdMappingWorkflows(ListIdMappingWorkflowsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/idmappingworkflows"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIdMappingWorkflowsOutput>(),
            ListIdMappingWorkflowsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Id Mapping Workflows
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListIdMappingWorkflowsOutput"/> of <see cref="ListIdMappingWorkflowsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of all the IdMappingWorkflows that have been created for an Amazon Web Services account.
    /// </remarks>
    public Task<ApiResult<ListIdMappingWorkflowsOutput, ListIdMappingWorkflowsError>> ListIdMappingWorkflowsAsResult(ListIdMappingWorkflowsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/idmappingworkflows"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIdMappingWorkflowsOutput>(),
            ListIdMappingWorkflowsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Id Mapping Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateIdMappingWorkflowOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateIdMappingWorkflowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing IdMappingWorkflow. This method is identical to CreateIdMappingWorkflow, except it uses an HTTP PUT request instead of a POST request, and the IdMappingWorkflow must already exist for the method to succeed. Incremental processing is not supported for ID mapping workflows.
    /// </remarks>
    public Task<UpdateIdMappingWorkflowOutput> UpdateIdMappingWorkflow(UpdateIdMappingWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/idmappingworkflows/{workflowName}"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateIdMappingWorkflowOutput>(),
            UpdateIdMappingWorkflowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Id Mapping Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateIdMappingWorkflowOutput"/> of <see cref="UpdateIdMappingWorkflowError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing IdMappingWorkflow. This method is identical to CreateIdMappingWorkflow, except it uses an HTTP PUT request instead of a POST request, and the IdMappingWorkflow must already exist for the method to succeed. Incremental processing is not supported for ID mapping workflows.
    /// </remarks>
    public Task<ApiResult<UpdateIdMappingWorkflowOutput, UpdateIdMappingWorkflowError>> UpdateIdMappingWorkflowAsResult(UpdateIdMappingWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/idmappingworkflows/{workflowName}"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateIdMappingWorkflowOutput>(),
            UpdateIdMappingWorkflowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
