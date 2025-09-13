using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GeoTerrainEvaluator : MonoBehaviour
{
    public static GeoTerrainEvaluator Instance { get; private set; }

    public delegate float StandardFunction(float x, params float[] parameters);


    void Awake()
    {
        //单例模式
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

    }


    //地形评估函数，根据传入的地块统计数据评估应该是哪种地形
    public GeographyType EvaluateGeography(ChunkStatics statics)
    {

        //DebugChunkStatics(statics);
        // 计算各地形的得分
        float plainScore = CalculatePlainScore(statics);
        float slopeScore = CalculateSlopeScore(statics);
        float peakScore = CalculatePeakScore(statics);
        float valleyScore = CalculateValleyScore(statics);

       
        // 调试输出（可选）
       // Debug.Log($"地貌评估得分 - 平原: {plainScore:F2}, 山坡: {slopeScore:F2}, 山峰: {peakScore:F2}, 山谷: {valleyScore:F2}");

        // 找到最高得分
        float maxScore = Mathf.Max(plainScore, Mathf.Max(slopeScore, Mathf.Max(peakScore, 0)));

        // 设置阈值，避免低质量匹配

        // 返回得分最高的地貌类型
        if (maxScore == plainScore)
            return GeographyType.plain;
        else if (maxScore == slopeScore)
            return GeographyType.plain;
        else if (maxScore == peakScore)
            return GeographyType.peak;
        else
            return GeographyType.plain;
    }

    // 估计函数参数

    private float CalculatePlainScore(ChunkStatics statics)
    {
        // 平均高度得分：平均高度在0.4左右最好
        float heightScore = Mathf.Clamp01(1 - Mathf.Abs(statics.AverageHeight - 0.4f) / 0.2f);

        // 平坦度得分：极差和标准差都小
        float rangeScore = Mathf.Clamp01(1 - (statics.MaxHeight - statics.MinHeight) / 0.2f);
        float stdScore = Mathf.Clamp01(1 - statics.heightStdDev / 0.1f);

        // 高度变化频率得分：平原应该变化频率低
        float freqScoreX = Mathf.Clamp01(1 - statics.HeightFrequencyX / 0.2f);
        float freqScoreZ = Mathf.Clamp01(1 - statics.HeightFrequencyZ / 0.2f);
        float freqScore = (freqScoreX + freqScoreZ) / 2f;

        // 坡度得分：平原应该坡度小
        float slopeScore = Mathf.Clamp01(1 - (Mathf.Abs(statics.slopeX) + Mathf.Abs(statics.slopeZ)) / 0.2f);

        // 综合评分
        float finalScore = heightScore * 0.3f + rangeScore * 0.2f + stdScore * 0.2f +
                          freqScore * 0.2f + slopeScore * 0.1f;

        return finalScore;
    }

    public float CalculateSlopeScore(ChunkStatics statics)
    {
        // 高度范围评估：中等极差
        float rangeScore = Mathf.Clamp01(1 - Mathf.Abs((statics.MaxHeight - statics.MinHeight) - 0.15f) / 0.1f);

        // 高度分布评估：中等标准差
        float stdScore = Mathf.Clamp01(1 - Mathf.Abs(statics.heightStdDev - 0.15f) / 0.1f);

        // 高度变化频率得分：山坡应该有中等变化频率
        float freqScoreX = Mathf.Clamp01(1 - Mathf.Abs(statics.HeightFrequencyX - 0.4f) / 0.3f);
        float freqScoreZ = Mathf.Clamp01(1 - Mathf.Abs(statics.HeightFrequencyZ - 0.4f) / 0.3f);
        float freqScore = (freqScoreX + freqScoreZ) / 2f;

        // 坡度得分：山坡应该有明显坡度
        float slopeScore = Mathf.Clamp01((Mathf.Abs(statics.slopeX) + Mathf.Abs(statics.slopeZ)) / 0.4f);

        // 综合评分
        float finalScore = rangeScore * 0.2f + stdScore * 0.2f + freqScore * 0.3f + slopeScore * 0.3f;

        return finalScore;
    }

    public float CalculatePeakScore(ChunkStatics statics)
    {
        // 高度范围评估：山峰应该有较大极差
        float rangeScore = Mathf.Clamp01((statics.MaxHeight - statics.MinHeight) / 0.6f);

        // 高度分布评估：山峰应该有较大标准差
        float stdScore = Mathf.Clamp01(statics.heightStdDev / 0.4f);

        // 高度变化频率得分：山峰应该有高变化频率
        float freqScoreX = Mathf.Clamp01(statics.HeightFrequencyX / 0.6f);
        float freqScoreZ = Mathf.Clamp01(statics.HeightFrequencyZ / 0.6f);
        float freqScore = (freqScoreX + freqScoreZ) / 2f;

        // 坡度得分：山峰应该有陡峭坡度
        float slopeScore = Mathf.Clamp01((Mathf.Abs(statics.slopeX) + Mathf.Abs(statics.slopeZ)) / 0.6f);

        // 综合评分
        float finalScore = rangeScore * 0.3f + stdScore * 0.3f + freqScore * 0.2f + slopeScore * 0.2f;

        return finalScore;
    }

    public float CalculateValleyScore(ChunkStatics statics)
    {
        // 高度范围评估：山谷应该有较大极差
        float rangeScore = Mathf.Clamp01((statics.MaxHeight - statics.MinHeight) / 0.5f);

        // 高度分布评估：山谷应该有较大标准差
        float stdScore = Mathf.Clamp01(statics.heightStdDev / 0.3f);

        // 高度变化频率得分：山谷应该有中等变化频率
        float freqScoreX = Mathf.Clamp01(1 - Mathf.Abs(statics.HeightFrequencyX - 0.4f) / 0.3f);
        float freqScoreZ = Mathf.Clamp01(1 - Mathf.Abs(statics.HeightFrequencyZ - 0.4f) / 0.3f);
        float freqScore = (freqScoreX + freqScoreZ) / 2f;

        // 坡度得分：山谷应该有明显坡度
        float slopeScore = Mathf.Clamp01((Mathf.Abs(statics.slopeX) + Mathf.Abs(statics.slopeZ)) / 0.4f);

        // 综合评分
        float finalScore = rangeScore * 0.3f + stdScore * 0.3f + freqScore * 0.2f + slopeScore * 0.2f;

        return finalScore;
    }

    public void DebugChunkStatics(ChunkStatics stats, string label = "Chunk Stats")
    {
        Debug.Log($"=== {label} ===");
        Debug.Log($"AverageHeight: {stats.AverageHeight:F4}");
        Debug.Log($"MinHeight: {stats.MinHeight:F4}");
        Debug.Log($"MaxHeight: {stats.MaxHeight:F4}");
        Debug.Log($"HeightRange: {stats.MaxHeight - stats.MinHeight:F4}");
        Debug.Log($"heightStdDev: {stats.heightStdDev:F4}");
        Debug.Log($"HeightVariance: {stats.HeightVariance:F4}");
        Debug.Log($"HeightFrequencyX: {stats.HeightFrequencyX:F4}");
        Debug.Log($"HeightFrequencyZ: {stats.HeightFrequencyZ:F4}");
        Debug.Log($"slopeX: {stats.slopeX:F4}");
        Debug.Log($"slopeZ: {stats.slopeZ:F4}");
        Debug.Log($"yScale: {stats.yScale:F4}");
        Debug.Log($"MeshScale: {stats.MeshScale:F4}");
        Debug.Log($"chunkSize: {stats.chunkSize}");
        Debug.Log("======================");
    }



}

// ChunkStats.cs - 用于传递区块统计信息
public struct ChunkStatics
{
    public float AverageHeight;
    public float MinHeight;
    public float MaxHeight;
    public float HeightVariance;
    public float AverageSlope;
    public float MaxSlope;
    public Vector3 WorldPosition;

    public Bounds Bounds;
    public float heightStdDev;

    public float yScale;
    public float MeshScale;

    public float slopeX;
    public float slopeZ;

    public Vector2 slopeDirection;
    public float slopeMagnitude;

    public float HeightFrequencyX;
    public float HeightFrequencyZ;

    public Vector2 chunkSize;
}


