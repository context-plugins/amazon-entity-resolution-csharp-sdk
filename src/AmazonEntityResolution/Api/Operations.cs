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
using AmazonEntityResolution.Requests.Operations;

namespace AmazonEntityResolution.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Delete Unique Id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchDeleteUniqueIdOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchDeleteUniqueIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes multiple unique IDs in a matching workflow.
    /// </remarks>
    public Task<BatchDeleteUniqueIdOutput> BatchDeleteUniqueId(BatchDeleteUniqueIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/matchingworkflows/{workflowName}/uniqueids"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [],
            [
                new HeaderParam("uniqueIds", request.UniqueIds),
                new HeaderParam("inputSource", request.InputSource),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<BatchDeleteUniqueIdOutput>(),
            BatchDeleteUniqueIdError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Delete Unique Id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchDeleteUniqueIdOutput"/> of <see cref="BatchDeleteUniqueIdError"/> instance.</returns>
    /// <remarks>
    /// Deletes multiple unique IDs in a matching workflow.
    /// </remarks>
    public Task<ApiResult<BatchDeleteUniqueIdOutput, BatchDeleteUniqueIdError>> BatchDeleteUniqueIdAsResult(BatchDeleteUniqueIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/matchingworkflows/{workflowName}/uniqueids"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [],
            [
                new HeaderParam("uniqueIds", request.UniqueIds),
                new HeaderParam("inputSource", request.InputSource),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<BatchDeleteUniqueIdOutput>(),
            BatchDeleteUniqueIdError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generate Match Id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GenerateMatchIdOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GenerateMatchIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Generates or retrieves Match IDs for records using a rule-based matching workflow. When you call this operation, it processes your records against the workflow's matching rules to identify potential matches. For existing records, it retrieves their Match IDs and associated rules. For records without matches, it generates new Match IDs. The operation saves results to Amazon S3. The processing type (processingType) you choose affects both the accuracy and response time of the operation. Additional charges apply for each API call, whether made through the Entity Resolution console or directly via the API. The rule-based matching workflow must exist and be active before calling this operation.
    /// </remarks>
    public Task<GenerateMatchIdOutput> GenerateMatchId(GenerateMatchIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/matchingworkflows/{workflowName}/generateMatches"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GenerateMatchIdOutput>(),
            GenerateMatchIdError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generate Match Id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GenerateMatchIdOutput"/> of <see cref="GenerateMatchIdError"/> instance.</returns>
    /// <remarks>
    /// Generates or retrieves Match IDs for records using a rule-based matching workflow. When you call this operation, it processes your records against the workflow's matching rules to identify potential matches. For existing records, it retrieves their Match IDs and associated rules. For records without matches, it generates new Match IDs. The operation saves results to Amazon S3. The processing type (processingType) you choose affects both the accuracy and response time of the operation. Additional charges apply for each API call, whether made through the Entity Resolution console or directly via the API. The rule-based matching workflow must exist and be active before calling this operation.
    /// </remarks>
    public Task<ApiResult<GenerateMatchIdOutput, GenerateMatchIdError>> GenerateMatchIdAsResult(GenerateMatchIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/matchingworkflows/{workflowName}/generateMatches"),
            [new TemplateParam("workflowName", request.WorkflowName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GenerateMatchIdOutput>(),
            GenerateMatchIdError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Provider Service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetProviderServiceOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetProviderServiceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the ProviderService of a given name.
    /// </remarks>
    public Task<GetProviderServiceOutput> GetProviderService(GetProviderServiceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/providerservices/{providerName}/{providerServiceName}"),
            [
                new TemplateParam("providerName", request.ProviderName),
                new TemplateParam("providerServiceName", request.ProviderServiceName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetProviderServiceOutput>(),
            GetProviderServiceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Provider Service
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetProviderServiceOutput"/> of <see cref="GetProviderServiceError"/> instance.</returns>
    /// <remarks>
    /// Returns the ProviderService of a given name.
    /// </remarks>
    public Task<ApiResult<GetProviderServiceOutput, GetProviderServiceError>> GetProviderServiceAsResult(GetProviderServiceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/providerservices/{providerName}/{providerServiceName}"),
            [
                new TemplateParam("providerName", request.ProviderName),
                new TemplateParam("providerServiceName", request.ProviderServiceName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetProviderServiceOutput>(),
            GetProviderServiceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Provider Services
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListProviderServicesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProviderServicesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all the ProviderServices that are available in this Amazon Web Services Region.
    /// </remarks>
    public Task<ListProviderServicesOutput> ListProviderServices(ListProviderServicesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/providerservices"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("providerName", request.ProviderName),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListProviderServicesOutput>(),
            ListProviderServicesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Provider Services
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListProviderServicesOutput"/> of <see cref="ListProviderServicesError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of all the ProviderServices that are available in this Amazon Web Services Region.
    /// </remarks>
    public Task<ApiResult<ListProviderServicesOutput, ListProviderServicesError>> ListProviderServicesAsResult(ListProviderServicesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/providerservices"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("providerName", request.ProviderName),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListProviderServicesOutput>(),
            ListProviderServicesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
