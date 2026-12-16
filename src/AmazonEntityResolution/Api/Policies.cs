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
using AmazonEntityResolution.Requests.Policies;

namespace AmazonEntityResolution.Api;

public sealed class Policies
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Policies(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Add Policy Statement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AddPolicyStatementOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddPolicyStatementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds a policy statement object. To retrieve a list of existing policy statements, use the GetPolicy API.
    /// </remarks>
    public Task<AddPolicyStatementOutput> AddPolicyStatement(AddPolicyStatementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policies/{arn}/{statementId}"),
            [new TemplateParam("arn", request.Arn), new TemplateParam("statementId", request.StatementId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddPolicyStatementOutput>(),
            AddPolicyStatementError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Policy Statement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AddPolicyStatementOutput"/> of <see cref="AddPolicyStatementError"/> instance.</returns>
    /// <remarks>
    /// Adds a policy statement object. To retrieve a list of existing policy statements, use the GetPolicy API.
    /// </remarks>
    public Task<ApiResult<AddPolicyStatementOutput, AddPolicyStatementError>> AddPolicyStatementAsResult(AddPolicyStatementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policies/{arn}/{statementId}"),
            [new TemplateParam("arn", request.Arn), new TemplateParam("statementId", request.StatementId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddPolicyStatementOutput>(),
            AddPolicyStatementError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Policy Statement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeletePolicyStatementOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePolicyStatementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the policy statement.
    /// </remarks>
    public Task<DeletePolicyStatementOutput> DeletePolicyStatement(DeletePolicyStatementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policies/{arn}/{statementId}"),
            [new TemplateParam("arn", request.Arn), new TemplateParam("statementId", request.StatementId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeletePolicyStatementOutput>(),
            DeletePolicyStatementError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Policy Statement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeletePolicyStatementOutput"/> of <see cref="DeletePolicyStatementError"/> instance.</returns>
    /// <remarks>
    /// Deletes the policy statement.
    /// </remarks>
    public Task<ApiResult<DeletePolicyStatementOutput, DeletePolicyStatementError>> DeletePolicyStatementAsResult(DeletePolicyStatementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policies/{arn}/{statementId}"),
            [new TemplateParam("arn", request.Arn), new TemplateParam("statementId", request.StatementId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeletePolicyStatementOutput>(),
            DeletePolicyStatementError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPolicyOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the resource-based policy.
    /// </remarks>
    public Task<GetPolicyOutput> GetPolicy(GetPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policies/{arn}"),
            [new TemplateParam("arn", request.Arn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPolicyOutput>(),
            GetPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetPolicyOutput"/> of <see cref="GetPolicyError"/> instance.</returns>
    /// <remarks>
    /// Returns the resource-based policy.
    /// </remarks>
    public Task<ApiResult<GetPolicyOutput, GetPolicyError>> GetPolicyAsResult(GetPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policies/{arn}"),
            [new TemplateParam("arn", request.Arn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPolicyOutput>(),
            GetPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutPolicyOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the resource-based policy.
    /// </remarks>
    public Task<PutPolicyOutput> PutPolicy(PutPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policies/{arn}"),
            [new TemplateParam("arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutPolicyOutput>(),
            PutPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PutPolicyOutput"/> of <see cref="PutPolicyError"/> instance.</returns>
    /// <remarks>
    /// Updates the resource-based policy.
    /// </remarks>
    public Task<ApiResult<PutPolicyOutput, PutPolicyError>> PutPolicyAsResult(PutPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policies/{arn}"),
            [new TemplateParam("arn", request.Arn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutPolicyOutput>(),
            PutPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
