using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProcedureInfiniteGenerator : MonoBehaviour
{
	[SerializeField] ProcGenChunk landScapePrefab;
	
	[SerializeField] private Material material;

	[SerializeField] protected int xResolution = 20;
	[SerializeField] protected int zResolution = 20;

	[SerializeField] protected float meshScale = 1;
	[SerializeField] protected float yScale = 1;

	[SerializeField, Range(1, 8)] protected int octaves = 1;
	[SerializeField] protected float lacunarity = 2;
	[SerializeField, Range(0, 1)] protected float gain = 0.5f; //needs to be between 0 and 1 so that each octave contributes less to the final shape.
	[SerializeField] protected float perlinScale = 1;
	[SerializeField] private float uvScale = 1;

	[SerializeField] protected FallOffType type;
	[SerializeField] protected float fallOffSize;
	[SerializeField] protected float seaLevel;



    private void Awake()
    {
		ProcGenChunk topLeft = CreateTerrainChunk(new Vector2(0, 2 * zResolution));
		ProcGenChunk topMiddle = CreateTerrainChunk(new Vector2(xResolution, 2 * zResolution));
		ProcGenChunk topRight = CreateTerrainChunk(new Vector2(2 * xResolution, 2 * zResolution));

		ProcGenChunk midLeft = CreateTerrainChunk(new Vector2(0, zResolution));
		ProcGenChunk middle = CreateTerrainChunk(new Vector2(xResolution, zResolution));
		ProcGenChunk midRight = CreateTerrainChunk(new Vector2(2 * xResolution, zResolution));

		ProcGenChunk bottomLeft = CreateTerrainChunk(new Vector2(0, 0));
		ProcGenChunk bottomMiddle = CreateTerrainChunk(new Vector2(xResolution, 0));
		ProcGenChunk bottomRight = CreateTerrainChunk(new Vector2(2 * xResolution, 0));
	}

	private ProcGenChunk CreateTerrainChunk(Vector2 position)
    {
		ProcGenChunk chunk = Instantiate(landScapePrefab);
		chunk.InitInfiniteLandscape(material, xResolution, zResolution, meshScale, yScale, octaves, lacunarity, gain, perlinScale, uvScale, position);

		chunk.transform.SetParent(this.transform);
		return chunk;
	}
}
