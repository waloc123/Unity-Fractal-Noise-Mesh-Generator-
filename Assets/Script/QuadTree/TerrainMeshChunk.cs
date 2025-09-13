using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerrainMeshChunk : AbstractLandscapeMeshGenerator
{
    //private int xStartPos;
    // private int zStartPos;
    //private int xEndPos;
    //private int zEndPos;

    [SerializeField] private Vector2 startPosition;//当前mesh块的bounds的左下角点
    [SerializeField] private Vector2 perlinOffset;
    [SerializeField] public int chunkVerticeNumX;//当前mesh的顶点数量——x方向
    [SerializeField] public int chunkVerticeNumZ;//当前mesh的顶点数量——z方向
    //chunkVerticeNumX*chunkVerticeNumZ为实际顶点数目

    [SerializeField] private Vector2 chunkSize;//当前mesh块所占矩形世界坐标的边长

    [SerializeField] private float uvScale;//uv缩放
    [SerializeField] private float NoiseYScale;

    public GeographyTerrainData GeographyData { get; private set; }
    public EcologyTerrainData EcologyData { get; private set; }

    public GeographyType geographyType;

    public ChunkStatics stats;

    private float stepX;
    private float stepZ;

    private void initChunkStats()
    {
        stats.MinHeight = float.MaxValue;
        stats.MaxHeight = float.MinValue;
        stats.AverageHeight = 0;
        stats.HeightVariance = 0;
    }



    public void InitInfiniteLandscape(Material mat, int Xnum, int Znum, float meshScale, float yScale, int octaves, float lacunarity, float gain, float perlinScale, Vector2 perlinOffset, float uvScale, Vector2 startPosition,Vector2 chunkSize,float NoiseYScale)
    {
        this.material = mat;
        this.meshScale = meshScale;
        this.yScale = yScale;

        this.perlinOffset = perlinOffset;

        this.chunkVerticeNumX = Xnum;
        this.chunkVerticeNumZ = Znum;

        this.octaves = octaves;
        this.lacunarity = lacunarity;
        this.gain = gain;
        this.perlinScale = perlinScale;

        this.startPosition.x = startPosition.x;
        this.startPosition.y = startPosition.y;

        this.uvScale = uvScale;

        this.chunkSize = chunkSize;

        this.NoiseYScale = NoiseYScale;


        //No islands for now.
        type = FallOffType.None;
    }

    protected override void SetMeshNums()
    {
        numVertices = (chunkVerticeNumX) * (chunkVerticeNumZ);  //chunkVerticeNumX*chunkVerticeNumZ为实际顶点数目
        numTriangles = 6 * (chunkVerticeNumX - 1) * (chunkVerticeNumZ - 1);

        //This is 3 ints per geometric triangle * 2 geometric triangles per square * the number of triangles needed
        //in the x direction * in the z direction
    }
    protected override void setVertices()
    {
        initChunkStats();

       stepX = chunkSize.x / (float)(chunkVerticeNumX - 1);
        stepZ = chunkSize.y / (float)(chunkVerticeNumZ - 1);

        NoiseGenerator noise = new NoiseGenerator(octaves, lacunarity, gain, perlinScale);

        // 先收集所有高度值
        float[] heights = new float[numVertices];
        int index = 0;

        for (int z = 0; z < chunkVerticeNumZ; z++)
        {
            float worldZ = startPosition.y + z * stepZ;
            float noiseZ = (worldZ - QuadTreeChunkManager.baseCenter.z) / QuadTreeChunkManager.size.y * meshScale;

            for (int x = 0; x < chunkVerticeNumX; x++)
            {
                float worldX = startPosition.x + x * stepX;
                float noiseX = (worldX - QuadTreeChunkManager.baseCenter.x) / QuadTreeChunkManager.size.x * meshScale;
                //Debug.Log(NoiseYScale);
                float height = yScale *  NoiseYScale * noise.GetFractalNoise(noiseX + perlinOffset.x, noiseZ + perlinOffset.y);
                //height = FallOff(worldX, height, worldZ);

                vertices.Add(new Vector3(worldX, height, worldZ));
                heights[index++] = height;
            }
        }

        // 使用独立函数计算统计量
        stats = CalculateChunkStatistics(heights, chunkVerticeNumX, chunkVerticeNumZ, yScale, chunkSize);
    }

    public ChunkStatics CalculateChunkStatistics(float[] heights, int gridSizeX, int gridSizeZ, float yScale, Vector2 chunkSize)
    {
        ChunkStatics statics = new ChunkStatics();
        statics.yScale = yScale;
        statics.chunkSize = chunkSize;
        statics.MeshScale = meshScale;

        //Debug.Log("numVertices:" + numVertices.ToString());
        int numVertice = heights.Length;
        //Debug.Log("numVertice:" + heights.Length.ToString());

        // 1. 计算基础统计量
        statics.MinHeight = float.MaxValue;
        statics.MaxHeight = float.MinValue;
        statics.AverageHeight = 0f;

        for (int i = 0; i < numVertice; i++)
        {
            float height = heights[i];
            statics.MinHeight = Mathf.Min(statics.MinHeight, height);
            statics.MaxHeight = Mathf.Max(statics.MaxHeight, height);
            statics.AverageHeight += height;
        }
        statics.AverageHeight /= numVertice;

        // 2. 计算标准差
        float sumSquaredDiff = 0f;
        for (int i = 0; i < numVertice; i++)
        {
            sumSquaredDiff += Mathf.Pow(heights[i] - statics.AverageHeight, 2);
        }
        statics.heightStdDev = Mathf.Sqrt(sumSquaredDiff / numVertice);

        // 3. 计算高度变化频率
        int changeCountX = 0, changeCountZ = 0;
        for (int z = 0; z < gridSizeZ; z++)
        {
            for (int x = 0; x < gridSizeX; x++)
            {
                int index = z * gridSizeX + x;

                // X方向变化
                if (x > 0)
                {
                    int prevIndex = z * gridSizeX + (x - 1);
                    if (Mathf.Abs(heights[index] - heights[prevIndex]) > statics.heightStdDev * 0.5f)
                    {
                        changeCountX++;
                    }
                }

                // Z方向变化
                if (z > 0)
                {
                    int prevIndex = (z - 1) * gridSizeX + x;
                    if (Mathf.Abs(heights[index] - heights[prevIndex]) > statics.heightStdDev * 0.5f)
                    {
                        changeCountZ++;
                    }
                }
            }
        }
        statics.HeightFrequencyX = (float)changeCountX / numVertice;
        statics.HeightFrequencyZ = (float)changeCountZ / numVertice;

        // 4. 计算坡度信息（基于网格位置）
        float leftSum = 0f, rightSum = 0f, bottomSum = 0f, topSum = 0f;
        int leftCount = 0, rightCount = 0, bottomCount = 0, topCount = 0;

        float midX = gridSizeX / 2f;
        float midZ = gridSizeZ / 2f;

        for (int z = 0; z < gridSizeZ; z++)
        {
            for (int x = 0; x < gridSizeX; x++)
            {
                int index = z * gridSizeX + x;
                float height = heights[index];

                // X方向分区
                if (x < midX)
                {
                    leftSum += height;
                    leftCount++;
                }
                else
                {
                    rightSum += height;
                    rightCount++;
                }

                // Z方向分区
                if (z < midZ)
                {
                    bottomSum += height;
                    bottomCount++;
                }
                else
                {
                    topSum += height;
                    topCount++;
                }
            }
        }

        float leftAvg = leftCount > 0 ? leftSum / leftCount : 0f;
        float rightAvg = rightCount > 0 ? rightSum / rightCount : 0f;
        float bottomAvg = bottomCount > 0 ? bottomSum / bottomCount : 0f;
        float topAvg = topCount > 0 ? topSum / topCount : 0f;

        statics.slopeX = rightAvg - leftAvg;
        statics.slopeZ = topAvg - bottomAvg;
        statics.slopeDirection = new Vector2(statics.slopeX, statics.slopeZ).normalized;
        statics.slopeMagnitude = Mathf.Sqrt(statics.slopeX * statics.slopeX + statics.slopeZ * statics.slopeZ);

        // 5. 归一化到相对比例（可选）
        statics.AverageHeight /= yScale;
        statics.MaxHeight /= yScale;
        statics.MinHeight /= yScale;
        statics.heightStdDev /= yScale;

        return statics;
    }

    public ChunkStatics PreviewChildChunkStatistics(int xStartIndex, int zStartIndex, int childVerticeSizeX, int childVerticeSizeZ)
    {
        // 直接从父块的vertices数组中提取子块的高度数据
        float[] childHeights = new float[childVerticeSizeX * childVerticeSizeZ];
        int index = 0;

        for (int z = 0; z < childVerticeSizeZ; z++)
        {
            for (int x = 0; x < childVerticeSizeX; x++)
            {
                // 计算在父块vertices数组中的索引
                int parentIndex = (zStartIndex + z) * chunkVerticeNumX + (xStartIndex + x);

                // 确保索引在有效范围内
                if (vertices == null) Debug.Log("error1");
                if (parentIndex < vertices.Count && parentIndex >= 0)
                {
                    
                    childHeights[index++] = vertices[parentIndex].y;
                }
                else
                {
                    // 处理边界情况，可以使用相邻的值或默认值
                    childHeights[index++] = 0f;
                }
            }
        }

        // 计算子块的实际大小（基于父块的步长）
        float stepX = chunkSize.x / (chunkVerticeNumX - 1);
        float stepZ = chunkSize.y / (chunkVerticeNumZ - 1);
        Vector2 childSize = new Vector2(
            (childVerticeSizeX - 1) * stepX,
            (childVerticeSizeZ - 1) * stepZ
        );

        // 使用独立函数计算子块统计量
        return CalculateChunkStatistics(childHeights, childVerticeSizeX, childVerticeSizeZ, yScale, childSize);
    }
    protected override void setTriangles()
    {
        int triCount = 0;//顶点的一维顺序，triCount=x*zresolution+z
        for (int z = 0; z < chunkVerticeNumZ - 1; z++)
        {
            for (int x = 0; x < chunkVerticeNumX - 1; x++)
            {
                //第x行，第z列的(x,z)，与(x+1,z),(x,z+1)组成的三角形
                triangles.Add(triCount);
                triangles.Add(triCount + chunkVerticeNumX);
                triangles.Add(triCount + 1);

                //第x行，第z+1列的(x,z+1)，与(x+1,z+1),(x+1,z+2)组成的三角形
                //由于x< xResolution,等号取不到，因此triCount + xResolution
                //实际上最大只有第x+1行的倒数第二个元素，不会越界
                triangles.Add(triCount + 1);
                triangles.Add(triCount + chunkVerticeNumX);
                triangles.Add(triCount + chunkVerticeNumX + 1);

                triCount++;
            }
            triCount++;
        }
    }
    protected override void setNormals() { }

    protected override void setTangents() { }



    protected override void setUvs()
    {
        //step为每个顶点前进的距离
        float stepX = chunkSize.x / (chunkVerticeNumX - 1);
        float stepZ = chunkSize.y / (chunkVerticeNumZ - 1);

        //遍历每个顶点，利用初始到中心点的距离向量+step计数计算出该顶点到QuadTreeChunkManager中心点
        //的偏移量，利用偏移量*meshScale作为在perlin噪声图上采样的坐标，并以采样值作为y值
        for (int z = 0; z < chunkVerticeNumZ; z++)
        {
            float worldZ = startPosition.y + z * stepZ;
            float uvZ = (worldZ - QuadTreeChunkManager.baseCenter.z) / QuadTreeChunkManager.size.y * uvScale;

            for (int x = 0; x < chunkVerticeNumX; x++)
            {
                float worldX = startPosition.x + x * stepX;
                float uvX = (worldX - QuadTreeChunkManager.baseCenter.x) / QuadTreeChunkManager.size.x * uvScale;


                uvs.Add(new Vector2(uvX,uvZ));
            }
        }
    }

    protected override void setVertexColors()
    {
        for (int i = 0; i < vertices.Count; i++)
        {
            Color vertexColor = Color.white;

            // 根据地形类型设置不同的顶点颜色
            switch (geographyType)
            {
                case GeographyType.plain:
                    vertexColor = Color.green; // 平原=绿色
                    break;
                case GeographyType.slope:
                    vertexColor = Color.yellow; // 山坡=黄色
                    break;
                case GeographyType.peak:
                    vertexColor = Color.gray; // 山峰=灰色
                    break;
                case GeographyType.valley:
                    vertexColor = Color.blue; // 山谷=蓝色
                    break;
                default:
                    vertexColor = Color.red; // 未知=红色
                    break;
            }

            vertexColors.Add(vertexColor);
        }
    }



}

