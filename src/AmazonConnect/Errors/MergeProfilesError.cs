using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonConnect.Core.ErrorResponse;
using AmazonConnect.Core.Models;
using AmazonConnect.Models;

namespace AmazonConnect.Errors;

public sealed class MergeProfilesError : ApiError
{
    private readonly Optional<BadRequestException> _badRequestExceptionValue;

    private readonly Optional<ProfileInternalServerException> _profileInternalServerExceptionValue;

    private readonly Optional<ProfileResourceNotFoundException> _profileResourceNotFoundExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private MergeProfilesError(Optional<BadRequestException> badRequestExceptionValue,
        Optional<ProfileInternalServerException> profileInternalServerExceptionValue,
        Optional<ProfileResourceNotFoundException> profileResourceNotFoundExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _badRequestExceptionValue = badRequestExceptionValue;
        _profileInternalServerExceptionValue = profileInternalServerExceptionValue;
        _profileResourceNotFoundExceptionValue = profileResourceNotFoundExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static MergeProfilesError AsBadRequestException(BadRequestException value) =>
        new(Optional<BadRequestException>.Some(value), default, default, default, default);

    private static MergeProfilesError AsProfileInternalServerException(ProfileInternalServerException value) =>
        new(default, Optional<ProfileInternalServerException>.Some(value), default, default, default);

    private static MergeProfilesError AsProfileResourceNotFoundException(ProfileResourceNotFoundException value) =>
        new(default, default, Optional<ProfileResourceNotFoundException>.Some(value), default, default);

    private static MergeProfilesError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static MergeProfilesError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value) =>
        _badRequestExceptionValue.TryGetValue(out value);

    public bool TryGetProfileInternalServerException([NotNullWhen(true)] out ProfileInternalServerException? value) =>
        _profileInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetProfileResourceNotFoundException([NotNullWhen(true)] out ProfileResourceNotFoundException? value) =>
        _profileResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BadRequestException, TResult> onBadRequestException,
        Func<ProfileInternalServerException, TResult> onProfileInternalServerException,
        Func<ProfileResourceNotFoundException, TResult> onProfileResourceNotFoundException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBadRequestException(out var badRequestExceptionValue) => onBadRequestException(
                badRequestExceptionValue),
            _ when TryGetProfileInternalServerException(
                out var profileInternalServerExceptionValue) => onProfileInternalServerException(
                profileInternalServerExceptionValue),
            _ when TryGetProfileResourceNotFoundException(
                out var profileResourceNotFoundExceptionValue) => onProfileResourceNotFoundException(
                profileResourceNotFoundExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(MergeProfilesError)} holds no value.")
        };

    public void Match(Action<BadRequestException> onBadRequestException,
        Action<ProfileInternalServerException> onProfileInternalServerException,
        Action<ProfileResourceNotFoundException> onProfileResourceNotFoundException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetBadRequestException(out var badRequestExceptionValue)) onBadRequestException(
            badRequestExceptionValue);
        else if (TryGetProfileInternalServerException(
            out var profileInternalServerExceptionValue)) onProfileInternalServerException(
            profileInternalServerExceptionValue);
        else if (TryGetProfileResourceNotFoundException(
            out var profileResourceNotFoundExceptionValue)) onProfileResourceNotFoundException(
            profileResourceNotFoundExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(MergeProfilesError)} holds no value.");
    }

    private static Task<MergeProfilesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequestException>().As(AsBadRequestException),
            404 => response.Json<ProfileResourceNotFoundException>().As(AsProfileResourceNotFoundException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<ProfileInternalServerException>().As(AsProfileInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<MergeProfilesError> Response { get; } = new(Create);
}
