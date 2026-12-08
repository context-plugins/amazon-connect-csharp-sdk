using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonConnect.Core;
using AmazonConnect.Core.Exceptions;
using AmazonConnect.Core.Models;
using AmazonConnect.Core.Request;
using AmazonConnect.Core.Response;
using AmazonConnect.Errors;
using AmazonConnect.Models;
using AmazonConnect.Requests.Operations;

namespace AmazonConnect.Api;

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
    /// Activate Evaluation Form
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActivateEvaluationFormResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ActivateEvaluationFormError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Activates an evaluation form in the specified Connect Customer instance. After the evaluation form is activated, it is available to start new evaluations based on the form.
    /// </remarks>
    public Task<ActivateEvaluationFormResponse> ActivateEvaluationForm(ActivateEvaluationFormRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/evaluation-forms/{InstanceId}/{EvaluationFormId}/activate"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EvaluationFormId", request.EvaluationFormId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ActivateEvaluationFormResponse>(),
            ActivateEvaluationFormError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Approved Origin
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateApprovedOriginError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Associates an approved origin to an Connect Customer instance.
    /// </remarks>
    public Task<string> AssociateApprovedOrigin(AssociateApprovedOriginRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/approved-origin"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            AssociateApprovedOriginError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Bot
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateBotError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Allows the specified Connect Customer instance to access the specified Amazon Lex or Amazon Lex V2 bot.
    /// </remarks>
    public Task<string> AssociateBot(AssociateBotRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/bot"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            AssociateBotError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Contact With User
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateContactWithUserError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a queued contact with an agent. Use cases Following are common uses cases for this API: Programmatically assign queued contacts to available users. Leverage the IAM context key connect:PreferredUserArn to restrict contact association to specific preferred user. Important things to know Use this API with chat, email, task, and voice contacts. For voice callbacks, this API does not support customer-first mode. This API can be used to offer a contact to an agent even if the agent is currently at maximum concurrency for the channel. Use it to associate contacts with users regardless of their current state, including custom states. Ensure your application logic accounts for user availability before making associations. It honors the IAM context key connect:PreferredUserArn to prevent unauthorized contact associations. It respects the IAM context key connect:PreferredUserArn to enforce authorization controls and prevent unauthorized contact associations. Verify that your IAM policies are properly configured to support your intended use cases. The service quota Queues per routing profile per instance applies to manually assigned queues, too. For more information about this quot
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> AssociateContactWithUser(AssociateContactWithUserRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contacts/{InstanceId}/{ContactId}/associate-user"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("ContactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AssociateContactWithUserError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Default Vocabulary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateDefaultVocabularyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates an existing vocabulary as the default. Contact Lens for Connect Customer uses the vocabulary in post-call and real-time analysis sessions for the given language.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> AssociateDefaultVocabulary(AssociateDefaultVocabularyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/default-vocabulary/{InstanceId}/{LanguageCode}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("LanguageCode", request.LanguageCode),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AssociateDefaultVocabularyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Email Address Alias
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateEmailAddressAliasError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates an email address alias with an existing email address in an Connect Customer instance. This creates a forwarding relationship where emails sent to the alias email address are automatically forwarded to the primary email address. Use cases Following are common uses cases for this API: Unified customer support: Create multiple entry points (for example, support@example.com, help@example.com, customercare@example.com) that all forward to a single agent queue for streamlined management. Department consolidation: Forward emails from legacy department addresses (for example, sales@example.com, info@example.com) to a centralized customer service email during organizational restructuring. Brand management: Enable you to use familiar brand-specific email addresses that forward to the appropriate Connect Customer instance email address. Important things to know Each email address can have a maximum of one alias. You cannot create multiple aliases for the same email address. If the alias email address already receives direct emails, it continues to receive direct emails plus forwarded emails. You cannot chain email aliases together (that is, create an alias of an alias). AssociateE
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> AssociateEmailAddressAlias(AssociateEmailAddressAliasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/email-addresses/{InstanceId}/{EmailAddressId}/associate-alias"),
            [
                new TemplateParam("EmailAddressId", request.EmailAddressId),
                new TemplateParam("InstanceId", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AssociateEmailAddressAliasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Hours Of Operations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateHoursOfOperationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a set of hours of operations with another hours of operation. For more information about inheriting overrides from parent hours of operation, see Hours of operation overrides in the Administrator Guide.
    /// </remarks>
    public Task<string> AssociateHoursOfOperations(AssociateHoursOfOperationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/hours-of-operations/{InstanceId}/{HoursOfOperationId}/associate-hours"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("HoursOfOperationId", request.HoursOfOperationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            AssociateHoursOfOperationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Lambda Function
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateLambdaFunctionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Allows the specified Connect Customer instance to access the specified Lambda function.
    /// </remarks>
    public Task<string> AssociateLambdaFunction(AssociateLambdaFunctionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/lambda-function"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            AssociateLambdaFunctionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Lex Bot
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateLexBotError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Allows the specified Connect Customer instance to access the specified Amazon Lex V1 bot. This API only supports the association of Amazon Lex V1 bots.
    /// </remarks>
    public Task<string> AssociateLexBot(AssociateLexBotRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/lex-bot"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            AssociateLexBotError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Queue Email Addresses
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateQueueEmailAddressesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a set of email addresses with a queue to enable agents to select different "From" (system) email addresses when replying to inbound email contacts or initiating outbound email contacts. This allows agents to handle email contacts across different brands and business units within the same queue. Important things to know You can associate up to 49 additional email addresses with a single queue, plus 1 default outbound email address, for a total of 50. The email addresses must already exist in the Connect Customer instance before they can be associated with a queue. Agents will be able to select from these associated email addresses when handling email contacts in the queue. For inbound email contacts, agents can select from email addresses associated with the queue where the contact was accepted. For outbound email contacts, agents can select from email addresses associated with their default outbound queue configured in their routing profile.
    /// </remarks>
    public Task<string> AssociateQueueEmailAddresses(AssociateQueueEmailAddressesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/queues/{InstanceId}/{QueueId}/associate-email-addresses"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("QueueId", request.QueueId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            AssociateQueueEmailAddressesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Queue Quick Connects
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateQueueQuickConnectsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a set of quick connects with a queue.
    /// </remarks>
    public Task<string> AssociateQueueQuickConnects(AssociateQueueQuickConnectsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/queues/{InstanceId}/{QueueId}/associate-quick-connects"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("QueueId", request.QueueId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            AssociateQueueQuickConnectsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Routing Profile Queues
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateRoutingProfileQueuesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a set of queues with a routing profile.
    /// </remarks>
    public Task<string> AssociateRoutingProfileQueues(AssociateRoutingProfileQueuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/routing-profiles/{InstanceId}/{RoutingProfileId}/associate-queues"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("RoutingProfileId", request.RoutingProfileId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            AssociateRoutingProfileQueuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Security Key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssociateSecurityKeyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateSecurityKeyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Associates a security key to the instance.
    /// </remarks>
    public Task<AssociateSecurityKeyResponse> AssociateSecurityKey(AssociateSecurityKeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/security-key"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateSecurityKeyResponse>(),
            AssociateSecurityKeyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Security Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateSecurityProfilesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associate security profiles with an Entity in an Amazon Connect instance.
    /// </remarks>
    public Task<string> AssociateSecurityProfiles(AssociateSecurityProfilesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/associate-security-profiles/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            AssociateSecurityProfilesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate User Proficiencies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateUserProficienciesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a set of proficiencies with a user.
    /// </remarks>
    public Task<string> AssociateUserProficiencies(AssociateUserProficienciesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/users/{InstanceId}/{UserId}/associate-proficiencies"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("UserId", request.UserId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            AssociateUserProficienciesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssociateWorkspaceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateWorkspaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a workspace with one or more users or routing profiles, allowing them to access the workspace's configured views and pages.
    /// </remarks>
    public Task<AssociateWorkspaceResponse> AssociateWorkspace(AssociateWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{InstanceId}/{WorkspaceId}/associate"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("WorkspaceId", request.WorkspaceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateWorkspaceResponse>(),
            AssociateWorkspaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Create Related Item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchCreateRelatedItemResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchCreateRelatedItemError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a comment and associates it with multiple cases in a single request. All cases must belong to the same domain. This operation supports only the Comment related item type. Each case is processed independently. If some cases fail, the remaining cases still receive the related item. To determine whether individual items failed, inspect the failedItems array in the response. The entire request fails, and no related items are created, in the following cases: The specified domain doesn't exist. A reference ID doesn't match any case in the domain. The request contains duplicate case IDs. The content isn't comment content. This operation uses the same IAM action as CreateRelatedItem (cases:CreateRelatedItem). You can use the cases:IsBatchAction condition key in IAM policies to allow or deny batch operations independently from single-case operations. If you provide a value for performedBy.userArn, you must also have DescribeUser permission on the ARN of the user that you provide. Endpoints: See Connect Customer endpoints and quotas.
    /// </remarks>
    public Task<BatchCreateRelatedItemResponse> BatchCreateRelatedItem(BatchCreateRelatedItemRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/cases:batchCreateRelatedItem"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchCreateRelatedItemResponse>(),
            BatchCreateRelatedItemError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Calculated Attribute For Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetCalculatedAttributeForProfileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetCalculatedAttributeForProfileApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch the possible attribute values given the attribute name.
    /// </remarks>
    public Task<BatchGetCalculatedAttributeForProfileResponse> BatchGetCalculatedAttributeForProfile(BatchGetCalculatedAttributeForProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary(
                "/domains/{DomainName}/calculated-attributes/{CalculatedAttributeName}/batch-get-for-profiles"),
            [
                new TemplateParam("CalculatedAttributeName", request.CalculatedAttributeName),
                new TemplateParam("DomainName", request.DomainName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetCalculatedAttributeForProfileResponse>(),
            BatchGetCalculatedAttributeForProfileApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Case Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetCaseRuleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetCaseRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a batch of case rules. In the Connect Customer admin website, case rules are known as case field conditions. For more information about case field conditions, see Add case field conditions to a case template.
    /// </remarks>
    public Task<BatchGetCaseRuleResponse> BatchGetCaseRule(BatchGetCaseRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/rules-batch"),
            [new TemplateParam("domainId", request.DomainId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetCaseRuleResponse>(),
            BatchGetCaseRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Field
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetFieldResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetFieldError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the description for the list of fields in the request parameters.
    /// </remarks>
    public Task<BatchGetFieldResponse> BatchGetField(BatchGetFieldRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/fields-batch"),
            [new TemplateParam("domainId", request.DomainId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetFieldResponse>(),
            BatchGetFieldError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Flow Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetFlowAssociationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetFlowAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve the flow associations for the given resources.
    /// </remarks>
    public Task<BatchGetFlowAssociationResponse> BatchGetFlowAssociation(BatchGetFlowAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/flow-associations-batch/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetFlowAssociationResponse>(),
            BatchGetFlowAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetProfileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetProfileApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a batch of profiles.
    /// </remarks>
    public Task<BatchGetProfileResponse> BatchGetProfile(BatchGetProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/batch-get-profiles"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetProfileResponse>(),
            BatchGetProfileApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Put Field Options
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchPutFieldOptionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchPutFieldOptionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates and updates a set of field options for a single select field in a Cases domain.
    /// </remarks>
    public Task<BatchPutFieldOptionsResponse> BatchPutFieldOptions(BatchPutFieldOptionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/fields/{fieldId}/options"),
            [new TemplateParam("domainId", request.DomainId), new TemplateParam("fieldId", request.FieldId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchPutFieldOptionsResponse>(),
            BatchPutFieldOptionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Update Case
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchUpdateCaseResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchUpdateCaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates fields on multiple cases in a single request. All cases must belong to the same domain. Set the title, status, and customer ID through the top-level title, status, and customerId parameters, and set other fields through the fields array. Each case is processed independently. If some cases fail, the remaining cases are still updated. To determine whether individual cases failed, inspect the failedCases array in the response. The entire request fails, and no cases are updated, in the following cases: The specified domain doesn't exist. A reference ID doesn't match any case in the domain. The request contains duplicate case IDs. The request doesn't specify any update. Provide at least one entry in fields, or a title, status, or customerId. A field identifier in fields doesn't resolve to a field in the domain, for example, an unknown field name. A field name contains a pipe (|) or comma (,) character. fields includes title, status, or customerId. This operation uses the same IAM action as UpdateCase (cases:UpdateCase). You can use the cases:IsBatchAction condition key in IAM policies to allow or deny batch operations independently from single-case operations. If you provide a v
    /// </remarks>
    public Task<BatchUpdateCaseResponse> BatchUpdateCase(BatchUpdateCaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/cases:batchUpdateCase"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchUpdateCaseResponse>(),
            BatchUpdateCaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Attached File
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAttachedFileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAttachedFileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an attached file for a completed voice contact by copying a recording from a source S3 URI into Connect Customer managed storage. Use this API to attach voice recordings to contacts for downstream processing such as conversational analytics. The AssociatedResourceArn must be the ARN of a completed voice contact, FileUseCaseType must be set to VOICE_RECORDING, and FileSourceUri must be a valid S3 URI. For example, you can call CreateContact, then CreateAttachedFile, then StartContactConversationalAnalyticsJob to create a contact, attach a recording, and run post-call analytics.
    /// </remarks>
    public Task<CreateAttachedFileResponse> CreateAttachedFile(CreateAttachedFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/attached-files/{InstanceId}/files"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("associatedResourceArn", request.AssociatedResourceArn)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAttachedFileResponse>(),
            CreateAttachedFileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Auth Code
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAuthCodeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAuthCodeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an authorization code for the specified Connect Customer instance. The authorization code can be used to establish a session with scoped permissions defined by the specified scope parameters.
    /// </remarks>
    public Task<CreateAuthCodeResponse> CreateAuthCode(CreateAuthCodeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/auth/code/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAuthCodeResponse>(),
            CreateAuthCodeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Push Notification Registration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePushNotificationRegistrationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePushNotificationRegistrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates registration for a device token and a chat contact to receive real-time push notifications. For more information about push notifications, see Set up push notifications in Connect Customer for mobile chat in the Connect Customer Administrator Guide.
    /// </remarks>
    public Task<CreatePushNotificationRegistrationResponse> CreatePushNotificationRegistration(CreatePushNotificationRegistrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/push-notification/{InstanceId}/registrations"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePushNotificationRegistrationResponse>(),
            CreatePushNotificationRegistrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Segment Estimate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateSegmentEstimateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSegmentEstimateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a segment estimate query.
    /// </remarks>
    public Task<CreateSegmentEstimateResponse> CreateSegmentEstimate(CreateSegmentEstimateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/segment-estimates"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSegmentEstimateResponse>(),
            CreateSegmentEstimateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Segment Snapshot
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateSegmentSnapshotResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSegmentSnapshotError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Triggers a job to export a segment to a specified destination.
    /// </remarks>
    public Task<CreateSegmentSnapshotResponse> CreateSegmentSnapshot(CreateSegmentSnapshotRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/segments/{SegmentDefinitionName}/snapshots"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("SegmentDefinitionName", request.SegmentDefinitionName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSegmentSnapshotResponse>(),
            CreateSegmentSnapshotError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Vocabulary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateVocabularyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateVocabularyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a custom vocabulary associated with your Connect Customer instance. You can set a custom vocabulary to be your default vocabulary for a given language. Contact Lens for Connect Customer uses the default vocabulary in post-call and real-time contact analysis sessions for that language.
    /// </remarks>
    public Task<CreateVocabularyResponse> CreateVocabulary(CreateVocabularyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/vocabulary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateVocabularyResponse>(),
            CreateVocabularyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deactivate Evaluation Form
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeactivateEvaluationFormResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeactivateEvaluationFormError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deactivates an evaluation form in the specified Connect Customer instance. After a form is deactivated, it is no longer available for users to start new evaluations based on the form.
    /// </remarks>
    public Task<DeactivateEvaluationFormResponse> DeactivateEvaluationForm(DeactivateEvaluationFormRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/evaluation-forms/{InstanceId}/{EvaluationFormId}/deactivate"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EvaluationFormId", request.EvaluationFormId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeactivateEvaluationFormResponse>(),
            DeactivateEvaluationFormError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Campaign Channel Subtype Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCampaignChannelSubtypeConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the channel subtype config of a campaign. This API is idempotent.
    /// </remarks>
    public Task<string> DeleteCampaignChannelSubtypeConfig(DeleteCampaignChannelSubtypeConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/campaigns/{id}/channel-subtype-config"),
            [new TemplateParam("id", request.Id)],
            [new Param("channelSubtype", request.ChannelSubtype)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteCampaignChannelSubtypeConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Campaign Communication Time
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCampaignCommunicationTimeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the communication time config for a campaign. This API is idempotent.
    /// </remarks>
    public Task<string> DeleteCampaignCommunicationTime(DeleteCampaignCommunicationTimeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/campaigns/{id}/communication-time"),
            [new TemplateParam("id", request.Id)],
            [new Param("config", request.Config)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteCampaignCommunicationTimeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Campaign Entry Limits
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCampaignEntryLimitsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the entry limits config for a campaign. This API is idempotent.
    /// </remarks>
    public Task<string> DeleteCampaignEntryLimits(DeleteCampaignEntryLimitsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/campaigns/{id}/entry-limits"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteCampaignEntryLimitsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Push Notification Registration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePushNotificationRegistrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes registration for a device token and a chat contact.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeletePushNotificationRegistration(DeletePushNotificationRegistrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/push-notification/{InstanceId}/registrations/{RegistrationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("RegistrationId", request.RegistrationId),
            ],
            [new Param("contactId", request.ContactId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeletePushNotificationRegistrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteSessionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a session for the specified Connect Customer instance.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteSession(DeleteSessionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/auth/sessions/{InstanceId}/{SessionId}"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("SessionId", request.SessionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteSessionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Vocabulary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteVocabularyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteVocabularyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the vocabulary that has the given identifier.
    /// </remarks>
    public Task<DeleteVocabularyResponse> DeleteVocabulary(DeleteVocabularyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/vocabulary-remove/{InstanceId}/{VocabularyId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("VocabularyId", request.VocabularyId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteVocabularyResponse>(),
            DeleteVocabularyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Authentication Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeAuthenticationProfileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeAuthenticationProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. To request access to this API, contact Amazon Web Services Support. Describes the target authentication profile.
    /// </remarks>
    public Task<DescribeAuthenticationProfileResponse> DescribeAuthenticationProfile(DescribeAuthenticationProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/authentication-profiles/{InstanceId}/{AuthenticationProfileId}"),
            [
                new TemplateParam("AuthenticationProfileId", request.AuthenticationProfileId),
                new TemplateParam("InstanceId", request.InstanceId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAuthenticationProfileResponse>(),
            DescribeAuthenticationProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe User Hierarchy Structure
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeUserHierarchyStructureResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeUserHierarchyStructureError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the hierarchy structure of the specified Connect Customer instance.
    /// </remarks>
    public Task<DescribeUserHierarchyStructureResponse> DescribeUserHierarchyStructure(DescribeUserHierarchyStructureRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/user-hierarchy-structure/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeUserHierarchyStructureResponse>(),
            DescribeUserHierarchyStructureError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Vocabulary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeVocabularyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeVocabularyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the specified vocabulary.
    /// </remarks>
    public Task<DescribeVocabularyResponse> DescribeVocabulary(DescribeVocabularyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/vocabulary/{InstanceId}/{VocabularyId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("VocabularyId", request.VocabularyId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeVocabularyResponse>(),
            DescribeVocabularyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Detect Profile Object Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DetectProfileObjectTypeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DetectProfileObjectTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The process of detecting profile object type mapping by using given objects.
    /// </remarks>
    public Task<DetectProfileObjectTypeResponse> DetectProfileObjectType(DetectProfileObjectTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/detect/object-types"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DetectProfileObjectTypeResponse>(),
            DetectProfileObjectTypeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Approved Origin
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateApprovedOriginError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Revokes access to integrated applications from Connect Customer.
    /// </remarks>
    public Task<string> DisassociateApprovedOrigin(DisassociateApprovedOriginRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/approved-origin"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("origin", request.Origin), new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DisassociateApprovedOriginError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Bot
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateBotError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Revokes authorization from the specified instance to access the specified Amazon Lex or Amazon Lex V2 bot.
    /// </remarks>
    public Task<string> DisassociateBot(DisassociateBotRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/bot"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            DisassociateBotError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Email Address Alias
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateEmailAddressAliasError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes the alias association between two email addresses in an Connect Customer instance. After disassociation, emails sent to the former alias email address are no longer forwarded to the primary email address. Both email addresses continue to exist independently and can receive emails directly. Use cases Following are common uses cases for this API: Department separation: Remove alias relationships when splitting a consolidated support queue back into separate department-specific queues. Email address retirement: Cleanly remove forwarding relationships before decommissioning old email addresses. Organizational restructuring: Reconfigure email routing when business processes change and aliases are no longer needed. Important things to know Concurrent operations: This API uses distributed locking, so concurrent operations on the same email addresses may be temporarily blocked. Emails sent to the former alias address are still delivered directly to that address if it exists. You do not need to delete the email addresses after disassociation. Both addresses remain active independently. After a successful disassociation, you can immediately create a new alias relationship with the sa
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DisassociateEmailAddressAlias(DisassociateEmailAddressAliasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/email-addresses/{InstanceId}/{EmailAddressId}/disassociate-alias"),
            [
                new TemplateParam("EmailAddressId", request.EmailAddressId),
                new TemplateParam("InstanceId", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateEmailAddressAliasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Hours Of Operations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateHoursOfOperationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates a set of hours of operations with another hours of operation. For more information about inheriting overrides from parent hours of operation, see Hours of operation overrides in the Administrator Guide.
    /// </remarks>
    public Task<string> DisassociateHoursOfOperations(DisassociateHoursOfOperationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/hours-of-operations/{InstanceId}/{HoursOfOperationId}/disassociate-hours"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("HoursOfOperationId", request.HoursOfOperationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            DisassociateHoursOfOperationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Lambda Function
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateLambdaFunctionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Remove the Lambda function from the dropdown options available in the relevant flow blocks.
    /// </remarks>
    public Task<string> DisassociateLambdaFunction(DisassociateLambdaFunctionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/lambda-function"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("functionArn", request.FunctionArn), new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DisassociateLambdaFunctionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Lex Bot
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateLexBotError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Revokes authorization from the specified instance to access the specified Amazon Lex bot.
    /// </remarks>
    public Task<string> DisassociateLexBot(DisassociateLexBotRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/lex-bot"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("botName", request.BotName),
                new Param("lexRegion", request.LexRegion),
                new Param("clientToken", request.ClientToken),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DisassociateLexBotError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Queue Email Addresses
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateQueueEmailAddressesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes the association between a set of email addresses and a queue. After disassociation, agents will no longer be able to select these email addresses as "From" addresses when replying to inbound email contacts or initiating outbound email contacts in this queue. Important things to know Agents will no longer see these email addresses in their "From" address selection options for this queue. The email addresses themselves are not deleted from the instance, only their availability for agent selection in this queue is removed. Changes take effect immediately and will affect the agent experience in the Contact Control Panel (CCP).
    /// </remarks>
    public Task<string> DisassociateQueueEmailAddresses(DisassociateQueueEmailAddressesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/queues/{InstanceId}/{QueueId}/disassociate-email-addresses"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("QueueId", request.QueueId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            DisassociateQueueEmailAddressesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Queue Quick Connects
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateQueueQuickConnectsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates a set of quick connects from a queue.
    /// </remarks>
    public Task<string> DisassociateQueueQuickConnects(DisassociateQueueQuickConnectsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/queues/{InstanceId}/{QueueId}/disassociate-quick-connects"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("QueueId", request.QueueId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            DisassociateQueueQuickConnectsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Routing Profile Queues
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateRoutingProfileQueuesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates a set of queues from a routing profile. Up to 10 queue references can be disassociated in a single API call. More than 10 queue references results in a single call results in an InvalidParameterException.
    /// </remarks>
    public Task<string> DisassociateRoutingProfileQueues(DisassociateRoutingProfileQueuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/routing-profiles/{InstanceId}/{RoutingProfileId}/disassociate-queues"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("RoutingProfileId", request.RoutingProfileId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            DisassociateRoutingProfileQueuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Security Key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateSecurityKeyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Deletes the specified security key.
    /// </remarks>
    public Task<string> DisassociateSecurityKey(DisassociateSecurityKeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/security-key/{AssociationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("AssociationId", request.AssociationId),
            ],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DisassociateSecurityKeyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Security Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateSecurityProfilesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates a security profile attached to a Q in Connect AI Agent Entity in an Amazon Connect instance.
    /// </remarks>
    public Task<string> DisassociateSecurityProfiles(DisassociateSecurityProfilesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/disassociate-security-profiles/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            DisassociateSecurityProfilesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate User Proficiencies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateUserProficienciesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates a set of proficiencies from a user.
    /// </remarks>
    public Task<string> DisassociateUserProficiencies(DisassociateUserProficienciesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/users/{InstanceId}/{UserId}/disassociate-proficiencies"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("UserId", request.UserId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            DisassociateUserProficienciesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DisassociateWorkspaceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateWorkspaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes the association between a workspace and one or more users or routing profiles.
    /// </remarks>
    public Task<DisassociateWorkspaceResponse> DisassociateWorkspace(DisassociateWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{InstanceId}/{WorkspaceId}/disassociate"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("WorkspaceId", request.WorkspaceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DisassociateWorkspaceResponse>(),
            DisassociateWorkspaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Evaluate Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="EvaluateSessionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Evaluates a specified session based on audio data accumulated during a streaming Amazon Connect Voice ID call.
    /// </remarks>
    public Task EvaluateSession(EvaluateSessionOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Tertiary("/#EvaluateSession"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            EvaluateSessionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Campaign State
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCampaignStateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCampaignStateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get state of a campaign for the specified Amazon Connect account.
    /// </remarks>
    public Task<GetCampaignStateResponse> GetCampaignState(GetCampaignStateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/campaigns/{id}/state"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCampaignStateResponse>(),
            GetCampaignStateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Campaign State
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCampaignStateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCampaignState1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get state of a campaign for the specified Amazon Connect account.
    /// </remarks>
    public Task<GetCampaignStateResponse> GetCampaignState1(GetCampaignState1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/campaigns/{id}/state"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCampaignStateResponse>(),
            GetCampaignState1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Campaign State Batch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCampaignStateBatchResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCampaignStateBatchError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get state of campaigns for the specified Amazon Connect account.
    /// </remarks>
    public Task<GetCampaignStateBatchResponse> GetCampaignStateBatch(GetCampaignStateBatchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/campaigns-state"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetCampaignStateBatchResponse>(),
            GetCampaignStateBatchError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Campaign State Batch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCampaignStateBatchResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCampaignStateBatch1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get state of campaigns for the specified Amazon Connect account.
    /// </remarks>
    public Task<GetCampaignStateBatchResponse> GetCampaignStateBatch1(GetCampaignStateBatch1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/campaigns-state"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetCampaignStateBatchResponse>(),
            GetCampaignStateBatch1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Case Audit Events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCaseAuditEventsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCaseAuditEventsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the audit history about a specific case if it exists.
    /// </remarks>
    public Task<GetCaseAuditEventsResponse> GetCaseAuditEvents(GetCaseAuditEventsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/cases/{caseId}/audit-history"),
            [new TemplateParam("caseId", request.CaseId), new TemplateParam("domainId", request.DomainId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetCaseAuditEventsResponse>(),
            GetCaseAuditEventsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Case Event Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCaseEventConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCaseEventConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the case event publishing configuration.
    /// </remarks>
    public Task<GetCaseEventConfigurationResponse> GetCaseEventConfiguration(GetCaseEventConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/case-event-configuration"),
            [new TemplateParam("domainId", request.DomainId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<GetCaseEventConfigurationResponse>(),
            GetCaseEventConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Cross Region Routing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCrossRegionRoutingResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCrossRegionRoutingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the current cross-region routing configuration for an Amazon Connect Global Resiliency instance enabled for global routing. This operation returns whether cross-region routing is currently enabled or disabled (isolated) for the instance. This operation is available only for Amazon Connect Global Resiliency instances enabled for global routing.
    /// </remarks>
    public Task<GetCrossRegionRoutingResponse> GetCrossRegionRouting(GetCrossRegionRoutingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cross-region-routing/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCrossRegionRoutingResponse>(),
            GetCrossRegionRoutingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Effective Hours Of Operations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetEffectiveHoursOfOperationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEffectiveHoursOfOperationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the hours of operations with the effective override applied.
    /// </remarks>
    public Task<GetEffectiveHoursOfOperationsResponse> GetEffectiveHoursOfOperations(GetEffectiveHoursOfOperationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/effective-hours-of-operations/{InstanceId}/{HoursOfOperationId}"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("HoursOfOperationId", request.HoursOfOperationId),
            ],
            [new Param("fromDate", request.FromDate), new Param("toDate", request.ToDate)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEffectiveHoursOfOperationsResponse>(),
            GetEffectiveHoursOfOperationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Evaluation Form Validation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetEvaluationFormValidationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEvaluationFormValidationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the status and results of a validation process started by StartEvaluationFormValidation. Returns the current execution status (IN_PROGRESS, COMPLETED, or FAILED), the validated form version, and when completed, a list of findings that identify structural issues and quality improvements for the evaluation form, and may include suggested fixes. If the validation failed, a reason is provided indicating the cause of the failure.
    /// </remarks>
    public Task<GetEvaluationFormValidationResponse> GetEvaluationFormValidation(GetEvaluationFormValidationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/evaluation-forms/{InstanceId}/{EvaluationFormId}/validation-results"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EvaluationFormId", request.EvaluationFormId),
            ],
            [new Param("version", request.Version)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEvaluationFormValidationResponse>(),
            GetEvaluationFormValidationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Matches
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetMatchesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMatchesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Before calling this API, use CreateDomain or UpdateDomain to enable identity resolution: set Matching to true. GetMatches returns potentially matching profiles, based on the results of the latest run of a machine learning process. The process of matching duplicate profiles. If Matching = true, Amazon Connect Customer Profiles starts a weekly batch process called Identity Resolution Job. If you do not specify a date and time for Identity Resolution Job to run, by default it runs every Saturday at 12AM UTC to detect duplicate profiles in your domains. After the Identity Resolution Job completes, use the GetMatches API to return and review the results. Or, if you have configured ExportingConfig in the MatchingRequest, you can download the results from S3. Amazon Connect uses the following profile attributes to identify matches: PhoneNumber HomePhoneNumber BusinessPhoneNumber MobilePhoneNumber EmailAddress PersonalEmailAddress BusinessEmailAddress FullName For example, two or more profiles—with spelling mistakes such as John Doe and Jhn Doe, or different casing email addresses such as JOHN_DOE@ANYCOMPANY.COM and johndoe@anycompany.com, or different phone number formats such as 555-010-
    /// </remarks>
    public Task<GetMatchesResponse> GetMatches(GetMatchesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/matches"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("next-token", request.NextToken), new Param("max-results", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetMatchesResponse>(),
            GetMatchesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Merge Cases Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetMergeCasesStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMergeCasesStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the merge status of a case. Use this operation to track a merge that you started with StartMergeCases, or to check whether a case is part of a merge before you modify it. The operation returns the following, depending on the case: For the primary case or the secondary case of a merge that is running, it returns IN_PROGRESS. For a case that was merged into another case as the secondary case, it returns COMPLETED. For any other case, it returns a ResourceNotFoundException. This includes the primary case after its merge finishes. Endpoints: See Connect Customer endpoints and quotas.
    /// </remarks>
    public Task<GetMergeCasesStatusResponse> GetMergeCasesStatus(GetMergeCasesStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/cases/{caseId}/merge-status"),
            [new TemplateParam("domainId", request.DomainId), new TemplateParam("caseId", request.CaseId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<GetMergeCasesStatusResponse>(),
            GetMergeCasesStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Object Type Attribute Statistics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetObjectTypeAttributeStatisticsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetObjectTypeAttributeStatisticsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The GetObjectTypeAttributeValues API delivers statistical insights about attributes within a specific object type, but is exclusively available for domains with data store enabled. This API performs daily calculations to provide statistical information about your attribute values, helping you understand patterns and trends in your data. The statistical calculations are performed once per day, providing a consistent snapshot of your attribute data characteristics. You'll receive null values in two scenarios: During the first period after enabling data vault (unless a calculation cycle occurs, which happens once daily). For attributes that don't contain numeric values.
    /// </remarks>
    public Task<GetObjectTypeAttributeStatisticsResponse> GetObjectTypeAttributeStatistics(GetObjectTypeAttributeStatisticsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary(
                "/domains/{DomainName}/object-types/{ObjectTypeName}/attributes/{AttributeName}/statistics"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("ObjectTypeName", request.ObjectTypeName),
                new TemplateParam("AttributeName", request.AttributeName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<GetObjectTypeAttributeStatisticsResponse>(),
            GetObjectTypeAttributeStatisticsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Profile History Record
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetProfileHistoryRecordResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetProfileHistoryRecordError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a history record for a specific profile, for a specific domain.
    /// </remarks>
    public Task<GetProfileHistoryRecordResponse> GetProfileHistoryRecord(GetProfileHistoryRecordRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/profiles/{ProfileId}/history-records/{Id}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("ProfileId", request.ProfileId),
                new TemplateParam("Id", request.Id),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetProfileHistoryRecordResponse>(),
            GetProfileHistoryRecordError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Profile Recommendations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetProfileRecommendationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetProfileRecommendationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetches the recommendations for a profile in the input Customer Profiles domain. Fetches all the profile recommendations
    /// </remarks>
    public Task<GetProfileRecommendationsResponse> GetProfileRecommendations(GetProfileRecommendationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/profiles/{ProfileId}/recommendations"),
            [new TemplateParam("DomainName", request.DomainName), new TemplateParam("ProfileId", request.ProfileId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetProfileRecommendationsResponse>(),
            GetProfileRecommendationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Prompt File
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPromptFileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPromptFileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the prompt file.
    /// </remarks>
    public Task<GetPromptFileResponse> GetPromptFile(GetPromptFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/prompts/{InstanceId}/{PromptId}/file"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("PromptId", request.PromptId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPromptFileResponse>(),
            GetPromptFileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Segment Estimate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSegmentEstimateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSegmentEstimateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the result of a segment estimate query.
    /// </remarks>
    public Task<GetSegmentEstimateResponse> GetSegmentEstimate(GetSegmentEstimateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/segment-estimates/{EstimateId}"),
            [new TemplateParam("DomainName", request.DomainName), new TemplateParam("EstimateId", request.EstimateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSegmentEstimateResponse>(),
            GetSegmentEstimateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Segment Membership
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSegmentMembershipResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSegmentMembershipError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Determines if the given profiles are within a segment.
    /// </remarks>
    public Task<GetSegmentMembershipResponse> GetSegmentMembership(GetSegmentMembershipRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/segments/{SegmentDefinitionName}/membership"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("SegmentDefinitionName", request.SegmentDefinitionName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetSegmentMembershipResponse>(),
            GetSegmentMembershipError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Segment Snapshot
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSegmentSnapshotResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSegmentSnapshotError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve the latest status of a segment snapshot.
    /// </remarks>
    public Task<GetSegmentSnapshotResponse> GetSegmentSnapshot(GetSegmentSnapshotRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/segments/{SegmentDefinitionName}/snapshots/{SnapshotId}"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("SegmentDefinitionName", request.SegmentDefinitionName),
                new TemplateParam("SnapshotId", request.SnapshotId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSegmentSnapshotResponse>(),
            GetSegmentSnapshotError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Similar Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSimilarProfilesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSimilarProfilesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a set of profiles that belong to the same matching group using the matchId or profileId. You can also specify the type of matching that you want for finding similar profiles using either RULE_BASED_MATCHING or ML_BASED_MATCHING.
    /// </remarks>
    public Task<GetSimilarProfilesResponse> GetSimilarProfiles(GetSimilarProfilesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/matches"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("next-token", request.NextToken), new Param("max-results", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetSimilarProfilesResponse>(),
            GetSimilarProfilesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Test Case Execution Summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetTestCaseExecutionSummaryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTestCaseExecutionSummaryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves an overview of a test execution that includes the status of the execution, start and end time, and observation summary.
    /// </remarks>
    public Task<GetTestCaseExecutionSummaryResponse> GetTestCaseExecutionSummary(GetTestCaseExecutionSummaryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/test-cases/{InstanceId}/{TestCaseId}/{TestCaseExecutionId}/summary"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("TestCaseId", request.TestCaseId),
                new TemplateParam("TestCaseExecutionId", request.TestCaseExecutionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetTestCaseExecutionSummaryResponse>(),
            GetTestCaseExecutionSummaryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Traffic Distribution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetTrafficDistributionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTrafficDistributionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the current traffic distribution for a given traffic distribution group.
    /// </remarks>
    public Task<GetTrafficDistributionResponse> GetTrafficDistribution(GetTrafficDistributionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/traffic-distribution/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetTrafficDistributionResponse>(),
            GetTrafficDistributionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Upload Job Path
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetUploadJobPathResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetUploadJobPathError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API retrieves the pre-signed URL and client token for uploading the file associated with the upload job.
    /// </remarks>
    public Task<GetUploadJobPathResponse> GetUploadJobPath(GetUploadJobPathRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/upload-jobs/{JobId}/path"),
            [new TemplateParam("DomainName", request.DomainName), new TemplateParam("JobId", request.JobId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetUploadJobPathResponse>(),
            GetUploadJobPathError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Workflow Steps
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetWorkflowStepsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWorkflowStepsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get granular list of steps in workflow.
    /// </remarks>
    public Task<GetWorkflowStepsResponse> GetWorkflowSteps(GetWorkflowStepsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/workflows/{WorkflowId}/steps"),
            [new TemplateParam("DomainName", request.DomainName), new TemplateParam("WorkflowId", request.WorkflowId)],
            [new Param("next-token", request.NextToken), new Param("max-results", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWorkflowStepsResponse>(),
            GetWorkflowStepsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Analytics Data Lake Data Sets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAnalyticsDataLakeDataSetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAnalyticsDataLakeDataSetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the data lake datasets available to associate with for a given Connect Customer instance.
    /// </remarks>
    public Task<ListAnalyticsDataLakeDataSetsResponse> ListAnalyticsDataLakeDataSets(ListAnalyticsDataLakeDataSetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analytics-data/instance/{InstanceId}/datasets"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAnalyticsDataLakeDataSetsResponse>(),
            ListAnalyticsDataLakeDataSetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Approved Origins
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListApprovedOriginsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListApprovedOriginsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Returns a paginated list of all approved origins associated with the instance.
    /// </remarks>
    public Task<ListApprovedOriginsResponse> ListApprovedOrigins(ListApprovedOriginsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/approved-origins"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListApprovedOriginsResponse>(),
            ListApprovedOriginsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Authentication Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAuthenticationProfilesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAuthenticationProfilesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. To request access to this API, contact Amazon Web Services Support. Provides summary information about the authentication profiles in a specified Connect Customer instance.
    /// </remarks>
    public Task<ListAuthenticationProfilesResponse> ListAuthenticationProfiles(ListAuthenticationProfilesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/authentication-profiles-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAuthenticationProfilesResponse>(),
            ListAuthenticationProfilesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Bots
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListBotsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListBotsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. For the specified version of Amazon Lex, returns a paginated list of all the Amazon Lex bots currently associated with the instance. Use this API to return both Amazon Lex V1 and V2 bots.
    /// </remarks>
    public Task<ListBotsResponse> ListBots(ListBotsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/bots"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("lexVersion", request.LexVersion),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListBotsResponse>(),
            ListBotsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Campaigns
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCampaignsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCampaignsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides summary information about the campaigns under the specified Amazon Connect account.
    /// </remarks>
    public Task<ListCampaignsResponse> ListCampaigns(ListCampaignsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/campaigns-summary"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListCampaignsResponse>(),
            ListCampaignsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Campaigns
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCampaignsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCampaigns1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides summary information about the campaigns under the specified Amazon Connect account.
    /// </remarks>
    public Task<ListCampaignsResponse> ListCampaigns1(ListCampaigns1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/campaigns-summary"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListCampaignsResponse>(),
            ListCampaigns1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Case Rules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCaseRulesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCaseRulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all case rules in a Cases domain. In the Connect Customer admin website, case rules are known as case field conditions. For more information about case field conditions, see Add case field conditions to a case template.
    /// </remarks>
    public Task<ListCaseRulesResponse> ListCaseRules(ListCaseRulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/rules-list/"),
            [new TemplateParam("domainId", request.DomainId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListCaseRulesResponse>(),
            ListCaseRulesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Cases For Contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCasesForContactResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCasesForContactError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists cases for a given contact.
    /// </remarks>
    public Task<ListCasesForContactResponse> ListCasesForContact(ListCasesForContactRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/list-cases-for-contact"),
            [new TemplateParam("domainId", request.DomainId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListCasesForContactResponse>(),
            ListCasesForContactError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Child Hours Of Operations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListChildHoursOfOperationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListChildHoursOfOperationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides information about the child hours of operations for the specified parent hours of operation. For more information about child hours of operations, see Link overrides from different hours of operation in the Administrator Guide.
    /// </remarks>
    public Task<ListChildHoursOfOperationsResponse> ListChildHoursOfOperations(ListChildHoursOfOperationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/hours-of-operations/{InstanceId}/{HoursOfOperationId}/hours"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("HoursOfOperationId", request.HoursOfOperationId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListChildHoursOfOperationsResponse>(),
            ListChildHoursOfOperationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Contact Flow Aliases
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListContactFlowAliasesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListContactFlowAliasesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the aliases associated with a flow, including the version that each alias points to.
    /// </remarks>
    public Task<ListContactFlowAliasesResponse> ListContactFlowAliases(ListContactFlowAliasesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-flows/{InstanceId}/{ContactFlowId}/aliases"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowId", request.ContactFlowId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListContactFlowAliasesResponse>(),
            ListContactFlowAliasesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Contact Flow Module Aliases
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListContactFlowModuleAliasesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListContactFlowModuleAliasesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all aliases associated with a contact flow module, showing their current version mappings and metadata.
    /// </remarks>
    public Task<ListContactFlowModuleAliasesResponse> ListContactFlowModuleAliases(ListContactFlowModuleAliasesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-flow-modules/{InstanceId}/{ContactFlowModuleId}/aliases"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("ContactFlowModuleId", request.ContactFlowModuleId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListContactFlowModuleAliasesResponse>(),
            ListContactFlowModuleAliasesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Contact Flow Modules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListContactFlowModulesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListContactFlowModulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides information about the flow modules for the specified Connect Customer instance.
    /// </remarks>
    public Task<ListContactFlowModulesResponse> ListContactFlowModules(ListContactFlowModulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-flow-modules-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("state", request.State),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListContactFlowModulesResponse>(),
            ListContactFlowModulesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Default Vocabularies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDefaultVocabulariesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDefaultVocabulariesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the default vocabularies for the specified Connect Customer instance.
    /// </remarks>
    public Task<ListDefaultVocabulariesResponse> ListDefaultVocabularies(ListDefaultVocabulariesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/default-vocabulary-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListDefaultVocabulariesResponse>(),
            ListDefaultVocabulariesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Entity Security Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListEntitySecurityProfilesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListEntitySecurityProfilesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all security profiles attached to a Q in Connect AIAgent Entity in an Amazon Connect instance.
    /// </remarks>
    public Task<ListEntitySecurityProfilesResponse> ListEntitySecurityProfiles(ListEntitySecurityProfilesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/entity-security-profiles-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListEntitySecurityProfilesResponse>(),
            ListEntitySecurityProfilesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Evaluation Form AIVersions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListEvaluationFormAiVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListEvaluationFormAiVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the available AI versions for evaluation forms in the specified Connect Customer instance.
    /// </remarks>
    public Task<ListEvaluationFormAiVersionsResponse> ListEvaluationFormAiVersions(ListEvaluationFormAiVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instances/{InstanceId}/evaluation-form-ai-versions"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("contactInteractionType", request.ContactInteractionType),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEvaluationFormAiVersionsResponse>(),
            ListEvaluationFormAiVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Field Options
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListFieldOptionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFieldOptionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all of the field options for a field identifier in the domain.
    /// </remarks>
    public Task<ListFieldOptionsResponse> ListFieldOptions(ListFieldOptionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/fields/{fieldId}/options-list"),
            [new TemplateParam("domainId", request.DomainId), new TemplateParam("fieldId", request.FieldId)],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("values", request.Values),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListFieldOptionsResponse>(),
            ListFieldOptionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Fields
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListFieldsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFieldsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all fields in a Cases domain.
    /// </remarks>
    public Task<ListFieldsResponse> ListFields(ListFieldsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/fields-list"),
            [new TemplateParam("domainId", request.DomainId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListFieldsResponse>(),
            ListFieldsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Flow Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListFlowAssociationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFlowAssociationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List the flow association based on the filters.
    /// </remarks>
    public Task<ListFlowAssociationsResponse> ListFlowAssociations(ListFlowAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/flow-associations-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("ResourceType", request.ResourceType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListFlowAssociationsResponse>(),
            ListFlowAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instance Storage Configs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListInstanceStorageConfigsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListInstanceStorageConfigsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Returns a paginated list of storage configs for the identified instance and resource type.
    /// </remarks>
    public Task<ListInstanceStorageConfigsResponse> ListInstanceStorageConfigs(ListInstanceStorageConfigsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/storage-configs"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("resourceType", request.ResourceType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListInstanceStorageConfigsResponse>(),
            ListInstanceStorageConfigsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Lambda Functions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListLambdaFunctionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListLambdaFunctionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Returns a paginated list of all Lambda functions that display in the dropdown options in the relevant flow blocks.
    /// </remarks>
    public Task<ListLambdaFunctionsResponse> ListLambdaFunctions(ListLambdaFunctionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/lambda-functions"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListLambdaFunctionsResponse>(),
            ListLambdaFunctionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Layouts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListLayoutsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListLayoutsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all layouts in the given cases domain. Each list item is a condensed summary object of the layout.
    /// </remarks>
    public Task<ListLayoutsResponse> ListLayouts(ListLayoutsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/layouts-list"),
            [new TemplateParam("domainId", request.DomainId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListLayoutsResponse>(),
            ListLayoutsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Lex Bots
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListLexBotsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListLexBotsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Returns a paginated list of all the Amazon Lex V1 bots currently associated with the instance. To return both Amazon Lex V1 and V2 bots, use the ListBots API.
    /// </remarks>
    public Task<ListLexBotsResponse> ListLexBots(ListLexBotsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/lex-bots"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListLexBotsResponse>(),
            ListLexBotsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Phone Numbers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPhoneNumbersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPhoneNumbersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides information about the phone numbers for the specified Connect Customer instance. For more information about phone numbers, see Set Up Phone Numbers for Your Contact Center in the Connect Customer Administrator Guide. We recommend using ListPhoneNumbersV2 to return phone number types. ListPhoneNumbers doesn't support number types UIFN, SHARED, THIRD_PARTY_TF, and THIRD_PARTY_DID. While it returns numbers of those types, it incorrectly lists them as TOLL_FREE or DID. The phone number Arn value that is returned from each of the items in the PhoneNumberSummaryList cannot be used to tag phone number resources. It will fail with a ResourceNotFoundException. Instead, use the ListPhoneNumbersV2 API. It returns the new phone number ARN that can be used to tag phone number resources.
    /// </remarks>
    public Task<ListPhoneNumbersResponse> ListPhoneNumbers(ListPhoneNumbersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/phone-numbers-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("phoneNumberTypes", request.PhoneNumberTypes),
                new Param("phoneNumberCountryCodes", request.PhoneNumberCountryCodes),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPhoneNumbersResponse>(),
            ListPhoneNumbersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Prompts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPromptsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPromptsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides information about the prompts for the specified Connect Customer instance.
    /// </remarks>
    public Task<ListPromptsResponse> ListPrompts(ListPromptsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/prompts-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPromptsResponse>(),
            ListPromptsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Queues
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListQueuesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListQueuesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides information about the queues for the specified Connect Customer instance. If you do not specify a QueueTypes parameter, both standard and agent queues are returned. This might cause an unexpected truncation of results if you have more than 1000 agents and you limit the number of results of the API call in code. For more information about queues, see Queues: Standard and Agent in the Connect Customer Administrator Guide.
    /// </remarks>
    public Task<ListQueuesResponse> ListQueues(ListQueuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/queues-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("queueTypes", request.QueueTypes),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListQueuesResponse>(),
            ListQueuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Realtime Contact Analysis Segments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRealtimeContactAnalysisSegmentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRealtimeContactAnalysisSegmentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides a list of analysis segments for a real-time analysis session for voice. Voice data is retained for 24 hours. You must invoke this API during that time.
    /// </remarks>
    public Task<ListRealtimeContactAnalysisSegmentsResponse> ListRealtimeContactAnalysisSegments(ListRealtimeContactAnalysisSegmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.TertiaryAmazonConnectServiceOperationsApi("/realtime-contact-analysis/analysis-segments"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListRealtimeContactAnalysisSegmentsResponse>(),
            ListRealtimeContactAnalysisSegmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Recommender Recipes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRecommenderRecipesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRecommenderRecipesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of available recommender recipes that can be used to create recommenders.
    /// </remarks>
    public Task<ListRecommenderRecipesResponse> ListRecommenderRecipes(ListRecommenderRecipesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/recommender-recipes"),
            [],
            [new Param("max-results", request.MaxResults), new Param("next-token", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRecommenderRecipesResponse>(),
            ListRecommenderRecipesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Replication Findings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListReplicationFindingsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListReplicationFindingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists replication findings for resources of a specified resource type in a specified Connect Customer instance. A replication finding describes a single resource whose replication to one or more Regions is incomplete or has encountered an error. Results are returned in pages. This operation is available only for instances that are set up for Global Resiliency.
    /// </remarks>
    public Task<ListReplicationFindingsResponse> ListReplicationFindings(ListReplicationFindingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/replication-findings/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("resourceType", request.ResourceType),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListReplicationFindingsResponse>(),
            ListReplicationFindingsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Routing Profile Manual Assignment Queues
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRoutingProfileManualAssignmentQueuesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRoutingProfileManualAssignmentQueuesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the manual assignment queues associated with a routing profile. Use cases Following are common uses cases for this API: This API returns list of queues where contacts can be manually assigned or picked by an agent who has access to the Worklist app. The user can additionally filter on queues, if they have access to those queues (otherwise a invalid request exception will be thrown). For information about how manual contact assignment works in the agent workspace, see the Access the Worklist app in the Connect Customer agent workspace in the Connect Customer Administrator Guide. Important things to know This API only returns the manual assignment queues associated with a routing profile. Use the ListRoutingProfileQueues API to list the auto assignment queues for the routing profile. Endpoints: See Connect Customer endpoints and quotas.
    /// </remarks>
    public Task<ListRoutingProfileManualAssignmentQueuesResponse> ListRoutingProfileManualAssignmentQueues(ListRoutingProfileManualAssignmentQueuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/routing-profiles/{InstanceId}/{RoutingProfileId}/manual-assignment-queues"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("RoutingProfileId", request.RoutingProfileId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRoutingProfileManualAssignmentQueuesResponse>(),
            ListRoutingProfileManualAssignmentQueuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Routing Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRoutingProfilesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRoutingProfilesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides summary information about the routing profiles for the specified Connect Customer instance. For more information about routing profiles, see Routing Profiles and Create a Routing Profile in the Connect Customer Administrator Guide.
    /// </remarks>
    public Task<ListRoutingProfilesResponse> ListRoutingProfiles(ListRoutingProfilesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/routing-profiles-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRoutingProfilesResponse>(),
            ListRoutingProfilesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Security Keys
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSecurityKeysResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSecurityKeysError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. Returns a paginated list of all security keys associated with the instance.
    /// </remarks>
    public Task<ListSecurityKeysResponse> ListSecurityKeys(ListSecurityKeysRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/security-keys"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSecurityKeysResponse>(),
            ListSecurityKeysError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Security Profile AIAgents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSecurityProfileAiAgentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSecurityProfileAiAgentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of the allowed AI agents in a specific security profile.
    /// </remarks>
    public Task<ListSecurityProfileAiAgentsResponse> ListSecurityProfileAiAgents(ListSecurityProfileAiAgentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/security-profiles-ai-agents/{InstanceId}/{SecurityProfileId}"),
            [
                new TemplateParam("SecurityProfileId", request.SecurityProfileId),
                new TemplateParam("InstanceId", request.InstanceId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSecurityProfileAiAgentsResponse>(),
            ListSecurityProfileAiAgentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Security Profile Applications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSecurityProfileApplicationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSecurityProfileApplicationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of third-party applications or MCP Servers in a specific security profile.
    /// </remarks>
    public Task<ListSecurityProfileApplicationsResponse> ListSecurityProfileApplications(ListSecurityProfileApplicationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/security-profiles-applications/{InstanceId}/{SecurityProfileId}"),
            [
                new TemplateParam("SecurityProfileId", request.SecurityProfileId),
                new TemplateParam("InstanceId", request.InstanceId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSecurityProfileApplicationsResponse>(),
            ListSecurityProfileApplicationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Security Profile Flow Modules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSecurityProfileFlowModulesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSecurityProfileFlowModulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of Flow Modules an AI Agent can invoke as a tool
    /// </remarks>
    public Task<ListSecurityProfileFlowModulesResponse> ListSecurityProfileFlowModules(ListSecurityProfileFlowModulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/security-profiles-flow-modules/{InstanceId}/{SecurityProfileId}"),
            [
                new TemplateParam("SecurityProfileId", request.SecurityProfileId),
                new TemplateParam("InstanceId", request.InstanceId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSecurityProfileFlowModulesResponse>(),
            ListSecurityProfileFlowModulesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Security Profile Permissions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSecurityProfilePermissionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSecurityProfilePermissionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the permissions granted to a security profile. For information about security profiles, see Security Profiles in the Connect Customer Administrator Guide. For a mapping of the API name and user interface name of the security profile permissions, see List of security profile permissions.
    /// </remarks>
    public Task<ListSecurityProfilePermissionsResponse> ListSecurityProfilePermissions(ListSecurityProfilePermissionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/security-profiles-permissions/{InstanceId}/{SecurityProfileId}"),
            [
                new TemplateParam("SecurityProfileId", request.SecurityProfileId),
                new TemplateParam("InstanceId", request.InstanceId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSecurityProfilePermissionsResponse>(),
            ListSecurityProfilePermissionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Security Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSecurityProfilesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSecurityProfilesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides summary information about the security profiles for the specified Connect Customer instance. For more information about security profiles, see Security Profiles in the Connect Customer Administrator Guide. For a mapping of the API name and user interface name of the security profile permissions, see List of security profile permissions.
    /// </remarks>
    public Task<ListSecurityProfilesResponse> ListSecurityProfiles(ListSecurityProfilesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/security-profiles-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSecurityProfilesResponse>(),
            ListSecurityProfilesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Segment Subscription Events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSegmentSubscriptionEventsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSegmentSubscriptionEventsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the most recent membership events for a segment. Each event represents a profile that entered or exited the segment. This operation is paginated.
    /// </remarks>
    public Task<ListSegmentSubscriptionEventsResponse> ListSegmentSubscriptionEvents(ListSegmentSubscriptionEventsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/segment-definitions/{SegmentDefinitionName}/subscription-events"),
            [
                new TemplateParam("DomainName", request.DomainName),
                new TemplateParam("SegmentDefinitionName", request.SegmentDefinitionName),
            ],
            [new Param("max-results", request.MaxResults), new Param("next-token", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSegmentSubscriptionEventsResponse>(),
            ListSegmentSubscriptionEventsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListTemplatesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTemplatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all of the templates in a Cases domain. Each list item is a condensed summary object of the template. Other template APIs are: CreateTemplate DeleteTemplate GetTemplate UpdateTemplate
    /// </remarks>
    public Task<ListTemplatesResponse> ListTemplates(ListTemplatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/templates-list"),
            [new TemplateParam("domainId", request.DomainId)],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("status", request.Status),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListTemplatesResponse>(),
            ListTemplatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Test Case Execution Records
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListTestCaseExecutionRecordsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTestCaseExecutionRecordsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists detailed steps of test case execution that includes all observations along with actions taken and data associated in the specified Amazon Connect instance.
    /// </remarks>
    public Task<ListTestCaseExecutionRecordsResponse> ListTestCaseExecutionRecords(ListTestCaseExecutionRecordsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/test-cases/{InstanceId}/{TestCaseId}/{TestCaseExecutionId}/records"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("TestCaseId", request.TestCaseId),
                new TemplateParam("TestCaseExecutionId", request.TestCaseExecutionId),
            ],
            [
                new Param("status", request.Status),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListTestCaseExecutionRecordsResponse>(),
            ListTestCaseExecutionRecordsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Test Case Executions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListTestCaseExecutionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTestCaseExecutionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all test case executions and allows filtering by test case id, test case name, start time, end time or status of the execution for the specified Amazon Connect instance.
    /// </remarks>
    public Task<ListTestCaseExecutionsResponse> ListTestCaseExecutions(ListTestCaseExecutionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/test-case-executions/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [
                new Param("testCaseId", request.TestCaseId),
                new Param("testCaseName", request.TestCaseName),
                new Param("startTime", request.StartTime),
                new Param("endTime", request.EndTime),
                new Param("status", request.Status),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListTestCaseExecutionsResponse>(),
            ListTestCaseExecutionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Test Cases
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListTestCasesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTestCasesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the test cases present in the specific Amazon Connect instance.
    /// </remarks>
    public Task<ListTestCasesResponse> ListTestCases(ListTestCasesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/test-cases-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListTestCasesResponse>(),
            ListTestCasesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Traffic Distribution Groups
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListTrafficDistributionGroupsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTrafficDistributionGroupsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists traffic distribution groups.
    /// </remarks>
    public Task<ListTrafficDistributionGroupsResponse> ListTrafficDistributionGroups(ListTrafficDistributionGroupsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/traffic-distribution-groups"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("instanceId", request.InstanceId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListTrafficDistributionGroupsResponse>(),
            ListTrafficDistributionGroupsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List User Hierarchy Groups
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListUserHierarchyGroupsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListUserHierarchyGroupsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides summary information about the hierarchy groups for the specified Connect Customer instance. For more information about agent hierarchies, see Set Up Agent Hierarchies in the Connect Customer Administrator Guide.
    /// </remarks>
    public Task<ListUserHierarchyGroupsResponse> ListUserHierarchyGroups(ListUserHierarchyGroupsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/user-hierarchy-groups-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListUserHierarchyGroupsResponse>(),
            ListUserHierarchyGroupsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List User Proficiencies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListUserProficienciesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListUserProficienciesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists proficiencies associated with a user.
    /// </remarks>
    public Task<ListUserProficienciesResponse> ListUserProficiencies(ListUserProficienciesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/users/{InstanceId}/{UserId}/proficiencies"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("UserId", request.UserId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListUserProficienciesResponse>(),
            ListUserProficienciesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Users
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListUsersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListUsersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides summary information about the users for the specified Connect Customer instance.
    /// </remarks>
    public Task<ListUsersResponse> ListUsers(ListUsersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/users-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListUsersResponse>(),
            ListUsersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Opt Out Speaker
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OptOutSpeakerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Opts out a speaker from Voice ID. A speaker can be opted out regardless of whether or not they already exist in Voice ID. If they don't yet exist, a new speaker is created in an opted out state. If they already exist, their existing status is overridden and they are opted out. Enrollment and evaluation authentication requests are rejected for opted out speakers, and opted out speakers have no voice embeddings stored in Voice ID.
    /// </remarks>
    public Task OptOutSpeaker(OptOutSpeakerOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Tertiary("/#OptOutSpeaker"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            OptOutSpeakerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pause Campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PauseCampaignError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Pauses a campaign for the specified Amazon Connect account.
    /// </remarks>
    public Task<string> PauseCampaign(PauseCampaignRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/campaigns/{id}/pause"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            PauseCampaignError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pause Campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PauseCampaign1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Pauses a campaign for the specified Amazon Connect account.
    /// </remarks>
    public Task<string> PauseCampaign1(PauseCampaign1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/campaigns/{id}/pause"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            PauseCampaign1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Case Event Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutCaseEventConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds case event publishing configuration. For a complete list of fields you can add to the event message, see Create case fields in the Connect Customer Administrator Guide.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> PutCaseEventConfiguration(PutCaseEventConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/case-event-configuration"),
            [new TemplateParam("domainId", request.DomainId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            PutCaseEventConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Dial Request Batch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutDialRequestBatchResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutDialRequestBatchError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates dials requests for the specified campaign Amazon Connect account. This API is idempotent.
    /// </remarks>
    public Task<PutDialRequestBatchResponse> PutDialRequestBatch(PutDialRequestBatchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/campaigns/{id}/dial-requests"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutDialRequestBatchResponse>(),
            PutDialRequestBatchError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Outbound Request Batch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutOutboundRequestBatchResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutOutboundRequestBatchError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates outbound requests for the specified campaign Amazon Connect account. This API is idempotent.
    /// </remarks>
    public Task<PutOutboundRequestBatchResponse> PutOutboundRequestBatch(PutOutboundRequestBatchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/campaigns/{id}/outbound-requests"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutOutboundRequestBatchResponse>(),
            PutOutboundRequestBatchError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Profile Outbound Request Batch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutProfileOutboundRequestBatchResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutProfileOutboundRequestBatchError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Takes in a list of profile outbound requests to be placed as part of an outbound campaign. This API is idempotent.
    /// </remarks>
    public Task<PutProfileOutboundRequestBatchResponse> PutProfileOutboundRequestBatch(PutProfileOutboundRequestBatchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/campaigns/{id}/profile-outbound-requests"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutProfileOutboundRequestBatchResponse>(),
            PutProfileOutboundRequestBatchError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Replicate Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReplicateInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ReplicateInstanceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Replicates an Connect Customer instance in the specified Amazon Web Services Region and copies configuration information for Connect Customer resources across Amazon Web Services Regions. For more information about replicating an Connect Customer instance, see Create a replica of your existing Connect Customer instance in the Connect Customer Administrator Guide.
    /// </remarks>
    public Task<ReplicateInstanceResponse> ReplicateInstance(ReplicateInstanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/replicate"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ReplicateInstanceResponse>(),
            ReplicateInstanceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resume Campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ResumeCampaignError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops a campaign for the specified Amazon Connect account.
    /// </remarks>
    public Task<string> ResumeCampaign(ResumeCampaignRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/campaigns/{id}/resume"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            ResumeCampaignError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resume Campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ResumeCampaign1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops a campaign for the specified Amazon Connect account.
    /// </remarks>
    public Task<string> ResumeCampaign1(ResumeCampaign1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/campaigns/{id}/resume"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            ResumeCampaign1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Agent Statuses
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchAgentStatusesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchAgentStatusesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches AgentStatuses in an Connect Customer instance, with optional filtering.
    /// </remarks>
    public Task<SearchAgentStatusesResponse> SearchAgentStatuses(SearchAgentStatusesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-agent-statuses"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchAgentStatusesResponse>(),
            SearchAgentStatusesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search All Related Items
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchAllRelatedItemsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchAllRelatedItemsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches for related items across all cases within a domain. This is a global search operation that returns related items from multiple cases, unlike the case-specific SearchRelatedItems API. Use cases Following are common uses cases for this API: Find cases with similar issues across the domain. For example, search for all cases containing comments about "product defect" to identify patterns and existing solutions. Locate all cases associated with specific contacts or orders. For example, find all cases linked to a contactArn to understand the complete customer journey. Monitor SLA compliance across cases. For example, search for all cases with "Active" SLA status to prioritize remediation efforts. Important things to know This API returns case identifiers, not complete case objects. To retrieve full case details, you must make additional calls to the GetCase API for each returned case ID. This API searches across related items content, not case fields. Use the SearchCases API to search within case field values. Endpoints: See Connect Customer endpoints and quotas.
    /// </remarks>
    public Task<SearchAllRelatedItemsResponse> SearchAllRelatedItems(SearchAllRelatedItemsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/related-items-search"),
            [new TemplateParam("domainId", request.DomainId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchAllRelatedItemsResponse>(),
            SearchAllRelatedItemsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Cases
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchCasesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchCasesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches for cases within their associated Cases domain. Search results are returned as a paginated list of abridged case documents. For customer_id you must provide the full customer profile ARN in this format: arn:aws:profile:your AWS Region:your AWS account ID:domains/profiles domain name/profiles/profile ID.
    /// </remarks>
    public Task<SearchCasesResponse> SearchCases(SearchCasesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/cases-search"),
            [new TemplateParam("domainId", request.DomainId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchCasesResponse>(),
            SearchCasesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Contact Evaluations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchContactEvaluationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchContactEvaluationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches contact evaluations in an Connect Customer instance, with optional filtering. Use cases Following are common uses cases for this API: Find contact evaluations by using specific search criteria. Find contact evaluations that are tagged with a specific set of tags. Important things to know A Search operation, unlike a List operation, takes time to index changes to resource (create, update or delete). If you don't see updated information for recently changed contact evaluations, try calling the API again in a few seconds. Endpoints: See Connect Customer endpoints and quotas.
    /// </remarks>
    public Task<SearchContactEvaluationsResponse> SearchContactEvaluations(SearchContactEvaluationsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-contact-evaluations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchContactEvaluationsResponse>(),
            SearchContactEvaluationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Contact Flow Modules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchContactFlowModulesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchContactFlowModulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches the flow modules in an Connect Customer instance, with optional filtering.
    /// </remarks>
    public Task<SearchContactFlowModulesResponse> SearchContactFlowModules(SearchContactFlowModulesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-contact-flow-modules"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchContactFlowModulesResponse>(),
            SearchContactFlowModulesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Contact Flows
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchContactFlowsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchContactFlowsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches the flows in an Connect Customer instance, with optional filtering.
    /// </remarks>
    public Task<SearchContactFlowsResponse> SearchContactFlows(SearchContactFlowsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-contact-flows"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchContactFlowsResponse>(),
            SearchContactFlowsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Data Tables
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchDataTablesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchDataTablesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches for data tables based on the table's ID, name, and description. In the future, this operation can support searching on attribute names and possibly primary values. Follows other search operations closely and supports both search criteria and filters.
    /// </remarks>
    public Task<SearchDataTablesResponse> SearchDataTables(SearchDataTablesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-data-tables"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchDataTablesResponse>(),
            SearchDataTablesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Email Addresses
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchEmailAddressesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchEmailAddressesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches email address in an instance, with optional filtering.
    /// </remarks>
    public Task<SearchEmailAddressesResponse> SearchEmailAddresses(SearchEmailAddressesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-email-addresses"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchEmailAddressesResponse>(),
            SearchEmailAddressesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Evaluation Forms
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchEvaluationFormsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchEvaluationFormsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches evaluation forms in an Connect Customer instance, with optional filtering. Use cases Following are common uses cases for this API: List all evaluation forms in an instance. Find all evaluation forms that meet specific criteria, such as Title, Description, Status, and more. Find all evaluation forms that are tagged with a specific set of tags. Important things to know A Search operation, unlike a List operation, takes time to index changes to resource (create, update or delete). If you don't see updated information for recently changed contact evaluations, try calling the API again in a few seconds. Endpoints: See Connect Customer endpoints and quotas.
    /// </remarks>
    public Task<SearchEvaluationFormsResponse> SearchEvaluationForms(SearchEvaluationFormsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-evaluation-forms"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchEvaluationFormsResponse>(),
            SearchEvaluationFormsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Hours Of Operation Overrides
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchHoursOfOperationOverridesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchHoursOfOperationOverridesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches the hours of operation overrides.
    /// </remarks>
    public Task<SearchHoursOfOperationOverridesResponse> SearchHoursOfOperationOverrides(SearchHoursOfOperationOverridesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-hours-of-operation-overrides"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchHoursOfOperationOverridesResponse>(),
            SearchHoursOfOperationOverridesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Hours Of Operations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchHoursOfOperationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchHoursOfOperationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches the hours of operation in an Connect Customer instance, with optional filtering.
    /// </remarks>
    public Task<SearchHoursOfOperationsResponse> SearchHoursOfOperations(SearchHoursOfOperationsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-hours-of-operations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchHoursOfOperationsResponse>(),
            SearchHoursOfOperationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Metrics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchMetricsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchMetricsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches for metrics in the specified Connect Customer instance using search criteria and optional tag-based filters. Use pagination to ensure that the operation returns quickly and successfully.
    /// </remarks>
    public Task<SearchMetricsResponse> SearchMetrics(SearchMetricsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-metrics"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchMetricsResponse>(),
            SearchMetricsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Notifications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchNotificationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchNotificationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches for notifications based on specified criteria and filters. Returns a paginated list of notifications matching the search parameters, ordered by descending creation time. Supports filtering by content and tags.
    /// </remarks>
    public Task<SearchNotificationsResponse> SearchNotifications(SearchNotificationsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-notifications"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchNotificationsResponse>(),
            SearchNotificationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Predefined Attributes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchPredefinedAttributesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchPredefinedAttributesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches predefined attributes that meet certain criteria. A predefined attribute is made up of a name and a value. You can use predefined attributes for: Routing proficiency (for example, agent certification) that has predefined values (for example, a list of possible certifications). For more information, see Create predefined attributes for routing contacts to agents. Contact information that varies between transfers or conferences, such as the name of the business unit handling the contact. For more information, see Use contact segment attributes. For the predefined attributes per instance quota, see Connect Customer quotas. Endpoints: See Connect Customer endpoints and quotas.
    /// </remarks>
    public Task<SearchPredefinedAttributesResponse> SearchPredefinedAttributes(SearchPredefinedAttributesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-predefined-attributes"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchPredefinedAttributesResponse>(),
            SearchPredefinedAttributesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Prompts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchPromptsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchPromptsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches prompts in an Connect Customer instance, with optional filtering.
    /// </remarks>
    public Task<SearchPromptsResponse> SearchPrompts(SearchPromptsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-prompts"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchPromptsResponse>(),
            SearchPromptsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Queues
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchQueuesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchQueuesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches queues in an Connect Customer instance, with optional filtering.
    /// </remarks>
    public Task<SearchQueuesResponse> SearchQueues(SearchQueuesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-queues"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchQueuesResponse>(),
            SearchQueuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Quick Connects
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchQuickConnectsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchQuickConnectsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches quick connects in an Connect Customer instance, with optional filtering.
    /// </remarks>
    public Task<SearchQuickConnectsResponse> SearchQuickConnects(SearchQuickConnectsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-quick-connects"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchQuickConnectsResponse>(),
            SearchQuickConnectsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Recommendations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchRecommendationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchRecommendationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves recommendations for a profile in a specific domain. The profile is identified using a search key, which consists of a KeyName and a KeyValues list. The KeyName can be a predefined key (for example, _profileId, _phone, _email) or a custom-defined key. The search key must match exactly one profile. If no profile matches the search key, the operation returns a ResourceNotFoundException. If more than one profile matches the search key, the operation returns a BadRequestException. You can use the SearchProfiles API to review the matching profiles.
    /// </remarks>
    public Task<SearchRecommendationsResponse> SearchRecommendations(SearchRecommendationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/domains/{DomainName}/recommendations"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchRecommendationsResponse>(),
            SearchRecommendationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Related Items
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchRelatedItemsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchRelatedItemsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches for related items that are associated with a case. If no filters are provided, this returns all related items associated with a case.
    /// </remarks>
    public Task<SearchRelatedItemsResponse> SearchRelatedItems(SearchRelatedItemsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/cases/{caseId}/related-items-search"),
            [new TemplateParam("domainId", request.DomainId), new TemplateParam("caseId", request.CaseId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchRelatedItemsResponse>(),
            SearchRelatedItemsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Resource Tags
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchResourceTagsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchResourceTagsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches tags used in an Connect Customer instance using optional search criteria.
    /// </remarks>
    public Task<SearchResourceTagsResponse> SearchResourceTags(SearchResourceTagsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-resource-tags"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchResourceTagsResponse>(),
            SearchResourceTagsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Routing Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchRoutingProfilesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchRoutingProfilesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches routing profiles in an Connect Customer instance, with optional filtering. SearchRoutingProfiles does not populate LastModifiedRegion, LastModifiedTime, MediaConcurrencies.CrossChannelBehavior, and AgentAvailabilityTimer in its response, but DescribeRoutingProfile does.
    /// </remarks>
    public Task<SearchRoutingProfilesResponse> SearchRoutingProfiles(SearchRoutingProfilesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-routing-profiles"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchRoutingProfilesResponse>(),
            SearchRoutingProfilesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Rules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchRulesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchRulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches rules in an Connect Customer instance, with optional filtering.
    /// </remarks>
    public Task<SearchRulesResponse> SearchRules(SearchRulesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-rules"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchRulesResponse>(),
            SearchRulesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Security Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchSecurityProfilesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchSecurityProfilesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches security profiles in an Connect Customer instance, with optional filtering. For information about security profiles, see Security Profiles in the Connect Customer Administrator Guide. For a mapping of the API name and user interface name of the security profile permissions, see List of security profile permissions.
    /// </remarks>
    public Task<SearchSecurityProfilesResponse> SearchSecurityProfiles(SearchSecurityProfilesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-security-profiles"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchSecurityProfilesResponse>(),
            SearchSecurityProfilesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Test Cases
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchTestCasesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchTestCasesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches for test cases in the specified Amazon Connect instance, with optional filtering.
    /// </remarks>
    public Task<SearchTestCasesResponse> SearchTestCases(SearchTestCasesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-test-cases"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchTestCasesResponse>(),
            SearchTestCasesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search User Hierarchy Groups
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchUserHierarchyGroupsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchUserHierarchyGroupsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches UserHierarchyGroups in an Connect Customer instance, with optional filtering. The UserHierarchyGroup with "LevelId": "0" is the foundation for building levels on top of an instance. It is not user-definable, nor is it visible in the UI.
    /// </remarks>
    public Task<SearchUserHierarchyGroupsResponse> SearchUserHierarchyGroups(SearchUserHierarchyGroupsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-user-hierarchy-groups"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchUserHierarchyGroupsResponse>(),
            SearchUserHierarchyGroupsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Users
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchUsersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchUsersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches users in an Connect Customer instance, with optional filtering. AfterContactWorkTimeLimit is returned in milliseconds.
    /// </remarks>
    public Task<SearchUsersResponse> SearchUsers(SearchUsersOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-users"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchUsersResponse>(),
            SearchUsersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Views
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchViewsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchViewsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches views based on name, description, or tags.
    /// </remarks>
    public Task<SearchViewsResponse> SearchViews(SearchViewsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-views"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchViewsResponse>(),
            SearchViewsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Vocabularies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchVocabulariesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchVocabulariesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches for vocabularies within a specific Connect Customer instance using State, NameStartsWith, and LanguageCode.
    /// </remarks>
    public Task<SearchVocabulariesResponse> SearchVocabularies(SearchVocabulariesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/vocabulary-summary/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchVocabulariesResponse>(),
            SearchVocabulariesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Workspace Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchWorkspaceAssociationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchWorkspaceAssociationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches for workspace associations with users or routing profiles based on various criteria.
    /// </remarks>
    public Task<SearchWorkspaceAssociationsResponse> SearchWorkspaceAssociations(SearchWorkspaceAssociationsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-workspace-associations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchWorkspaceAssociationsResponse>(),
            SearchWorkspaceAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Workspaces
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchWorkspacesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchWorkspacesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches workspaces based on name, description, visibility, or tags.
    /// </remarks>
    public Task<SearchWorkspacesResponse> SearchWorkspaces(SearchWorkspacesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/search-workspaces"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchWorkspacesResponse>(),
            SearchWorkspacesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send Chat Integration Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SendChatIntegrationEventResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SendChatIntegrationEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Processes chat integration events from Amazon Web Services or external integrations to Connect Customer. A chat integration event includes: SourceId, DestinationId, and Subtype: a set of identifiers, uniquely representing a chat ChatEvent: details of the chat action to perform such as sending a message, event, or disconnecting from a chat When a chat integration event is sent with chat identifiers that do not map to an active chat contact, a new chat contact is also created before handling chat action. Access to this API is currently restricted to Amazon Web Services End User Messaging for supporting SMS integration.
    /// </remarks>
    public Task<SendChatIntegrationEventResponse> SendChatIntegrationEvent(SendChatIntegrationEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/chat-integration-event"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SendChatIntegrationEventResponse>(),
            SendChatIntegrationEventError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send Outbound Email
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SendOutboundEmailError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Send outbound email for outbound campaigns. For more information about outbound campaigns, see Set up Connect Customer outbound campaigns. Only the Connect Customer outbound campaigns service principal is allowed to assume a role in your account and call this API.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> SendOutboundEmail(SendOutboundEmailRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/outbound-email"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            SendOutboundEmailError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send Outbound Web Notification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SendOutboundWebNotificationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sends an outbound web notification to a customer's web browser for outbound campaigns. For more information about outbound campaigns, see Set up Connect Customer outbound campaigns. Only the Connect Customer outbound campaigns service principal is allowed to assume a role in your account and call this API.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> SendOutboundWebNotification(SendOutboundWebNotificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instance/{InstanceId}/outbound-web-notification"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            SendOutboundWebNotificationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Evaluation Form Validation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartEvaluationFormValidationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartEvaluationFormValidationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts an asynchronous validation process for an evaluation form version in the specified Connect Customer instance. The validation first performs structural checks on the form content (such as verifying required fields, valid scoring configuration, and correct conditional logic), then asynchronously analyzes questions configured for generative AI evaluation against a set of best practices. Use GetEvaluationFormValidation to retrieve the status and results once the validation completes.
    /// </remarks>
    public Task<StartEvaluationFormValidationResponse> StartEvaluationFormValidation(StartEvaluationFormValidationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/evaluation-forms/{InstanceId}/{EvaluationFormId}/validate"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EvaluationFormId", request.EvaluationFormId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartEvaluationFormValidationResponse>(),
            StartEvaluationFormValidationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Merge Cases
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartMergeCasesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Merges a secondary case into a primary case. The primary case, which you specify in the request URI, remains active. Both cases must belong to the same domain. The merge runs asynchronously. To track its progress, call GetMergeCasesStatus. When the merge finishes, the selected field values and related items from the secondary case are on the primary case, the two cases are linked, and the secondary case is closed. Both cases record the merge in their audit history. For more information, see GetCaseAuditEvents. Important things to know Both cases must have the same customer, or at least one of them must have no customer. While the merge runs, you can't modify the secondary case or its related items, and you can't delete the primary case. These requests return a ConflictException. After the merge, the secondary case can be reopened, updated, and deleted, but it can't be merged again. The request fails with a ValidationException, and no merge starts, if: The primary case and the secondary case are the same case. Either case is closed. Both cases have a customer, and the customers are different. fieldsConfiguration selects a field that can't be merged, or a field that the secondary cas
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> StartMergeCases(StartMergeCasesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCaseRulesApi("/domains/{domainId}/cases/{caseId}/merge"),
            [new TemplateParam("domainId", request.DomainId), new TemplateParam("caseId", request.CaseId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            StartMergeCasesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Test Case Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartTestCaseExecutionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartTestCaseExecutionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts executing a published test case.
    /// </remarks>
    public Task<StartTestCaseExecutionResponse> StartTestCaseExecution(StartTestCaseExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/test-cases/{InstanceId}/{TestCaseId}/start-execution"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("TestCaseId", request.TestCaseId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartTestCaseExecutionResponse>(),
            StartTestCaseExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Test Case Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopTestCaseExecutionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops a running test execution.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> StopTestCaseExecution(StopTestCaseExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/test-cases/{InstanceId}/{TestCaseId}/{TestCaseExecutionId}/stop-execution"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("TestCaseExecutionId", request.TestCaseExecutionId),
                new TemplateParam("TestCaseId", request.TestCaseId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            StopTestCaseExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Submit Contact Evaluation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SubmitContactEvaluationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SubmitContactEvaluationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Submits a contact evaluation in the specified Connect Customer instance. Answers included in the request are merged with existing answers for the given evaluation. If no answers or notes are passed, the evaluation is submitted with the existing answers and notes. You can delete an answer or note by passing an empty object ({}) to the question identifier. If a contact evaluation is already in submitted state, this operation will trigger a resubmission.
    /// </remarks>
    public Task<SubmitContactEvaluationResponse> SubmitContactEvaluation(SubmitContactEvaluationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contact-evaluations/{InstanceId}/{EvaluationId}/submit"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("EvaluationId", request.EvaluationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SubmitContactEvaluationResponse>(),
            SubmitContactEvaluationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Authentication Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAuthenticationProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This API is in preview release for Connect Customer and is subject to change. To request access to this API, contact Amazon Web Services Support. Updates the selected authentication profile.
    /// </remarks>
    public Task<string> UpdateAuthenticationProfile(UpdateAuthenticationProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/authentication-profiles/{InstanceId}/{AuthenticationProfileId}"),
            [
                new TemplateParam("AuthenticationProfileId", request.AuthenticationProfileId),
                new TemplateParam("InstanceId", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateAuthenticationProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Campaign Channel Subtype Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCampaignChannelSubtypeConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the channel subtype config of a campaign. This API is idempotent.
    /// </remarks>
    public Task<string> UpdateCampaignChannelSubtypeConfig(UpdateCampaignChannelSubtypeConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/campaigns/{id}/channel-subtype-config"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateCampaignChannelSubtypeConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Campaign Communication Time
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCampaignCommunicationTimeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the communication time config for a campaign. This API is idempotent.
    /// </remarks>
    public Task<string> UpdateCampaignCommunicationTime(UpdateCampaignCommunicationTimeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/campaigns/{id}/communication-time"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateCampaignCommunicationTimeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Campaign Dialer Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCampaignDialerConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the dialer config of a campaign. This API is idempotent.
    /// </remarks>
    public Task<string> UpdateCampaignDialerConfig(UpdateCampaignDialerConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/campaigns/{id}/dialer-config"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateCampaignDialerConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Campaign Entry Limits
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCampaignEntryLimitsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the entry limits config for a campaign. This API is idempotent.
    /// </remarks>
    public Task<string> UpdateCampaignEntryLimits(UpdateCampaignEntryLimitsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/campaigns/{id}/entry-limits"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateCampaignEntryLimitsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Campaign Flow Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCampaignFlowAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the campaign flow associated with a campaign. This API is idempotent.
    /// </remarks>
    public Task<string> UpdateCampaignFlowAssociation(UpdateCampaignFlowAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/campaigns/{id}/flow"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateCampaignFlowAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Campaign Outbound Call Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCampaignOutboundCallConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the outbound call config of a campaign. This API is idempotent.
    /// </remarks>
    public Task<string> UpdateCampaignOutboundCallConfig(UpdateCampaignOutboundCallConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/campaigns/{id}/outbound-call-config"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateCampaignOutboundCallConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Campaign Schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCampaignScheduleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the schedule for a campaign. This API is idempotent.
    /// </remarks>
    public Task<string> UpdateCampaignSchedule(UpdateCampaignScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/campaigns/{id}/schedule"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateCampaignScheduleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Campaign Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCampaignSourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the campaign source with a campaign. This API is idempotent.
    /// </remarks>
    public Task<string> UpdateCampaignSource(UpdateCampaignSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonConnectServiceCampaignsApi("/v2/campaigns/{id}/source"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateCampaignSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Contact Routing Data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateContactRoutingDataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates routing priority and age on the contact (QueuePriority and QueueTimeAdjustmentInSeconds). These properties can be used to change a customer's position in the queue. For example, you can move a contact to the back of the queue by setting a lower routing priority relative to other contacts in queue; or you can move a contact to the front of the queue by increasing the routing age which will make the contact look artificially older and therefore higher up in the first-in-first-out routing order. Note that adjusting the routing age of a contact affects only its position in queue, and not its actual queue wait time as reported through metrics. These properties can also be updated by using the Set routing priority / age flow block. Either QueuePriority or QueueTimeAdjustmentInSeconds should be provided within the request body, but not both.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateContactRoutingData(UpdateContactRoutingDataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/contacts/{InstanceId}/{ContactId}/routing-data"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("ContactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateContactRoutingDataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Cross Region Routing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCrossRegionRoutingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the cross-region routing configuration for an Amazon Connect Global Resiliency instance enabled for global routing. When invoked with IsolatedAll set to true, this operation disables cross-region routing, meaning contacts originating in one Region will no longer be routed to agents in another Region. This operation is available only for Amazon Connect Global Resiliency instances enabled for global routing. Reporting and contact search continue to operate globally after you use this operation.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateCrossRegionRouting(UpdateCrossRegionRoutingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cross-region-routing/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateCrossRegionRoutingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Outbound Email Contact Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateOutboundEmailContactMessageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateOutboundEmailContactMessageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the draft outbound email message for a contact. Use this operation to save changes to an in-progress outbound email reply before you send it. This operation applies only to contacts with an OUTBOUND or AGENT_REPLY initiation method; it isn't supported for flow-initiated emails.
    /// </remarks>
    public Task<UpdateOutboundEmailContactMessageResponse> UpdateOutboundEmailContactMessage(UpdateOutboundEmailContactMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instances/{InstanceId}/contacts/{ContactId}/outbound-email-message"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("ContactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateOutboundEmailContactMessageResponse>(),
            UpdateOutboundEmailContactMessageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Queue Max Contacts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateQueueMaxContactsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the maximum number of contacts allowed in a queue before it is considered full.
    /// </remarks>
    public Task<string> UpdateQueueMaxContacts(UpdateQueueMaxContactsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/queues/{InstanceId}/{QueueId}/max-contacts"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("QueueId", request.QueueId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateQueueMaxContactsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Queue Outbound Caller Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateQueueOutboundCallerConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the outbound caller ID name, number, and outbound whisper flow for a specified queue. If the phone number is claimed to a traffic distribution group that was created in the same Region as the Connect Customer instance where you are calling this API, then you can use a full phone number ARN or a UUID for OutboundCallerIdNumberId. However, if the phone number is claimed to a traffic distribution group that is in one Region, and you are calling this API from an instance in another Amazon Web Services Region that is associated with the traffic distribution group, you must provide a full phone number ARN. If a UUID is provided in this scenario, you will receive a ResourceNotFoundException. Only use the phone number ARN format that doesn't contain instance in the path, for example, arn:aws:connect:us-east-1:1234567890:phone-number/uuid. This is the same ARN format that is returned when you call the ListPhoneNumbersV2 API. If you plan to use IAM policies to allow/deny access to this API for phone number resources claimed to a traffic distribution group, see Allow or Deny queue API actions for phone numbers in a replica Region.
    /// </remarks>
    public Task<string> UpdateQueueOutboundCallerConfig(UpdateQueueOutboundCallerConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/queues/{InstanceId}/{QueueId}/outbound-caller-config"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("QueueId", request.QueueId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateQueueOutboundCallerConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Queue Outbound Email Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateQueueOutboundEmailConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the outbound email address Id for a specified queue.
    /// </remarks>
    public Task<string> UpdateQueueOutboundEmailConfig(UpdateQueueOutboundEmailConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/queues/{InstanceId}/{QueueId}/outbound-email-config"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("QueueId", request.QueueId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateQueueOutboundEmailConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Queue Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateQueueStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the status of the queue.
    /// </remarks>
    public Task<string> UpdateQueueStatus(UpdateQueueStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/queues/{InstanceId}/{QueueId}/status"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("QueueId", request.QueueId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateQueueStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Routing Profile Agent Availability Timer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRoutingProfileAgentAvailabilityTimerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Whether agents with this routing profile will have their routing order calculated based on time since their last inbound contact or longest idle time.
    /// </remarks>
    public Task<string> UpdateRoutingProfileAgentAvailabilityTimer(UpdateRoutingProfileAgentAvailabilityTimerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/routing-profiles/{InstanceId}/{RoutingProfileId}/agent-availability-timer"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("RoutingProfileId", request.RoutingProfileId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateRoutingProfileAgentAvailabilityTimerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Routing Profile Concurrency
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRoutingProfileConcurrencyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the channels that agents can handle in the Contact Control Panel (CCP) for a routing profile.
    /// </remarks>
    public Task<string> UpdateRoutingProfileConcurrency(UpdateRoutingProfileConcurrencyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/routing-profiles/{InstanceId}/{RoutingProfileId}/concurrency"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("RoutingProfileId", request.RoutingProfileId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateRoutingProfileConcurrencyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Routing Profile Default Outbound Queue
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRoutingProfileDefaultOutboundQueueError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the default outbound queue of a routing profile.
    /// </remarks>
    public Task<string> UpdateRoutingProfileDefaultOutboundQueue(UpdateRoutingProfileDefaultOutboundQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/routing-profiles/{InstanceId}/{RoutingProfileId}/default-outbound-queue"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("RoutingProfileId", request.RoutingProfileId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateRoutingProfileDefaultOutboundQueueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Traffic Distribution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateTrafficDistributionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the traffic distribution for a given traffic distribution group. When you shift telephony traffic, also shift agents and/or agent sign-ins to ensure they can handle the calls in the other Region. If you don't shift the agents, voice calls will go to the shifted Region but there won't be any agents available to receive the calls. The SignInConfig distribution is available only on a default TrafficDistributionGroup (see the IsDefault parameter in the TrafficDistributionGroup data type). If you call UpdateTrafficDistribution with a modified SignInConfig and a non-default TrafficDistributionGroup, an InvalidRequestException is returned. For more information about updating a traffic distribution group, see Update telephony traffic distribution across Amazon Web Services Regions in the Connect Customer Administrator Guide. Important things to know Invoke the UpdateTrafficDistribution API in the region that should handle traffic.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateTrafficDistribution(UpdateTrafficDistributionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/traffic-distribution/{Id}"),
            [new TemplateParam("Id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateTrafficDistributionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update User Hierarchy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateUserHierarchyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Assigns the specified hierarchy group to the specified user.
    /// </remarks>
    public Task<string> UpdateUserHierarchy(UpdateUserHierarchyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/users/{InstanceId}/{UserId}/hierarchy"),
            [new TemplateParam("UserId", request.UserId), new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateUserHierarchyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update User Hierarchy Structure
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateUserHierarchyStructureError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the user hierarchy structure: add, remove, and rename user hierarchy levels.
    /// </remarks>
    public Task<string> UpdateUserHierarchyStructure(UpdateUserHierarchyStructureRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/user-hierarchy-structure/{InstanceId}"),
            [new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateUserHierarchyStructureError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update User Phone Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateUserPhoneConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the phone configuration settings for the specified user. We recommend using the UpdateUserConfig API, which supports additional functionality that is not available in the UpdateUserPhoneConfig API, such as voice enhancement settings and per-channel configuration for auto-accept and After Contact Work (ACW) timeouts. In comparison, the UpdateUserPhoneConfig API will always set the same ACW timeouts to all channels the user handles.
    /// </remarks>
    public Task<string> UpdateUserPhoneConfig(UpdateUserPhoneConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/users/{InstanceId}/{UserId}/phone-config"),
            [new TemplateParam("UserId", request.UserId), new TemplateParam("InstanceId", request.InstanceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateUserPhoneConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update User Proficiencies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateUserProficienciesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the properties associated with the proficiencies of a user.
    /// </remarks>
    public Task<string> UpdateUserProficiencies(UpdateUserProficienciesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/users/{InstanceId}/{UserId}/proficiencies"),
            [new TemplateParam("InstanceId", request.InstanceId), new TemplateParam("UserId", request.UserId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            UpdateUserProficienciesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Workspace Theme
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateWorkspaceThemeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the theme configuration for a workspace, including colors and styling.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateWorkspaceTheme(UpdateWorkspaceThemeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{InstanceId}/{WorkspaceId}/theme"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("WorkspaceId", request.WorkspaceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateWorkspaceThemeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Workspace Visibility
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateWorkspaceVisibilityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the visibility setting of a workspace, controlling whether it is available to all users, assigned users only, or none.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateWorkspaceVisibility(UpdateWorkspaceVisibilityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{InstanceId}/{WorkspaceId}/visibility"),
            [
                new TemplateParam("InstanceId", request.InstanceId),
                new TemplateParam("WorkspaceId", request.WorkspaceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateWorkspaceVisibilityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
