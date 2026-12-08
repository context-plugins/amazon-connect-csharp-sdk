using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The name of the recommender recipe.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameAmazonConnectServiceOperationsApi>))]
public sealed class NameAmazonConnectServiceOperationsApi : OpenStringEnum<NameAmazonConnectServiceOperationsApi>
{
    private NameAmazonConnectServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly NameAmazonConnectServiceOperationsApi RecommendedForYou = new("recommended-for-you");

    public static readonly NameAmazonConnectServiceOperationsApi SimilarItems = new("similar-items");

    public static readonly NameAmazonConnectServiceOperationsApi FrequentlyPairedItems = new("frequently-paired-items");

    public static readonly NameAmazonConnectServiceOperationsApi PopularItems = new("popular-items");

    public static readonly NameAmazonConnectServiceOperationsApi TrendingNow = new("trending-now");

    public static readonly NameAmazonConnectServiceOperationsApi PersonalizedRanking = new("personalized-ranking");

    public TResult Match<TResult>(Func<TResult> onRecommendedForYou,
        Func<TResult> onSimilarItems,
        Func<TResult> onFrequentlyPairedItems,
        Func<TResult> onPopularItems,
        Func<TResult> onTrendingNow,
        Func<TResult> onPersonalizedRanking,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RecommendedForYou => onRecommendedForYou(),
            _ when this == SimilarItems => onSimilarItems(),
            _ when this == FrequentlyPairedItems => onFrequentlyPairedItems(),
            _ when this == PopularItems => onPopularItems(),
            _ when this == TrendingNow => onTrendingNow(),
            _ when this == PersonalizedRanking => onPersonalizedRanking(),
            _ => otherwise(Value)
        };

    public void Match(Action onRecommendedForYou,
        Action onSimilarItems,
        Action onFrequentlyPairedItems,
        Action onPopularItems,
        Action onTrendingNow,
        Action onPersonalizedRanking,
        Action<string> otherwise)
    {
        if (this == RecommendedForYou) onRecommendedForYou();
        else if (this == SimilarItems) onSimilarItems();
        else if (this == FrequentlyPairedItems) onFrequentlyPairedItems();
        else if (this == PopularItems) onPopularItems();
        else if (this == TrendingNow) onTrendingNow();
        else if (this == PersonalizedRanking) onPersonalizedRanking();
        else otherwise(Value);
    }
}
