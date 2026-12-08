using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of workflow. The only supported value is APPFLOW_INTEGRATION.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WorkflowType>))]
public sealed class WorkflowType : OpenStringEnum<WorkflowType>
{
    private WorkflowType(string value) : base(value)
    {
    }

    public static readonly WorkflowType AppflowIntegration = new("APPFLOW_INTEGRATION");

    public TResult Match<TResult>(Func<TResult> onAppflowIntegration, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AppflowIntegration => onAppflowIntegration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAppflowIntegration, Action<string> otherwise)
    {
        if (this == AppflowIntegration) onAppflowIntegration();
        else otherwise(Value);
    }
}
