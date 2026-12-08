using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// A valid storage type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StorageTypeAmazonConnectServiceOperationsApi>))]
public sealed class StorageTypeAmazonConnectServiceOperationsApi : OpenStringEnum<StorageTypeAmazonConnectServiceOperationsApi>
{
    private StorageTypeAmazonConnectServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly StorageTypeAmazonConnectServiceOperationsApi S3 = new("S3");

    public static readonly StorageTypeAmazonConnectServiceOperationsApi KinesisVideoStream = new(
        "KINESIS_VIDEO_STREAM");

    public static readonly StorageTypeAmazonConnectServiceOperationsApi KinesisStream = new("KINESIS_STREAM");

    public static readonly StorageTypeAmazonConnectServiceOperationsApi KinesisFirehose = new("KINESIS_FIREHOSE");

    public TResult Match<TResult>(Func<TResult> onS3,
        Func<TResult> onKinesisVideoStream,
        Func<TResult> onKinesisStream,
        Func<TResult> onKinesisFirehose,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == S3 => onS3(),
            _ when this == KinesisVideoStream => onKinesisVideoStream(),
            _ when this == KinesisStream => onKinesisStream(),
            _ when this == KinesisFirehose => onKinesisFirehose(),
            _ => otherwise(Value)
        };

    public void Match(Action onS3,
        Action onKinesisVideoStream,
        Action onKinesisStream,
        Action onKinesisFirehose,
        Action<string> otherwise)
    {
        if (this == S3) onS3();
        else if (this == KinesisVideoStream) onKinesisVideoStream();
        else if (this == KinesisStream) onKinesisStream();
        else if (this == KinesisFirehose) onKinesisFirehose();
        else otherwise(Value);
    }
}
