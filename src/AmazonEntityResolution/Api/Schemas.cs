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
using AmazonEntityResolution.Requests.Schemas;

namespace AmazonEntityResolution.Api;

public sealed class Schemas
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Schemas(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Schema Mapping
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateSchemaMappingOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSchemaMappingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a schema mapping, which defines the schema of the input customer records table. The SchemaMapping also provides Entity Resolution with some metadata about the table, such as the attribute types of the columns and which columns to match on.
    /// </remarks>
    public Task<CreateSchemaMappingOutput> CreateSchemaMapping(CreateSchemaMappingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schemas"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSchemaMappingOutput>(),
            CreateSchemaMappingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Schema Mapping
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateSchemaMappingOutput"/> of <see cref="CreateSchemaMappingError"/> instance.</returns>
    /// <remarks>
    /// Creates a schema mapping, which defines the schema of the input customer records table. The SchemaMapping also provides Entity Resolution with some metadata about the table, such as the attribute types of the columns and which columns to match on.
    /// </remarks>
    public Task<ApiResult<CreateSchemaMappingOutput, CreateSchemaMappingError>> CreateSchemaMappingAsResult(CreateSchemaMappingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schemas"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSchemaMappingOutput>(),
            CreateSchemaMappingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Schema Mapping
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteSchemaMappingOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteSchemaMappingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the SchemaMapping with a given name. This operation returns a ResourceNotFoundException if a schema with the given name does not exist. This operation will fail if there is a MatchingWorkflow object that references the SchemaMapping in the workflow's InputSourceConfig.
    /// </remarks>
    public Task<DeleteSchemaMappingOutput> DeleteSchemaMapping(DeleteSchemaMappingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schemas/{schemaName}"),
            [new TemplateParam("schemaName", request.SchemaName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteSchemaMappingOutput>(),
            DeleteSchemaMappingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Schema Mapping
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteSchemaMappingOutput"/> of <see cref="DeleteSchemaMappingError"/> instance.</returns>
    /// <remarks>
    /// Deletes the SchemaMapping with a given name. This operation returns a ResourceNotFoundException if a schema with the given name does not exist. This operation will fail if there is a MatchingWorkflow object that references the SchemaMapping in the workflow's InputSourceConfig.
    /// </remarks>
    public Task<ApiResult<DeleteSchemaMappingOutput, DeleteSchemaMappingError>> DeleteSchemaMappingAsResult(DeleteSchemaMappingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schemas/{schemaName}"),
            [new TemplateParam("schemaName", request.SchemaName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteSchemaMappingOutput>(),
            DeleteSchemaMappingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Schema Mapping
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSchemaMappingOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSchemaMappingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the SchemaMapping of a given name.
    /// </remarks>
    public Task<GetSchemaMappingOutput> GetSchemaMapping(GetSchemaMappingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schemas/{schemaName}"),
            [new TemplateParam("schemaName", request.SchemaName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSchemaMappingOutput>(),
            GetSchemaMappingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Schema Mapping
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetSchemaMappingOutput"/> of <see cref="GetSchemaMappingError"/> instance.</returns>
    /// <remarks>
    /// Returns the SchemaMapping of a given name.
    /// </remarks>
    public Task<ApiResult<GetSchemaMappingOutput, GetSchemaMappingError>> GetSchemaMappingAsResult(GetSchemaMappingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schemas/{schemaName}"),
            [new TemplateParam("schemaName", request.SchemaName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSchemaMappingOutput>(),
            GetSchemaMappingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Schema Mappings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSchemaMappingsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSchemaMappingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all the SchemaMappings that have been created for an Amazon Web Services account.
    /// </remarks>
    public Task<ListSchemaMappingsOutput> ListSchemaMappings(ListSchemaMappingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schemas"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSchemaMappingsOutput>(),
            ListSchemaMappingsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Schema Mappings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListSchemaMappingsOutput"/> of <see cref="ListSchemaMappingsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of all the SchemaMappings that have been created for an Amazon Web Services account.
    /// </remarks>
    public Task<ApiResult<ListSchemaMappingsOutput, ListSchemaMappingsError>> ListSchemaMappingsAsResult(ListSchemaMappingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schemas"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSchemaMappingsOutput>(),
            ListSchemaMappingsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Schema Mapping
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateSchemaMappingOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateSchemaMappingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a schema mapping. A schema is immutable if it is being used by a workflow. Therefore, you can't update a schema mapping if it's associated with a workflow.
    /// </remarks>
    public Task<UpdateSchemaMappingOutput> UpdateSchemaMapping(UpdateSchemaMappingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schemas/{schemaName}"),
            [new TemplateParam("schemaName", request.SchemaName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateSchemaMappingOutput>(),
            UpdateSchemaMappingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Schema Mapping
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateSchemaMappingOutput"/> of <see cref="UpdateSchemaMappingError"/> instance.</returns>
    /// <remarks>
    /// Updates a schema mapping. A schema is immutable if it is being used by a workflow. Therefore, you can't update a schema mapping if it's associated with a workflow.
    /// </remarks>
    public Task<ApiResult<UpdateSchemaMappingOutput, UpdateSchemaMappingError>> UpdateSchemaMappingAsResult(UpdateSchemaMappingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schemas/{schemaName}"),
            [new TemplateParam("schemaName", request.SchemaName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateSchemaMappingOutput>(),
            UpdateSchemaMappingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
