using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class AllThePolygons : AbstractMeshGenerator//多边形mesh类
{
    [SerializeField, Range(3, 50)] private int numSides = 5;
    [SerializeField] private float radius=1;
    //多边形边数，大小3—50

   
    protected override void SetMeshNums()
    {
        numVertices = numSides;
        numTriangles = (numSides-2)*3;
        //numSides条边的多边形里面有numSides-1条三角形，每个三角形对应三个顶点，故为(numSides-2)*3
    }
    protected override void setVertices()
    {
        for(int i = 0; i < numSides; i++)
        {
            float angle = 2 * Mathf.PI * i / numSides;
            vertices.Add(new Vector3(radius*Mathf.Cos(angle), radius * Mathf.Sin(angle), 0));
            //实际上就是以原点为中心，以极坐标每次旋转i / numSides的角度，定义了正多边形每个顶点吧,
            //radius可以类比原的半径，即外接该正多边形的圆的半径
        }
    }
    protected override void setTriangles()
    {
        for(int i = 1; i < numSides-1; i++)
        {
            triangles.Add(0);
            triangles.Add(i+1);
            triangles.Add(i);
        }
        //定义多边形的每个三角形的顺序：初始顶点—第i+1个顶点—第i个顶点（顺时针）

    }

    protected override void setNormals()
    {

    }

    protected override void setTangents()
    {

    }


    protected override void setUvs()
    {
        for(int i=0;i<numVertices;i++)
        {
            Vector2 uv = new Vector2(vertices[i].x* 0.2f, vertices[i].y*0.2f);
            uvs.Add(uv);
        }
    }

    protected override void setVertexColors()
    {

    }

  
}
