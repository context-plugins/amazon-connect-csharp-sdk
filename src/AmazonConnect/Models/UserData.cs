using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record UserData
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("User")]
    public UserReference? User { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingProfile")]
    public RoutingProfileReference? RoutingProfile { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HierarchyPath")]
    public HierarchyPathReference? HierarchyPath { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public AgentStatusReference? Status { get; init; }

    /// <summary>
    /// A map of available slots by channel. The key is a channel name. The value is an integer: the available number of slots.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailableSlotsByChannel")]
    public IReadOnlyDictionary<string, int>? AvailableSlotsByChannel
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A map of maximum slots by channel. The key is a channel name. The value is an integer: the maximum number of slots. This is calculated from MediaConcurrency of the RoutingProfile assigned to the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxSlotsByChannel")]
    public IReadOnlyDictionary<string, int>? MaxSlotsByChannel
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A map of active slots by channel. The key is a channel name. The value is an integer: the number of active slots.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveSlotsByChannel")]
    public IReadOnlyDictionary<string, int>? ActiveSlotsByChannel
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A list of contact reference information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Contacts")]
    public IReadOnlyList<AgentContactReference>? Contacts { get; init; }

    /// <summary>
    /// The Next status of the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextStatus")]
    public string? NextStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UserData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return User.ValueEquals(other.User)
            && RoutingProfile.ValueEquals(other.RoutingProfile)
            && HierarchyPath.ValueEquals(other.HierarchyPath)
            && Status.ValueEquals(other.Status)
            && AvailableSlotsByChannel.ValueEquals(other.AvailableSlotsByChannel)
            && MaxSlotsByChannel.ValueEquals(other.MaxSlotsByChannel)
            && ActiveSlotsByChannel.ValueEquals(other.ActiveSlotsByChannel)
            && Contacts.ValueEquals(other.Contacts)
            && NextStatus.ValueEquals(other.NextStatus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(User);
        hash.AddValue(RoutingProfile);
        hash.AddValue(HierarchyPath);
        hash.AddValue(Status);
        hash.AddValue(AvailableSlotsByChannel);
        hash.AddValue(MaxSlotsByChannel);
        hash.AddValue(ActiveSlotsByChannel);
        hash.AddValue(Contacts);
        hash.AddValue(NextStatus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
