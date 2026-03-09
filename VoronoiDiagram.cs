using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class MapBiome
{
    public string name;
    public Color color;
}

public class VoronoiDiagram : MonoBehaviour
{
    public int mapWidth;
    public int mapHeight;

    [Header("Region Settings")]
    public int numOfRegions = 5;
    public List<MapBiome> biomes;

    [Header("Island Mask")]
    public Texture2D islandMask;
    [Range(0f, 1f)] public float landThreshold = 0.5f;

    [Header("Base Terrain")]
    [SerializeField] private Color baseTerrainColor = new Color(0.2f, 0.7f, 0.2f, 1f);


    public int seed;
    public bool useRandomSeed;

    public Renderer textureRenderer;
    public Texture2D GeneratedTexture { get; private set; }
    public bool IsGenerated { get; private set; }

    private Vector2Int[] points;
    private Color[] regionColors;

    // Instanced material to avoid mutating shared assets
    private Material terrainMaterialInstance;

    public void GenerateDiagram(bool forceRegenerate = false)
    {
        if (IsGenerated && !forceRegenerate) return;
        if (biomes == null || biomes.Count == 0) return;

        // --- Generate Voronoi texture as internal data (not rendered) ---
        GeneratedTexture = new Texture2D(mapWidth, mapHeight);
        GeneratedTexture.filterMode = FilterMode.Point;
        GeneratedTexture.wrapMode = TextureWrapMode.Clamp;

        GeneratePoints();

        for (int x = 0; x < mapWidth; x++)
        {
            for (int y = 0; y < mapHeight; y++)
            {
                float nearestDistance = Mathf.Infinity;
                int nearestPointIndex = 0;

                for (int i = 0; i < points.Length; i++)
                {
                    float dist = Vector2Int.Distance(new Vector2Int(x, y), points[i]);
                    if (dist < nearestDistance)
                    {
                        nearestDistance = dist;
                        nearestPointIndex = i;
                    }
                }

                GeneratedTexture.SetPixel(x, y, regionColors[nearestPointIndex]);
            }
        }

        GeneratedTexture.Apply();

        // --- Apply solid base color to the terrain (no Voronoi texture on the plane) ---
        ApplyBaseTerrainColor();

        IsGenerated = true;
    }

    /// <summary>
    /// Applies a solid base color to the terrain renderer using an instanced URP Lit material.
    /// Uses _BaseColor property directly (no texture hack needed).
    /// The Voronoi texture is kept only as internal data for spawning logic.
    /// </summary>
    private void ApplyBaseTerrainColor()
    {
        if (textureRenderer == null) return;

        // Create an instanced material with URP Lit shader for proper lighting & shadow support
        if (terrainMaterialInstance == null)
        {
            Shader litShader = Shader.Find("Universal Render Pipeline/Lit");
            if (litShader == null)
            {
                Debug.LogError("VoronoiDiagram: URP Lit shader not found! Shadows will not work.");
                return;
            }

            terrainMaterialInstance = new Material(litShader);
            terrainMaterialInstance.name = "TerrainBase (Instance)";

            // Configure surface type: Opaque, low smoothness for natural terrain look
            terrainMaterialInstance.SetFloat("_Surface", 0f);
            terrainMaterialInstance.SetFloat("_Smoothness", 0.1f);
            terrainMaterialInstance.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Geometry;

            textureRenderer.material = terrainMaterialInstance;

            // Explicitly enable shadow receiving and casting
            textureRenderer.receiveShadows = true;
            textureRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        }

        // URP Lit uses _BaseColor directly — no 1x1 texture hack needed
        terrainMaterialInstance.SetColor("_BaseColor", baseTerrainColor);
    }

    private void GeneratePoints()
    {
        if (useRandomSeed) seed = Random.Range(0, 1000000);
        Random.InitState(seed);

        points = new Vector2Int[numOfRegions];
        regionColors = new Color[numOfRegions];

        // Shuffle the biome list
        List<MapBiome> shuffledBiomes = new List<MapBiome>(biomes);
        for (int i = 0; i < shuffledBiomes.Count; i++)
        {
            MapBiome temp = shuffledBiomes[i];
            int randomIndex = Random.Range(i, shuffledBiomes.Count);
            shuffledBiomes[i] = shuffledBiomes[randomIndex];
            shuffledBiomes[randomIndex] = temp;
        }

        // Generate points only inside the island
        for (int i = 0; i < numOfRegions; i++)
        {
            Vector2Int point = GetRandomPointInIsland();
            points[i] = point;

            if (shuffledBiomes.Count > 0)
            {
                regionColors[i] = shuffledBiomes[i % shuffledBiomes.Count].color;
            }
        }
    }

    private Vector2Int GetRandomPointInIsland()
    {
        // No mask — return a random point anywhere
        if (islandMask == null)
        {
            return new Vector2Int(Random.Range(0, mapWidth), Random.Range(0, mapHeight));
        }

        // Mask exists — keep sampling until we find a point inside the island
        int maxAttempts = 1000;
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            int x = Random.Range(0, mapWidth);
            int y = Random.Range(0, mapHeight);

            // Convert to UV coordinates
            float u = (float)x / mapWidth;
            float v = (float)y / mapHeight;

            // Sample the mask
            int px = Mathf.Clamp(Mathf.FloorToInt(u * (islandMask.width - 1)), 0, islandMask.width - 1);
            int py = Mathf.Clamp(Mathf.FloorToInt(v * (islandMask.height - 1)), 0, islandMask.height - 1);

            if (islandMask.GetPixel(px, py).grayscale >= landThreshold)
            {
                return new Vector2Int(x, y);
            }
        }

        // Fallback to center if no valid point was found
        Debug.LogWarning("VoronoiDiagram: Could not find a point inside the island, using center.");
        return new Vector2Int(mapWidth / 2, mapHeight / 2);
    }



    private void OnDestroy()
    {
        // Clean up instanced material to prevent memory leaks
        if (terrainMaterialInstance != null)
        {
            if (Application.isPlaying)
                Destroy(terrainMaterialInstance);
            else
                DestroyImmediate(terrainMaterialInstance);
        }
    }
}