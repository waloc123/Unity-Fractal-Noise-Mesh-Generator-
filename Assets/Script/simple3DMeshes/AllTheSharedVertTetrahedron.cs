using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllTheSharedVertTetrahedron :AbstractMeshGenerator
    //四面体类，最简单的三维体
{
    [SerializeField] private Vector3[] vs = new Vector3[4];
    protected override void SetMeshNums()
    {
        numVertices = 4;//四面体有四个顶点
        numTriangles = 12;//四面体有四个三角形面
    }

    protected override void setNormals()
    {

    }

    protected override void setTangents()
    {

    }

    protected override void setTriangles()
    {
        //base
        triangles.Add(0);
        triangles.Add(2);
        triangles.Add(1);

        //sides
        triangles.Add(0);
        triangles.Add(3);
        triangles.Add(2);

        triangles.Add(2);
        triangles.Add(3);
        triangles.Add(1);

        triangles.Add(1);
        triangles.Add(3);
        triangles.Add(0);

    }

    protected override void setUvs()
    {

    }

    protected override void setVertexColors()
    {

    }

    protected override void setVertices()
    {
        vertices.AddRange(vs);
    }
}
