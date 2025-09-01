using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter)),RequireComponent(typeof(MeshRenderer)),RequireComponent(typeof(MeshCollider))]
[ExecuteInEditMode]
public class MyTriangle : AbstractMeshGenerator
{
    
    [SerializeField] private Vector3[] vs = new Vector3[3];
    [SerializeField] private bool resversedTriangle;

  

   
    protected override  void setVertices()
    {
        vertices.AddRange(vs);
    }

    protected override void setTriangles()
    {
        if(!resversedTriangle)
        {
            triangles.Add(0);
            triangles.Add(1);
            triangles.Add(2);
            //mesh从顶点0开始，连接到顶点1，再连接到顶点2
        }
        else
        {
            triangles.Add(0);
            triangles.Add(2);
            triangles.Add(1);
            //mesh从顶点0开始，连接到顶点2，再连接到顶点1
        }
    }

    protected override void SetMeshNums()
    {
        numVertices = 3;
       numTriangles = 3;
       
    }

    protected override void setNormals()
    {
       
    }

    protected override void setTangents()
    {
        
    }

    protected override void setUvs()
    {
        
    }

    protected override void setVertexColors()
    {
       
    }
}
