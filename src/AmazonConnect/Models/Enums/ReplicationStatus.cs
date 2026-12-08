using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The state of the replication.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReplicationStatus>))]
public sealed class ReplicationStatus : OpenStringEnum<ReplicationStatus>
{
    private ReplicationStatus(string value) : base(value)
    {
    }

    public static readonly ReplicationStatus InstanceReplicationComplete = new("INSTANCE_REPLICATION_COMPLETE");

    public static readonly ReplicationStatus InstanceReplicationInProgress = new("INSTANCE_REPLICATION_IN_PROGRESS");

    public static readonly ReplicationStatus InstanceReplicationFailed = new("INSTANCE_REPLICATION_FAILED");

    public static readonly ReplicationStatus InstanceReplicaDeleting = new("INSTANCE_REPLICA_DELETING");

    public static readonly ReplicationStatus InstanceReplicationDeletionFailed = new(
        "INSTANCE_REPLICATION_DELETION_FAILED");

    public static readonly ReplicationStatus ResourceReplicationNotStarted = new("RESOURCE_REPLICATION_NOT_STARTED");

    public TResult Match<TResult>(Func<TResult> onInstanceReplicationComplete,
        Func<TResult> onInstanceReplicationInProgress,
        Func<TResult> onInstanceReplicationFailed,
        Func<TResult> onInstanceReplicaDeleting,
        Func<TResult> onInstanceReplicationDeletionFailed,
        Func<TResult> onResourceReplicationNotStarted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InstanceReplicationComplete => onInstanceReplicationComplete(),
            _ when this == InstanceReplicationInProgress => onInstanceReplicationInProgress(),
            _ when this == InstanceReplicationFailed => onInstanceReplicationFailed(),
            _ when this == InstanceReplicaDeleting => onInstanceReplicaDeleting(),
            _ when this == InstanceReplicationDeletionFailed => onInstanceReplicationDeletionFailed(),
            _ when this == ResourceReplicationNotStarted => onResourceReplicationNotStarted(),
            _ => otherwise(Value)
        };

    public void Match(Action onInstanceReplicationComplete,
        Action onInstanceReplicationInProgress,
        Action onInstanceReplicationFailed,
        Action onInstanceReplicaDeleting,
        Action onInstanceReplicationDeletionFailed,
        Action onResourceReplicationNotStarted,
        Action<string> otherwise)
    {
        if (this == InstanceReplicationComplete) onInstanceReplicationComplete();
        else if (this == InstanceReplicationInProgress) onInstanceReplicationInProgress();
        else if (this == InstanceReplicationFailed) onInstanceReplicationFailed();
        else if (this == InstanceReplicaDeleting) onInstanceReplicaDeleting();
        else if (this == InstanceReplicationDeletionFailed) onInstanceReplicationDeletionFailed();
        else if (this == ResourceReplicationNotStarted) onResourceReplicationNotStarted();
        else otherwise(Value);
    }
}
