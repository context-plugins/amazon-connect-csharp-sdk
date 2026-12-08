using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The name of the recipe used by the recommender to generate recommendations.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RecommenderRecipeName>))]
public sealed class RecommenderRecipeName : OpenStringEnum<RecommenderRecipeName>
{
    private RecommenderRecipeName(string value) : base(value)
    {
    }

    public static readonly RecommenderRecipeName RecommendedForYou = new("recommended-for-you");

    public static readonly RecommenderRecipeName SimilarItems = new("similar-items");

    public static readonly RecommenderRecipeName FrequentlyPairedItems = new("frequently-paired-items");

    public static readonly RecommenderRecipeName PopularItems = new("popular-items");

    public static readonly RecommenderRecipeName TrendingNow = new("trending-now");

    public static readonly RecommenderRecipeName PersonalizedRanking = new("personalized-ranking");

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
