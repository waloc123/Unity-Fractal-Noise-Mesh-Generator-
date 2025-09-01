using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllTheQuads : AbstractMeshGenerator
    
{

    [SerializeField] private Vector3[] vs=new Vector3[4];
    protected override void SetMeshNums()
    {
        numVertices = 4;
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
       //三角形定义顺序
        triangles.Add(0);
        triangles.Add(3);
        triangles.Add(2);

        triangles.Add(0);
        triangles.Add(1);
        triangles.Add(3);
        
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
