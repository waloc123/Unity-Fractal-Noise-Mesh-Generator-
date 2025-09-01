using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class MeshNormalsDisplayer : MonoBehaviour
{
    [SerializeField] private bool drawNormals;
    [SerializeField] private float normalLength;

    private void OnDrawGizmosSelected()
    {
        if(drawNormals)
        {
            Mesh mesh = GetComponent<MeshFilter>().sharedMesh;
            if(mesh!=null)
            {
                for(int i = 0; i < mesh.vertices.Length; i++)
                {
                    //遍历mesh的每个顶点和它对应的法线，在顶点位置绘制法线，注意将顶点和法线向量转换到世界空间
                    Vector3 v = transform.TransformPoint(mesh.vertices[i]);
                    Vector3 normal = transform.TransformDirection(mesh.normals[i]);

                    Gizmos.color = Color.blue;
                    Gizmos.DrawLine(v, v + normalLength*normal); 
                }
            }
        }
    }
}
