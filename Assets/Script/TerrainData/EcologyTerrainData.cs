using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EcologyType { grassland, forest, river, soil, rocky, snowfield, lake,desert}

[CreateAssetMenu(fileName = "NewEcology", menuName = "Terrain/Ecology Data")]
public class EcologyTerrainData : AbstractTerrainData
{
    public EcologyType ecologyType;

    [Header("Ecology-Specific Properties")]
    public GameObject[] vegetationPrefabs;
    public float vegetationDensity = 0.1f;
    public Color groundColor = Color.green;

    public override string TypeName { get { return ecologyType.ToString(); } }

    public override void ApplyHeightModification(ref Vector3[] vertices, Bounds bounds)
    {
        // 生态通常不修改高度，但某些生态类型可能需要（如沼泽）
        ApplyHeight(ref vertices, bounds);
    }

    protected  void ApplyHeight(ref Vector3[] vertices, Bounds bounds)
    {
        // 沼泽地可能有一些轻微的高度变化
        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 vertex = vertices[i];
            float noise = Mathf.PerlinNoise(vertex.x * 0.1f, vertex.z * 0.1f) * 0.5f;
            vertex.y += noise * heightModifier;
            vertices[i] = vertex;
        }
    }

    public override void ApplyTextureCustomization(Material material)
    {
        // 根据生态类型设置材质属性
        material.SetColor("_GroundColor", groundColor);
        material.SetFloat("_TextureScale", textureScale);
    }

   
}