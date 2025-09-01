using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UniqueVertQuads : AbstractMeshGenerator
//使用6个顶点组成的四边形（两个三角形的重合位置对应两个顶点而不是一个，分属于两个三角形）
{

    [SerializeField] private Vector3[] vs = new Vector3[4];
    protected override void SetMeshNums()
    {
        numVertices = 6;
        numTriangles = 6;
    }

    protected override void setNormals()
    {

    }

    protected override void setTangents()
    {

    }

    protected override void setTriangles()
    {
        
        triangles.Add(0);
        triangles.Add(1);
        triangles.Add(2);

        triangles.Add(3);
        triangles.Add(4);
        triangles.Add(5);
    }

    protected override void setUvs()
    {

    }

    protected override void setVertexColors()
    {

    }

    protected override void setVertices()
    {
        //按三角形顺序定义顶点，定义三角形时直接012345即可
        vertices.Add(vs[0]);
        vertices.Add(vs[1]);
        vertices.Add(vs[3]);

        vertices.Add(vs[0]);
        vertices.Add(vs[3]);
        vertices.Add(vs[2]);
    }
}
