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
using AmazonEntityResolution.Requests.Idnamespaces;

namespace AmazonEntityResolution.Api;

public sealed class Idnamespaces
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Idnamespaces(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Id Namespace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateIdNamespaceOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateIdNamespaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an ID namespace object which will help customers provide metadata explaining their dataset and how to use it. Each ID namespace must have a unique name. To modify an existing ID namespace, use the UpdateIdNamespace API.
    /// </remarks>
    public Task<CreateIdNamespaceOutput> CreateIdNamespace(CreateIdNamespaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/idnamespaces"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateIdNamespaceOutput>(),
            CreateIdNamespaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Id Namespace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateIdNamespaceOutput"/> of <see cref="CreateIdNamespaceError"/> instance.</returns>
    /// <remarks>
    /// Creates an ID namespace object which will help customers provide metadata explaining their dataset and how to use it. Each ID namespace must have a unique name. To modify an existing ID namespace, use the UpdateIdNamespace API.
    /// </remarks>
    public Task<ApiResult<CreateIdNamespaceOutput, CreateIdNamespaceError>> CreateIdNamespaceAsResult(CreateIdNamespaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/idnamespaces"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateIdNamespaceOutput>(),
            CreateIdNamespaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Id Namespace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteIdNamespaceOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteIdNamespaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the IdNamespace with a given name. This operation returns a ResourceNotFoundException if an ID namespace with the given name does not exist.
    /// </remarks>
    public Task<DeleteIdNamespaceOutput> DeleteIdNamespace(DeleteIdNamespaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/idnamespaces/{idNamespaceName}"),
            [new TemplateParam("idNamespaceName", request.IdNamespaceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteIdNamespaceOutput>(),
            DeleteIdNamespaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Id Namespace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteIdNamespaceOutput"/> of <see cref="DeleteIdNamespaceError"/> instance.</returns>
    /// <remarks>
    /// Deletes the IdNamespace with a given name. This operation returns a ResourceNotFoundException if an ID namespace with the given name does not exist.
    /// </remarks>
    public Task<ApiResult<DeleteIdNamespaceOutput, DeleteIdNamespaceError>> DeleteIdNamespaceAsResult(DeleteIdNamespaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/idnamespaces/{idNamespaceName}"),
            [new TemplateParam("idNamespaceName", request.IdNamespaceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteIdNamespaceOutput>(),
            DeleteIdNamespaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Id Namespace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetIdNamespaceOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetIdNamespaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the IdNamespace with a given name, if it exists.
    /// </remarks>
    public Task<GetIdNamespaceOutput> GetIdNamespace(GetIdNamespaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/idnamespaces/{idNamespaceName}"),
            [new TemplateParam("idNamespaceName", request.IdNamespaceName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetIdNamespaceOutput>(),
            GetIdNamespaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Id Namespace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetIdNamespaceOutput"/> of <see cref="GetIdNamespaceError"/> instance.</returns>
    /// <remarks>
    /// Returns the IdNamespace with a given name, if it exists.
    /// </remarks>
    public Task<ApiResult<GetIdNamespaceOutput, GetIdNamespaceError>> GetIdNamespaceAsResult(GetIdNamespaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/idnamespaces/{idNamespaceName}"),
            [new TemplateParam("idNamespaceName", request.IdNamespaceName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetIdNamespaceOutput>(),
            GetIdNamespaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Id Namespaces
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListIdNamespacesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListIdNamespacesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all ID namespaces.
    /// </remarks>
    public Task<ListIdNamespacesOutput> ListIdNamespaces(ListIdNamespacesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/idnamespaces"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIdNamespacesOutput>(),
            ListIdNamespacesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Id Namespaces
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListIdNamespacesOutput"/> of <see cref="ListIdNamespacesError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of all ID namespaces.
    /// </remarks>
    public Task<ApiResult<ListIdNamespacesOutput, ListIdNamespacesError>> ListIdNamespacesAsResult(ListIdNamespacesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/idnamespaces"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIdNamespacesOutput>(),
            ListIdNamespacesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Id Namespace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateIdNamespaceOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateIdNamespaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing ID namespace.
    /// </remarks>
    public Task<UpdateIdNamespaceOutput> UpdateIdNamespace(UpdateIdNamespaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/idnamespaces/{idNamespaceName}"),
            [new TemplateParam("idNamespaceName", request.IdNamespaceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateIdNamespaceOutput>(),
            UpdateIdNamespaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Id Namespace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateIdNamespaceOutput"/> of <see cref="UpdateIdNamespaceError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing ID namespace.
    /// </remarks>
    public Task<ApiResult<UpdateIdNamespaceOutput, UpdateIdNamespaceError>> UpdateIdNamespaceAsResult(UpdateIdNamespaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/idnamespaces/{idNamespaceName}"),
            [new TemplateParam("idNamespaceName", request.IdNamespaceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateIdNamespaceOutput>(),
            UpdateIdNamespaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
