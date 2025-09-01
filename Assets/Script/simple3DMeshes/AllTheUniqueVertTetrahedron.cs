using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllTheUniqueVertTetrahedron : AbstractMeshGenerator
{
    [SerializeField] private Vector3[] vs = new Vector3[4];
    [SerializeField] private Gradient gradient;//用于定义每个顶点的颜色
    protected override void SetMeshNums()
    {
        numVertices = 12;//四面体有四个顶点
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
        for(int i = 0; i < numVertices; i++)
        {
            triangles.Add(i);
        }    
        

    }

    protected override void setUvs()
    {

    }

    protected override void setVertexColors()
    {
        for(int i=0;i<numVertices;i++)
        {
            vertexColors.Add(gradient.Evaluate((float)(i*100%13)/ numVertices));
        }
    }

    protected override void setVertices()
    {
        vertices.Add(vs[0]);
        vertices.Add(vs[2]);
        vertices.Add(vs[1]);

        //sides
        vertices.Add(vs[0]);
        vertices.Add(vs[3]);
        vertices.Add(vs[2]);

        vertices.Add(vs[2]);
        vertices.Add(vs[3]);
        vertices.Add(vs[1]);

        vertices.Add(vs[1]);
        vertices.Add(vs[3]);
        vertices.Add(vs[0]);
    }
}
