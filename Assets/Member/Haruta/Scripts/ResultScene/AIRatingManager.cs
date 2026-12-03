using UnityEngine;

public static class AIRatingManager
{
    private const string RatingKey = "Rating";
    private const int RatingStep = 20;
    private const int DefaultRating = 1500;

    public static int Rating =>
        PlayerPrefs.GetInt(
            RatingKey,
            DefaultRating);

    /// <summary>
    /// レート更新
    /// </summary>
    public static int UpdateRating(bool win)
    {
        int rating = Rating;

        if (win)
        {
            rating += GetWinValue(rating);
        }
        else
        {
            rating -= GetLoseValue(rating);
        }

        rating = Mathf.Max(0, rating);

        PlayerPrefs.SetInt(
            RatingKey,
            rating);

        PlayerPrefs.Save();

        return rating;
    }

    /// <summary>
    /// 今のレートで負けたときに下がる量（表示用。計算式は GetLoseValue と同じ）
    /// </summary>
    public static int GetLoseAmount()
    {
        // レートは0未満にならないので、実際に下がる量に合わせる
        return Mathf.Min(GetLoseValue(Rating), Rating);
    }

    private static int GetWinValue(int rating)
    {
        // 1500を超えるごとに20レートごとに1減少
        int value = 30 - Mathf.Max(0, (rating - 1500) / RatingStep);

        // 最低でも+5
        return Mathf.Max(5, value);
    }

    private static int GetLoseValue(int rating)
    {
        // 1500を超えるごとに20レートごとに1増加
        int value = 15 + Mathf.Max(0, (rating - 1500) / RatingStep);

        // 最大でも30
        return Mathf.Min(30, value);
    }

    /// <summary>
    /// AI回転倍率
    /// </summary>
    /// <remarks>
    /// 未使用：実際のCPUの強さ（回転倍率・入力間隔）は
    /// AIController.Initialize() でレートから計算している。
    /// </remarks>
    public static float GetAIPowerMultiplier()
    {
        int rating = Rating;

        if (rating < 1000) return 0.8f;
        if (rating < 1500) return 1.0f;
        if (rating < 2000) return 1.2f;
        if (rating < 2500) return 1.4f;
        if (rating < 3000) return 1.6f;

        return 1.8f;
    }
}