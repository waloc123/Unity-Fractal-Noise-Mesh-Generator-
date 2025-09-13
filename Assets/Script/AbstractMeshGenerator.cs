using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter)), RequireComponent(typeof(MeshRenderer)), RequireComponent(typeof(MeshCollider))]
[ExecuteInEditMode]
public abstract class AbstractMeshGenerator : MonoBehaviour
{

    [SerializeField] protected Material material;

    public List<Vector3> vertices;
    protected List<int> triangles;

    protected List<Vector3> normals;
    protected List<Vector2> uvs;
    protected List<Vector4> tangents;
    protected List<Color32> vertexColors;

    protected int numVertices;
    protected int numTriangles;

    protected Mesh mesh;
    protected MeshFilter meshFilter;
    protected MeshRenderer meshRenderer;
    protected MeshCollider meshCollider;

    public Bounds bounds;

    protected void Start()
    {
       
    }

    public void SetUp()
    {
        //Debug.Log("MeshGenerator");
        meshFilter = GetComponent<MeshFilter>();
        //meshFilter
        meshRenderer = GetComponent<MeshRenderer>();

        meshCollider = GetComponent<MeshCollider>();

        meshRenderer.material = material;
        InitMesh();

        CreateMesh();

        bounds = meshCollider.bounds;
    }

    public void Update()
    {
        //SetUp();
    }

    protected abstract void SetMeshNums();
    private void InitMesh()
    {
        vertices = new List<Vector3>();
        triangles = new List<int>();

        normals = new List<Vector3>();

        uvs = new List<Vector2>();
        tangents = new List<Vector4>();
        vertexColors = new List<Color32>();
    }

    protected void CreateMesh()
    {
        mesh = new Mesh();
        SetMeshNums();
        setVertices();
        setTriangles();

        setNormals();
        setVertexColors();
        setUvs();
        setTangents();

        if(isValidMesh())
        {
            //设置顶点和三角形的顺序不能颠倒
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);//mesh中有若干个子mesh，每个子mesh对应一个material，
                                            //这里的0代表设置子mesh0的三角形

            if (normals.Count==0)//未计算本类型normal时，采用mesh自动计算的normals
            {
                mesh.RecalculateNormals();
                normals.AddRange(mesh.normals);
            }
            if(tangents.Count==0)
            {
                mesh.RecalculateTangents();
                tangents.AddRange(mesh.tangents);
            }

            mesh.SetNormals(normals);
            mesh.SetTangents(tangents);
            mesh.SetUVs(0, uvs);
            mesh.SetColors(vertexColors);

            meshFilter.mesh = mesh;
            meshCollider.sharedMesh = mesh;
        }
      

    }

    protected  abstract void setVertices();
    protected abstract void setTriangles();

    protected abstract void setNormals();
    protected abstract void setUvs();
    protected abstract void setVertexColors();
    protected abstract void setTangents();

    protected bool isValidMesh()
    {

        string errorStr = "";

        errorStr += vertices.Count == numVertices ? "" : "Should be " + numVertices + "vertices,but there are" + vertices.Count + ". ";
        errorStr+= triangles.Count == numTriangles ? "" : "Should be " + numTriangles + "triangles,but there are" + triangles.Count + ". ";

        errorStr += (normals.Count == numVertices||normals.Count==0) ? "" : "Should be " + numVertices + "normals,but there are" + normals.Count + ". ";
        errorStr += (tangents.Count == numVertices || tangents.Count == 0) ? "" : "Should be " + numVertices + "tangents,but there are" + tangents.Count + ". ";
        errorStr += (uvs.Count == numVertices || uvs.Count == 0) ? "" : "Should be " + numVertices + "uvs,but there are" + uvs.Count + ". ";
        errorStr += (vertexColors.Count == numVertices || vertexColors.Count == 0) ? "" : "Should be " + numVertices + "vertexColors,but there are" + vertexColors.Count + ". ";

        bool isValid = string.IsNullOrEmpty(errorStr);
        if(!isValid)
        {
            Debug.LogError("Not Drawing Mesh" + errorStr);
        }

        return isValid;
    }
  
}
