using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllTheCubes : AbstractMeshGenerator
    //正方体/正六面体类
{
    [SerializeField] private Vector3[] vs = new Vector3[8]{
            new Vector3(-0.5f, -0.5f, -0.5f), // 0 左前下
            new Vector3( 0.5f, -0.5f, -0.5f), // 1 右前下
            new Vector3( 0.5f,  0.5f, -0.5f), // 2 右前上
            new Vector3(-0.5f,  0.5f, -0.5f), // 3 左前上
            new Vector3(-0.5f, -0.5f,  0.5f), // 4 左后下
            new Vector3( 0.5f, -0.5f,  0.5f), // 5 右后下
            new Vector3( 0.5f,  0.5f,  0.5f), // 6 右后上
            new Vector3(-0.5f,  0.5f,  0.5f)  // 7 左后上
        };

    int[] triangleList = new int[36]
      {
            // 前面 (Z-)
            0, 2, 1, 0, 3, 2,
            // 右面 (X+)
            1, 2, 6, 1, 6, 5,
            // 后面 (Z+)
            5, 6, 7, 5, 7, 4,
            // 左面 (X-)
            4, 7, 3, 4, 3, 0,
            // 上面 (Y+)
            3, 7, 6, 3, 6, 2,
            // 下面 (Y-)
            4, 0, 1, 4, 1, 5
      };


    protected override void SetMeshNums()
    {
        numVertices = 36;//六面体有6个面，12个三角形，每个三角形独有顶点共12*3=36个顶点
        numTriangles = 36;//四面体有四个三角形面
    }

    protected override void setNormals()
    {

    }

    protected override void setTangents()
    {

    }

    protected override void setTriangles()
    {

        for(int i=0;i<numTriangles;i++)
        {
            triangles.Add(i);
        }
    }

    protected override void setUvs()
    {

    }

    protected override void setVertexColors()
    {

    }

    protected override void setVertices()
    {
        for(int i = 0; i < numVertices; i++)
        {
            vertices.Add(vs[triangleList[i]]);
        }
    }
}
