using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LandScapeGenerator3D : AbstractLandscapeMeshGenerator
{
    //[SerializeField] private int xResolution = 20;
    //[SerializeField] private int zResolution=20;
    [SerializeField] private float xScale = 1;
    [SerializeField] private float zScale = 1;
    //[SerializeField] private float yScale = 1;


    //[SerializeField, Range(1, 8)] private int octaves = 1;//倍频/层数）：要叠加多少层噪声。
   // [SerializeField] private float lacunarity = 2;//（间隙度）：每增加一层，频率的变化倍数（通常 > 1.0）。
    //[SerializeField, Range(0, 1)] private float gain = 0.5f;//（增益/持久度）：每增加一层，振幅的变化倍数（通常 < 1.0）。
    //[SerializeField] private float perlinScale = 1;

    [SerializeField] private float uvScale = 1;

    [SerializeField] private int seed;//随机数种子

    [SerializeField] private Gradient gradient;
    [SerializeField] private float vertexColorHeightMin = -10;
    [SerializeField] private float vertexColorHeightMax = 15;

    //[SerializeField] private FallOffType type;
    //[SerializeField] private float fallOffSize;
    //[SerializeField] private float seaLevel;

    protected override void SetMeshNums()
    {
        //there are resolution numbers of vertices across the top，*2 for top and bottom
        numVertices = (xResolution + 1) * (zResolution + 1);  //number of vertices in x direction multiplied by number in z
        numTriangles = 6 * xResolution * zResolution; //This is 3 ints per geometric triangle * 2 geometric triangles per square * the number of triangles needed in the x direction * in the z direction

    }
    protected override void setVertices()
    {
        float xx, y, zz;

        Random.InitState(seed);
        NoiseGenerator noiseGenerator = new NoiseGenerator(octaves, lacunarity, gain, perlinScale);

        for(int z=0;z<=zResolution;z++)
        {
            for(int x=0;x<=xResolution;x++)
            {
                xx = ((float)x / xResolution) * xScale;
                zz = ((float)z / zResolution) * zScale;
                //y = yScale * noiseGenerator.GetValueNoise();
                y = yScale * noiseGenerator.GetFractalNoise(xx, zz);
                y = FallOff((float)x, y, (float)z);

                vertices.Add(new Vector3(xx, y, zz));
            }
        }
    }
    protected override void setTriangles()
    {
        int triCount = 0;//顶点的一维顺序，triCount=x*zresolution+z
        for (int z = 0; z < zResolution; z++)
        {
            for (int x = 0; x < xResolution; x++)
            {
                //第x行，第z列的(x,z)，与(x+1,z),(x,z+1)组成的三角形
                triangles.Add(triCount);
                triangles.Add(triCount+xResolution+1);
                triangles.Add(triCount+1);

                //第x行，第z+1列的(x,z+1)，与(x+1,z+1),(x+1,z+2)组成的三角形
                //由于x< xResolution,等号取不到，因此triCount + xResolution
                //实际上最大只有第x+1行的倒数第二个元素，不会越界
                triangles.Add(triCount+1);
                triangles.Add(triCount + xResolution + 1);
                triangles.Add(triCount + xResolution+2);

                triCount++;
            }
            triCount++;
        }
    }
    protected override void setNormals() { }

    protected override void setTangents() { }



    protected override void setUvs() { 
        for(int z=0;z<=zResolution;z++)
        {
            for(int x=0;x<=xResolution;x++)
            {
                //uvs.Add(new Vector2(x/(uvScale*xResolution),z/(uvScale*zResolution)));
                uvs.Add(new Vector2(x / (uvScale * xResolution), z / (uvScale * zResolution)));
                //uv设置
            }
        }
    }

    protected override void setVertexColors() {
        float dist = vertexColorHeightMax - vertexColorHeightMin;
        for (int i=0;i<numVertices;i++)
        {
            float diff = (vertices[i].y - vertexColorHeightMin) / dist;
            vertexColors.Add(gradient.Evaluate(diff));
        }
    }


    private float FallOff(float x,float height,float z)
    {
        //shift the coordinates to the centre
        x = x - xResolution / 2f;//到x轴中心节点的距离（节点个数）
        z = z - zResolution / 2f;//到z轴中心节点的距离（节点个数）

        float fallOff = 0;
        switch (type)
        {
            case FallOffType.None:
                return height;

            case FallOffType.Circular:
                fallOff= Mathf.Sqrt(x * x + z * z) / fallOffSize;
                return GetHeight(fallOff, height);
            case FallOffType.RoundedSquare:
                fallOff = Mathf.Sqrt(x * x + z * z) / fallOffSize;
                fallOff = Mathf.Sqrt(x * x * x * x + z * z * z * z) / fallOffSize;
                return GetHeight(fallOff, height);
            default:
                return height;
        }
    }

    private float GetHeight(float fallOff,float height)
    {
        //falloff is 0,0 in the centre and then increases outwards
        if (fallOff < 1)
        {
            //Make the gradient softer. This is the smoothstep function
            fallOff = fallOff * fallOff * (3 - 2 * fallOff);

            //gradiate the height
            height = height - fallOff * (height - seaLevel);
        }
        else
        {
            height = seaLevel;
        }

        return height;
    }
}
