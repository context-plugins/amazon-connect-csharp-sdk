using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of web notification to send.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeWebNotificationContent>))]
public sealed class TypeWebNotificationContent : OpenStringEnum<TypeWebNotificationContent>
{
    private TypeWebNotificationContent(string value) : base(value)
    {
    }

    public static readonly TypeWebNotificationContent WidgetView = new("WIDGET_VIEW");

    public static readonly TypeWebNotificationContent WidgetAction = new("WIDGET_ACTION");

    public TResult Match<TResult>(Func<TResult> onWidgetView,
        Func<TResult> onWidgetAction,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == WidgetView => onWidgetView(),
            _ when this == WidgetAction => onWidgetAction(),
            _ => otherwise(Value)
        };

    public void Match(Action onWidgetView, Action onWidgetAction, Action<string> otherwise)
    {
        if (this == WidgetView) onWidgetView();
        else if (this == WidgetAction) onWidgetAction();
        else otherwise(Value);
    }
}
