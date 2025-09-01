using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProcGenChunk : AbstractLandscapeMeshGenerator
{
    private int xStartPos;
    private int zStartPos;
    private int xEndPos;
    private int zEndPos;

    private int zOuterStartPos;
    private int zOuterEndPos;
    private int xOuterStartPos;
    private int xOuterEndPos;

    private float uvScale;

    private List<Vector3> outerVertices = new List<Vector3>(); //(xResolution + 3) * (zResolution + 3)
    private List<int> outerTriangles = new List<int>();
    private List<Vector3> outerUVs = new List<Vector3>();


    public void InitInfiniteLandscape(Material mat, int xRes, int zRes, float meshScale, float yScale, int octaves, float lacunarity, float gain, float perlinScale, float uvScale, Vector2 startPosition)
    {
        this.material = mat;
        this.xResolution = xRes;
        this.zResolution = zRes;
        this.meshScale = meshScale;
        this.yScale = yScale;

        this.octaves = octaves;
        this.lacunarity = lacunarity;
        this.gain = gain;
        this.perlinScale = perlinScale;

        xStartPos = (int)startPosition.x;
        zStartPos = (int)startPosition.y;
        xEndPos = xStartPos + xRes;
        zEndPos = zStartPos + zRes;

        zOuterStartPos = zStartPos - 1;
        zOuterEndPos = zEndPos + 1;
        xOuterStartPos = xStartPos - 1;
        xOuterEndPos = xEndPos + 1;

        this.uvScale = uvScale;

        //No islands for now.
        type = FallOffType.None;
    }

    protected override void SetMeshNums()
    {
        numVertices = (xResolution + 1) * (zResolution + 1);  //number of vertices in x direction multiplied by number in z
        numTriangles = 6 * xResolution * zResolution; //This is 3 ints per geometric triangle * 2 geometric triangles per square * the number of triangles needed in the x direction * in the z direction

    }
    protected override void setVertices()
    {
        float xx, y, zz;

        NoiseGenerator noiseGenerator = new NoiseGenerator(octaves, lacunarity, gain, perlinScale);

        for (int z = zStartPos; z <= zEndPos; z++)
        {
            for (int x = xStartPos; x <= xEndPos; x++)
            {
                xx = ((float)x / xResolution) * meshScale;
                zz = ((float)z / zResolution) * meshScale;
                //y = yScale * noiseGenerator.GetValueNoise();
                y = yScale * noiseGenerator.GetFractalNoise(xx, zz);
                y = FallOff((float)x, y, (float)z);

                vertices.Add(new Vector3(xx, y, zz));
            }
        }
    }
    protected override void setTriangles()
    {
        int triCount = 0;//顶点的一维顺序，triCount=x*zresolution+z
        for (int z = zStartPos; z < zEndPos; z++)
        {
            for (int x = xStartPos; x < xEndPos; x++)
            {
                //第x行，第z列的(x,z)，与(x+1,z),(x,z+1)组成的三角形
                triangles.Add(triCount);
                triangles.Add(triCount + xResolution + 1);
                triangles.Add(triCount + 1);

                //第x行，第z+1列的(x,z+1)，与(x+1,z+1),(x+1,z+2)组成的三角形
                //由于x< xResolution,等号取不到，因此triCount + xResolution
                //实际上最大只有第x+1行的倒数第二个元素，不会越界
                triangles.Add(triCount + 1);
                triangles.Add(triCount + xResolution + 1);
                triangles.Add(triCount + xResolution + 2);

                triCount++;
            }
            triCount++;
        }
    }
    protected override void setNormals() { }

    protected override void setTangents() { }



    protected override void setUvs()
    {
        for (int z = 0; z <= zResolution; z++)
        {
            for (int x = 0; x <= xResolution; x++)
            {
                //uvs.Add(new Vector2(x/(uvScale*xResolution),z/(uvScale*zResolution)));
                uvs.Add(new Vector2(x / (uvScale * xResolution), z / (uvScale * zResolution)));
                //uv设置
            }
        }
    }

    protected override void setVertexColors()
    {
    }

}
