using System.Collections;
using System.Collections.Generic;
using UnityEngine;



//地貌枚举类型

//生态枚举类型

//定义一个TerrainData抽象基类，并设置一系列封装好的基础方法，让各种类型基础它，
//利用虚函数进行多态实现细分，贴图，资源放置等等操作

//但既然是基类，总会需要发挥点作用，至少设置material，texture可以在基类实现

public abstract class AbstractTerrainData : ScriptableObject
{
    public abstract string TypeName { get; }
    public List<Material> baseMaterials;
    public List<Texture2D> baseTexture;

    // 地形特有的属性
    [Header("Common Terrain Properties")]
    public float heightModifier = 1.0f;
    public float textureScale = 1.0f;
    public Color debugColor = Color.white;

    // 抽象方法，由具体子类实现

    //应该在start或者awake调用
    public void Init(List<Material> materials,List<Texture2D> textures)
    {
        this.baseMaterials = materials;
        this.baseTexture = textures;

        //当然，也可也直接新建material，或者从asset路径读取
    }
    public abstract void ApplyHeightModification(ref Vector3[] vertices, Bounds bounds);
    public abstract void ApplyTextureCustomization(Material material);
    public virtual void PlaceSpecialFeatures(Transform parent) { }
}