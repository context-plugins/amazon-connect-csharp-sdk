using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.SpeakerApi;

/// <summary>
/// The inputs of the ListSpeakers operation.
/// </summary>
public sealed record ListSpeakersOperationRequest
{
    public required XAmzTargetListSpeakers XAmzTarget { get; init; }
}
