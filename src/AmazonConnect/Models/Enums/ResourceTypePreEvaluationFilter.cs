using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of resource to filter on. Valid values: CONTACT - Filter on attributes of the contact, such as tags assigned to the contact. CONTACT_EVALUATION - Filter on attributes of the contact evaluation, such as tags assigned to the contact evaluation, for rules triggered on the OnContactEvaluationSubmit event source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypePreEvaluationFilter>))]
public sealed class ResourceTypePreEvaluationFilter : OpenStringEnum<ResourceTypePreEvaluationFilter>
{
    private ResourceTypePreEvaluationFilter(string value) : base(value)
    {
    }

    public static readonly ResourceTypePreEvaluationFilter Contact = new("CONTACT");

    public static readonly ResourceTypePreEvaluationFilter ContactEvaluation = new("CONTACT_EVALUATION");

    public TResult Match<TResult>(Func<TResult> onContact,
        Func<TResult> onContactEvaluation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Contact => onContact(),
            _ when this == ContactEvaluation => onContactEvaluation(),
            _ => otherwise(Value)
        };

    public void Match(Action onContact, Action onContactEvaluation, Action<string> otherwise)
    {
        if (this == Contact) onContact();
        else if (this == ContactEvaluation) onContactEvaluation();
        else otherwise(Value);
    }
}
