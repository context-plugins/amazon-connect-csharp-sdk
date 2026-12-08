using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Reason code for the failure.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FailureReasonCode>))]
public sealed class FailureReasonCode : OpenStringEnum<FailureReasonCode>
{
    private FailureReasonCode(string value) : base(value)
    {
    }

    public static readonly FailureReasonCode InvalidAttributeKey = new("INVALID_ATTRIBUTE_KEY");

    public static readonly FailureReasonCode InvalidCustomerEndpoint = new("INVALID_CUSTOMER_ENDPOINT");

    public static readonly FailureReasonCode InvalidSystemEndpoint = new("INVALID_SYSTEM_ENDPOINT");

    public static readonly FailureReasonCode InvalidQueue = new("INVALID_QUEUE");

    public static readonly FailureReasonCode InvalidOutboundStrategy = new("INVALID_OUTBOUND_STRATEGY");

    public static readonly FailureReasonCode MissingCampaign = new("MISSING_CAMPAIGN");

    public static readonly FailureReasonCode MissingCustomerEndpoint = new("MISSING_CUSTOMER_ENDPOINT");

    public static readonly FailureReasonCode MissingQueueIdAndSystemEndpoint = new(
        "MISSING_QUEUE_ID_AND_SYSTEM_ENDPOINT");

    public static readonly FailureReasonCode RequestThrottled = new("REQUEST_THROTTLED");

    public static readonly FailureReasonCode IdempotencyException = new("IDEMPOTENCY_EXCEPTION");

    public static readonly FailureReasonCode InternalError = new("INTERNAL_ERROR");

    public TResult Match<TResult>(Func<TResult> onInvalidAttributeKey,
        Func<TResult> onInvalidCustomerEndpoint,
        Func<TResult> onInvalidSystemEndpoint,
        Func<TResult> onInvalidQueue,
        Func<TResult> onInvalidOutboundStrategy,
        Func<TResult> onMissingCampaign,
        Func<TResult> onMissingCustomerEndpoint,
        Func<TResult> onMissingQueueIdAndSystemEndpoint,
        Func<TResult> onRequestThrottled,
        Func<TResult> onIdempotencyException,
        Func<TResult> onInternalError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InvalidAttributeKey => onInvalidAttributeKey(),
            _ when this == InvalidCustomerEndpoint => onInvalidCustomerEndpoint(),
            _ when this == InvalidSystemEndpoint => onInvalidSystemEndpoint(),
            _ when this == InvalidQueue => onInvalidQueue(),
            _ when this == InvalidOutboundStrategy => onInvalidOutboundStrategy(),
            _ when this == MissingCampaign => onMissingCampaign(),
            _ when this == MissingCustomerEndpoint => onMissingCustomerEndpoint(),
            _ when this == MissingQueueIdAndSystemEndpoint => onMissingQueueIdAndSystemEndpoint(),
            _ when this == RequestThrottled => onRequestThrottled(),
            _ when this == IdempotencyException => onIdempotencyException(),
            _ when this == InternalError => onInternalError(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvalidAttributeKey,
        Action onInvalidCustomerEndpoint,
        Action onInvalidSystemEndpoint,
        Action onInvalidQueue,
        Action onInvalidOutboundStrategy,
        Action onMissingCampaign,
        Action onMissingCustomerEndpoint,
        Action onMissingQueueIdAndSystemEndpoint,
        Action onRequestThrottled,
        Action onIdempotencyException,
        Action onInternalError,
        Action<string> otherwise)
    {
        if (this == InvalidAttributeKey) onInvalidAttributeKey();
        else if (this == InvalidCustomerEndpoint) onInvalidCustomerEndpoint();
        else if (this == InvalidSystemEndpoint) onInvalidSystemEndpoint();
        else if (this == InvalidQueue) onInvalidQueue();
        else if (this == InvalidOutboundStrategy) onInvalidOutboundStrategy();
        else if (this == MissingCampaign) onMissingCampaign();
        else if (this == MissingCustomerEndpoint) onMissingCustomerEndpoint();
        else if (this == MissingQueueIdAndSystemEndpoint) onMissingQueueIdAndSystemEndpoint();
        else if (this == RequestThrottled) onRequestThrottled();
        else if (this == IdempotencyException) onIdempotencyException();
        else if (this == InternalError) onInternalError();
        else otherwise(Value);
    }
}
