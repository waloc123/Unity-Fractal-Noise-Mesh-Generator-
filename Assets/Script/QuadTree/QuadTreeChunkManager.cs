using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuadTreeChunkManager : MonoBehaviour
{
     static public Vector3 baseCenter=new Vector3(0,0,0);
    //如果要有多个QuadTreeChunkManager类对象，这个basecenter就不能用了

    static public Vector2 size;
    [SerializeField] private GameObject chunkPrefab;
    [SerializeField] private Material chunkMaterial;
    [SerializeField] private int xResolution = 20, zResolution = 20;
    [SerializeField] private float meshScale = 1, yScale = 10;
    [SerializeField] private int octaves = 4;
    [SerializeField] private float lacunarity = 2, gain = 0.5f, perlinScale = 0.1f, uvScale = 1;
    [SerializeField] private int maxLevel = 4;
    [SerializeField] private Vector2 perlinOffset;
    [SerializeField] private float[] splitDistances;

    [SerializeField] private int chunkVerticeNumX = 50;
    [SerializeField] private int chunkVerticeNumZ = 50;
    [SerializeField] private float NoiseYScale = 3.0f;
    //使用NoiseYscale控制噪声本身的y轴缩放（即操作函数图像），而yScale更类似于空间缩放，需要根据场景大小动态调整
    //高度缩放


    private QuadMeshChunkNode root;

    void Start()
    {
        size = new Vector2(20, 20);
        //Bounds world = new Bounds(Vector3.zero, new Vector3(xResolution * meshScale * Mathf.Pow(2, maxLevel), 0, zResolution * meshScale * Mathf.Pow(2, maxLevel)));
        QuadMeshChunkNode.maxLevel = maxLevel;
        root = new QuadMeshChunkNode(baseCenter,size, 0, chunkPrefab, this.transform, chunkMaterial, xResolution, 
            zResolution, meshScale, yScale, octaves, lacunarity, gain, perlinScale, uvScale,perlinOffset,chunkVerticeNumX,chunkVerticeNumZ, NoiseYScale);
        UpdateNode(root);
    }

   

    private void UpdateNode(QuadMeshChunkNode node)
    {
        
        bool shouldSplit = node.ShouldSplit();

        if (shouldSplit)
            node.SubDivide(chunkPrefab, this.transform, chunkMaterial, xResolution, zResolution, meshScale, yScale, octaves, lacunarity, gain, perlinScale, uvScale,perlinOffset);

        if (!node.isLeaf)
            foreach (var c in node.children)
                UpdateNode(c);
    }

    private void OnDestroy()
    {
        if (root != null) root.DestroySelf();
    }
}
