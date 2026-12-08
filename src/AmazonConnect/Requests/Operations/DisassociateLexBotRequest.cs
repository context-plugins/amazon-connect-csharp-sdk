namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the DisassociateLexBot operation.
/// </summary>
public sealed record DisassociateLexBotRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The name of the Amazon Lex bot. Maximum character limit of 50.
    /// </summary>
    public required string BotName { get; init; }

    /// <summary>
    /// The Amazon Web Services Region in which the Amazon Lex bot has been created.
    /// </summary>
    public required string LexRegion { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request. If not provided, the Amazon Web Services SDK populates this field. For more information about idempotency, see Making retries safe with idempotent APIs.
    /// </summary>
    public string? ClientToken { get; init; }
}
