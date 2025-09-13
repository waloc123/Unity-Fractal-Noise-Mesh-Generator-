using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuadMeshChunkNode 
{
    public static int maxLevel;//细分层级

    //public Bounds bounds;//先用现成的Bounds类型来描述边界范围吧，以后可以试试更简化的类型，毕竟只是二维

    public Vector2 center;
    public Vector2 size;

    public QuadMeshChunkNode[] children;
    public int level;
    public TerrainMeshChunk chunk;
    public bool isLeaf => children == null;

    private int chunkVerticeNumX = 20;
    private int chunkVerticeNumZ = 20;

    private float NoiseYScale;

    public GeographyType selfGeoType;
    ChunkStatics[] childStatics;
    GeographyType[] childGeoTypes;


    public QuadMeshChunkNode(Vector2 center, Vector2 size, int level, GameObject chunkPrefab, Transform parent, Material mat,
      int xRes, int zRes, float meshScale, float yScale, int octaves, float lacunarity, float gain,
      float perlinScale, float uvScale,Vector2 perlinOffset, int chunkVerticeNumX, int chunkVerticeNumZ, float noiseYScale)
    {
        this.center = center;
        this.size = size;
        this.level = level;
        this.NoiseYScale = noiseYScale;
        children = null;

        selfGeoType = GeographyType.Unknown;
        GameObject go = Object.Instantiate(chunkPrefab, parent);
        chunk = go.GetComponent<TerrainMeshChunk>();

        Vector2 startPos = new Vector2(center.x - size.x / 2f, center.y - size.y / 2f);

        chunk.InitInfiniteLandscape(mat, chunkVerticeNumX, chunkVerticeNumZ, meshScale, yScale,
            octaves, lacunarity, gain, perlinScale, perlinOffset, uvScale, startPos, size, NoiseYScale);
        //使用NoiseYscale控制噪声本身的y轴缩放（即操作函数图像），而yScale更类似于空间缩放，需要根据场景大小动态调整
        //高度缩放

        chunk.transform.SetParent(parent.transform);
        chunk.SetUp();
        if (chunk.vertices == null)
            Debug.Log("error0");

        // 关键修正：不设置position，让Mesh顶点包含所有位置信息
        // go.transform.position = new Vector3(center.x, 0, center.y);
        go.transform.position = Vector3.zero; // 或者直接设置为

        //Debug.Log($"GameObject位置: {go.transform.position}");
    }

    //网格节点细分，将size*size的chunk分为四个（0.5size）*（0.5size）的上下左右四个chunk，并将当前节点原本的大chunk隐藏
    // 修改SubDivide方法，根据子块类型调整顶点数量
    public void SubDivide(GameObject chunkPrefab, Transform parent, Material mat,
                      int xRes, int zRes, float meshScale, float yScale, int octaves,
                      float lacunarity, float gain, float perlinScale, float uvScale, Vector2 perlinOffset)
    {
        if (!isLeaf || level == maxLevel) return;

        // 预计算子块类型
        Vector2 childSize = size / 2f;
        GeographyType[] childTypes = new GeographyType[4];

        children = new QuadMeshChunkNode[4];
        float offsetX = size.x / 4f;
        float offsetY = size.y / 4f;

        Vector2[] childCenters = new Vector2[4]
        {
            new Vector2(center.x - offsetX, center.y - offsetY), // 左下
            new Vector2(center.x + offsetX, center.y - offsetY), // 右下
            new Vector2(center.x - offsetX, center.y + offsetY), // 左上
            new Vector2(center.x + offsetX, center.y + offsetY)  // 右上
        };

        for (int i = 0; i < 4; i++)
        {
            // 根据子块类型动态调整顶点数量
            int childVertX = chunkVerticeNumX / 2;
            int childVertZ = chunkVerticeNumZ / 2;

            // 对于复杂地形，增加顶点数量
            if (childTypes[i] == GeographyType.peak || childTypes[i] == GeographyType.valley)
            {
                childVertX = (int)(childVertX * 3.0f);
                childVertZ = (int)(childVertZ * 3.0f);
            }
            // 对于简单地形，减少顶点数量
            else if (childTypes[i] == GeographyType.plain)
            {
                childVertX = (int)(childVertX * 0.5f);
                childVertZ = (int)(childVertZ * 0.5f);
            }

            // 确保顶点数至少为最小值
            childVertX = Mathf.Max(8, childVertX);
            childVertZ = Mathf.Max(8, childVertZ);

            children[i] = new QuadMeshChunkNode(
                childCenters[i], childSize, level + 1, chunkPrefab, parent, mat,
                xRes, zRes, meshScale, yScale, octaves, lacunarity, gain,
                perlinScale, uvScale, perlinOffset, childVertX, childVertZ
            ,NoiseYScale);

            // 设置子节点的地理类型
            children[i].selfGeoType = childTypes[i];
            
        }

        // 隐藏自己
        if (chunk != null)
            chunk.gameObject.SetActive(false);
    }
    public void Merge()
    {
        if(children== null) return;
        for (int i = 0; i < 4; i++)
        {
            children[i].DestroySelf();
        }
        children = null;
        chunk.gameObject.SetActive(true);
    }

    


    public void DestroySelf()
    {
        if (!isLeaf)
            foreach (var c in children)
                c.DestroySelf();
        Object.Destroy(chunk.gameObject);
    }

    public List<TerrainMeshChunk> QueryAreaForChunk(Vector2 min, Vector2 max)
    {
        if (!Overlaps(min, max)) return null;//如果区域没有重叠，返回空

        List<TerrainMeshChunk> result = new List<TerrainMeshChunk>();
        result.Add(chunk);
        //递归查询子节点
        foreach (QuadMeshChunkNode node in children)
        {

            result.AddRange(node.QueryAreaForChunk(min,max));
        }

        return result;
    }


    public bool Overlaps(Vector2 min, Vector2 max)
    {
        var (boundMin, boundMax) = (center - Vector2.one * size / 2, center + Vector2.one * size / 2);

        if (min.x <= boundMax.x && max.x >= boundMin.x &&
               min.y <= boundMax.y && max.y >= boundMin.y)
            return true;

        return false;
    }

    // 判断参数min和max围成的矩形区域是否和划分子区域的十字分割线中的任意一根有交叉
    public bool CrossSplitLine(Vector2 min, Vector2 max)
    {
        // AABB的x和y的任意一个轴上，如果跨过了0点，则代表压线
        if ((min.x < center.x && max.x > center.x) || (min.y < center.y && max.y > center.y))
            return true;

        return false;
    }


    public void CalculateChunkGeoType()
    {

    }

    public bool ShouldSplit()
    {
        //Debug.Log("shouldSplit");
        if (selfGeoType == GeographyType.Unknown)
        {
            //Debug.Log("CalculateSelfGeographyType");
            CalculateSelfGeographyType();

        }
        chunk.geographyType = this.selfGeoType;
        chunk.SetUp();
        Debug.Log("level:"+this.level+"   ,"+selfGeoType.ToString()+","+ chunk.geographyType.ToString());
        // 1. 检查是否达到最大层级
        if (level >= maxLevel)
            return false;

        // 2. 如果还没有计算本地块类型，先计算
        int childVerticeNumX = chunkVerticeNumX / 2;
        int childVerticeNumZ = chunkVerticeNumZ / 2;
        // 3. 预计算四个子块的地理类型
        childStatics = new ChunkStatics[4];
        childGeoTypes=new GeographyType[4];
        for (int i = 0; i < 4; i++)
        {
            int xStart, zStart;
            switch (i)
            {
                case 0: // 左下
                    xStart = 0;
                    zStart = 0;
                    break;
                case 1: // 右下
                    xStart = childVerticeNumX;
                    zStart = 0;
                    break;
                case 2: // 左上
                    xStart = 0;
                    zStart = childVerticeNumZ;
                    break;
                case 3: // 右上
                    xStart = childVerticeNumX;
                    zStart = childVerticeNumZ;
                    break;
                default:
                    xStart = 0;
                    zStart = 0;
                    break;
            }

            childStatics[i] = chunk.PreviewChildChunkStatistics(xStart, zStart, childVerticeNumX, childVerticeNumZ);
            if (GeoTerrainEvaluator.Instance == null) Debug.Log("error4");
            childGeoTypes[i] = GeoTerrainEvaluator.Instance.EvaluateGeography(childStatics[i]);
            //Debug.Log(childGeoTypes[i]);
        }

        // 4. 判断子块之间类型是否一致
        bool childrenConsistent = true;
        for (int i = 1; i < 4; i++)
        {
            if (childGeoTypes[i] != childGeoTypes[0])
            {
                childrenConsistent = false;
                break;
            }
        }

        // 5. 判断子块与父块类型是否一致
        bool consistentWithParent = childrenConsistent && (childGeoTypes[0] == selfGeoType);

        if (selfGeoType == GeographyType.peak) consistentWithParent = false;

        if (selfGeoType == GeographyType.plain) consistentWithParent = true;
        // 6. 决策：如果子块类型不一致或与父块不一致，则需要细分
        return !consistentWithParent;
    }

    private void CalculateSelfGeographyType()
    {
        // 获取当前节点的统计数据（如果chunk已生成，直接从chunk获取；否则预计算）
        ChunkStatics stats= chunk.stats; 

        // 评估地理类型
        selfGeoType = GeoTerrainEvaluator.Instance.EvaluateGeography(stats);
    }

    public void updateChunk()
    {
        chunk.SetUp();
    }
}
