using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GeographyType
{
    Unknown, plain, plateau, peak, hillside, mountFoot, valley, hill, basin, 
    cave, ocean, canyon,slope }

// GeographyTerrainData.cs
[CreateAssetMenu(fileName = "NewGeography", menuName = "Terrain/Geography Data")]
public abstract class GeographyTerrainData : AbstractTerrainData
{
    public GeographyType geographyType;

    [Header("Geography-Specific Properties")]
    public float erosionFactor = 0.5f;
    public AnimationCurve heightProfile = AnimationCurve.Linear(0, 0, 1, 1);

    public override string TypeName { get { return geographyType.ToString(); } }

    public override void ApplyHeightModification(ref Vector3[] vertices, Bounds bounds)
    {
        // 根据地貌类型应用特定的高度修改
        ApplyHeight(ref vertices, bounds);
    }

    protected abstract void ApplyHeight(ref Vector3[] vertices, Bounds bounds);

    private void ApplyPlainHeight(ref Vector3[] vertices, Bounds bounds)
    {
        // 实现河流特有的高度处理
        // ...
    }

    public abstract override void ApplyTextureCustomization(Material material);
}
