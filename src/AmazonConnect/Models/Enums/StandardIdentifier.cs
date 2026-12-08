using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StandardIdentifier>))]
public sealed class StandardIdentifier : OpenStringEnum<StandardIdentifier>
{
    private StandardIdentifier(string value) : base(value)
    {
    }

    public static readonly StandardIdentifier Profile = new("PROFILE");

    public static readonly StandardIdentifier Asset = new("ASSET");

    public static readonly StandardIdentifier Case = new("CASE");

    public static readonly StandardIdentifier Device = new("DEVICE");

    public static readonly StandardIdentifier WebAnalytics = new("WEB_ANALYTICS");

    public static readonly StandardIdentifier Order = new("ORDER");

    public static readonly StandardIdentifier CommunicationRecord = new("COMMUNICATION_RECORD");

    public static readonly StandardIdentifier AirPreference = new("AIR_PREFERENCE");

    public static readonly StandardIdentifier HotelPreference = new("HOTEL_PREFERENCE");

    public static readonly StandardIdentifier AirBooking = new("AIR_BOOKING");

    public static readonly StandardIdentifier AirSegment = new("AIR_SEGMENT");

    public static readonly StandardIdentifier HotelReservation = new("HOTEL_RESERVATION");

    public static readonly StandardIdentifier HotelStayRevenue = new("HOTEL_STAY_REVENUE");

    public static readonly StandardIdentifier Loyalty = new("LOYALTY");

    public static readonly StandardIdentifier LoyaltyTransaction = new("LOYALTY_TRANSACTION");

    public static readonly StandardIdentifier LoyaltyPromotion = new("LOYALTY_PROMOTION");

    public static readonly StandardIdentifier Unique = new("UNIQUE");

    public static readonly StandardIdentifier Secondary = new("SECONDARY");

    public static readonly StandardIdentifier LookupOnly = new("LOOKUP_ONLY");

    public static readonly StandardIdentifier NewOnly = new("NEW_ONLY");

    public TResult Match<TResult>(Func<TResult> onProfile,
        Func<TResult> onAsset,
        Func<TResult> onCase,
        Func<TResult> onDevice,
        Func<TResult> onWebAnalytics,
        Func<TResult> onOrder,
        Func<TResult> onCommunicationRecord,
        Func<TResult> onAirPreference,
        Func<TResult> onHotelPreference,
        Func<TResult> onAirBooking,
        Func<TResult> onAirSegment,
        Func<TResult> onHotelReservation,
        Func<TResult> onHotelStayRevenue,
        Func<TResult> onLoyalty,
        Func<TResult> onLoyaltyTransaction,
        Func<TResult> onLoyaltyPromotion,
        Func<TResult> onUnique,
        Func<TResult> onSecondary,
        Func<TResult> onLookupOnly,
        Func<TResult> onNewOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Profile => onProfile(),
            _ when this == Asset => onAsset(),
            _ when this == Case => onCase(),
            _ when this == Device => onDevice(),
            _ when this == WebAnalytics => onWebAnalytics(),
            _ when this == Order => onOrder(),
            _ when this == CommunicationRecord => onCommunicationRecord(),
            _ when this == AirPreference => onAirPreference(),
            _ when this == HotelPreference => onHotelPreference(),
            _ when this == AirBooking => onAirBooking(),
            _ when this == AirSegment => onAirSegment(),
            _ when this == HotelReservation => onHotelReservation(),
            _ when this == HotelStayRevenue => onHotelStayRevenue(),
            _ when this == Loyalty => onLoyalty(),
            _ when this == LoyaltyTransaction => onLoyaltyTransaction(),
            _ when this == LoyaltyPromotion => onLoyaltyPromotion(),
            _ when this == Unique => onUnique(),
            _ when this == Secondary => onSecondary(),
            _ when this == LookupOnly => onLookupOnly(),
            _ when this == NewOnly => onNewOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onProfile,
        Action onAsset,
        Action onCase,
        Action onDevice,
        Action onWebAnalytics,
        Action onOrder,
        Action onCommunicationRecord,
        Action onAirPreference,
        Action onHotelPreference,
        Action onAirBooking,
        Action onAirSegment,
        Action onHotelReservation,
        Action onHotelStayRevenue,
        Action onLoyalty,
        Action onLoyaltyTransaction,
        Action onLoyaltyPromotion,
        Action onUnique,
        Action onSecondary,
        Action onLookupOnly,
        Action onNewOnly,
        Action<string> otherwise)
    {
        if (this == Profile) onProfile();
        else if (this == Asset) onAsset();
        else if (this == Case) onCase();
        else if (this == Device) onDevice();
        else if (this == WebAnalytics) onWebAnalytics();
        else if (this == Order) onOrder();
        else if (this == CommunicationRecord) onCommunicationRecord();
        else if (this == AirPreference) onAirPreference();
        else if (this == HotelPreference) onHotelPreference();
        else if (this == AirBooking) onAirBooking();
        else if (this == AirSegment) onAirSegment();
        else if (this == HotelReservation) onHotelReservation();
        else if (this == HotelStayRevenue) onHotelStayRevenue();
        else if (this == Loyalty) onLoyalty();
        else if (this == LoyaltyTransaction) onLoyaltyTransaction();
        else if (this == LoyaltyPromotion) onLoyaltyPromotion();
        else if (this == Unique) onUnique();
        else if (this == Secondary) onSecondary();
        else if (this == LookupOnly) onLookupOnly();
        else if (this == NewOnly) onNewOnly();
        else otherwise(Value);
    }
}
