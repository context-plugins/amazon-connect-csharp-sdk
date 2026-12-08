using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Grouping>))]
public sealed class Grouping : OpenStringEnum<Grouping>
{
    private Grouping(string value) : base(value)
    {
    }

    public static readonly Grouping Queue = new("QUEUE");

    public static readonly Grouping Channel = new("CHANNEL");

    public static readonly Grouping RoutingProfile = new("ROUTING_PROFILE");

    public static readonly Grouping RoutingStepExpression = new("ROUTING_STEP_EXPRESSION");

    public static readonly Grouping AgentStatus = new("AGENT_STATUS");

    public static readonly Grouping Subtype = new("SUBTYPE");

    public static readonly Grouping ValidationTestType = new("VALIDATION_TEST_TYPE");

    public TResult Match<TResult>(Func<TResult> onQueue,
        Func<TResult> onChannel,
        Func<TResult> onRoutingProfile,
        Func<TResult> onRoutingStepExpression,
        Func<TResult> onAgentStatus,
        Func<TResult> onSubtype,
        Func<TResult> onValidationTestType,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queue => onQueue(),
            _ when this == Channel => onChannel(),
            _ when this == RoutingProfile => onRoutingProfile(),
            _ when this == RoutingStepExpression => onRoutingStepExpression(),
            _ when this == AgentStatus => onAgentStatus(),
            _ when this == Subtype => onSubtype(),
            _ when this == ValidationTestType => onValidationTestType(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueue,
        Action onChannel,
        Action onRoutingProfile,
        Action onRoutingStepExpression,
        Action onAgentStatus,
        Action onSubtype,
        Action onValidationTestType,
        Action<string> otherwise)
    {
        if (this == Queue) onQueue();
        else if (this == Channel) onChannel();
        else if (this == RoutingProfile) onRoutingProfile();
        else if (this == RoutingStepExpression) onRoutingStepExpression();
        else if (this == AgentStatus) onAgentStatus();
        else if (this == Subtype) onSubtype();
        else if (this == ValidationTestType) onValidationTestType();
        else otherwise(Value);
    }
}
