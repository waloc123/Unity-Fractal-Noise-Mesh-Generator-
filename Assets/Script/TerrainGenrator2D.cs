using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerrainGenrator2D : AbstractMeshGenerator
{
    [SerializeField] private int resolution=20;
    [SerializeField] private float xScale=1;
    [SerializeField] private float yScale=1;

    [SerializeField] private float meshHeight = 1;

    [SerializeField, Range(1, 8)] private int octaves = 1;//倍频/层数）：要叠加多少层噪声。
    [SerializeField] private float lacunarity = 2;//（间隙度）：每增加一层，频率的变化倍数（通常 > 1.0）。
    [SerializeField, Range(0, 1)] private float gain = 0.5f;//（增益/持久度）：每增加一层，振幅的变化倍数（通常 < 1.0）。
    [SerializeField] private float perlinScale = 1;

    [SerializeField] private int seed;//随机数种子

    protected override void SetMeshNums() {
        //there are resolution numbers of vertices across the top，*2 for top and bottom
        numVertices = 2*resolution;
        numTriangles = 6*(resolution-1);

    }
    protected override void setVertices()
    {
        float x=0, y = 0;
        Vector3[] vs = new Vector3[numVertices];

        Random.InitState(seed);
        NoiseGenerator noiseGenerator = new NoiseGenerator(octaves,lacunarity,gain,perlinScale);

        for (int i=0;i<resolution;i++)
        {
            x = ((float)i / resolution)*xScale;
            //y = yScale*noiseGenerator.GetValueNoise();
            y = yScale * noiseGenerator.GetFractalNoise(x, 0);

            vs[i] = new Vector3(x, y, 0);
            vs[i+resolution]=new Vector3(x, y-meshHeight, 0);
        }

        vertices.AddRange(vs);
    }
    protected override void setTriangles() {

        for(int i=0;i<resolution-1;i++)
        {
            //平面Noise图，三角形设置为相邻的两个同侧点和一个对侧点组成三角形
            triangles.Add(i);
            triangles.Add(i + resolution+1);
            triangles.Add(i+resolution);

            triangles.Add(i);
            triangles.Add(i + 1);
            triangles.Add(i + resolution + 1);
        }
    }
    protected override void setNormals() { }

    protected override void setTangents() { }



    protected override void setUvs(){}

    protected override void setVertexColors() { }

}
