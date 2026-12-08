using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The data level that concurrent value edits are locked on. One of DATA_TABLE, PRIMARY_VALUE, ATTRIBUTE, VALUE, and NONE. NONE is the default if unspecified. This determines how concurrent edits are handled when multiple users attempt to modify values simultaneously.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ValueLockLevelDataTablesRequest>))]
public sealed class ValueLockLevelDataTablesRequest : OpenStringEnum<ValueLockLevelDataTablesRequest>
{
    private ValueLockLevelDataTablesRequest(string value) : base(value)
    {
    }

    public static readonly ValueLockLevelDataTablesRequest None = new("NONE");

    public static readonly ValueLockLevelDataTablesRequest DataTable = new("DATA_TABLE");

    public static readonly ValueLockLevelDataTablesRequest PrimaryValue = new("PRIMARY_VALUE");

    public static readonly ValueLockLevelDataTablesRequest Attribute = new("ATTRIBUTE");

    public static readonly ValueLockLevelDataTablesRequest ValueMember = new("VALUE");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onDataTable,
        Func<TResult> onPrimaryValue,
        Func<TResult> onAttribute,
        Func<TResult> onValueMember,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == DataTable => onDataTable(),
            _ when this == PrimaryValue => onPrimaryValue(),
            _ when this == Attribute => onAttribute(),
            _ when this == ValueMember => onValueMember(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone,
        Action onDataTable,
        Action onPrimaryValue,
        Action onAttribute,
        Action onValueMember,
        Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == DataTable) onDataTable();
        else if (this == PrimaryValue) onPrimaryValue();
        else if (this == Attribute) onAttribute();
        else if (this == ValueMember) onValueMember();
        else otherwise(Value);
    }
}
