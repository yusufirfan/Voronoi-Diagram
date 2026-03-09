# Voronoi Diagram Biome Generator

A Unity script that generates Voronoi diagram-based biome maps for procedural terrain. Useful for assigning biome regions (forests, deserts, plains, etc.) across an island or map.

> **Based on the code by [Peer Play](https://www.youtube.com/watch?v=-fYI_5hQcOI).** This implementation extends and adapts his original Voronoi diagram approach for Unity.

---

![Voronoi Diagram Preview](voronoi.png)

## Features

- **Voronoi Region Generation** — Distributes random seed points and partitions the map into nearest-neighbor biome regions.
- **Custom Biomes** — Define any number of biomes with custom names and colors via the Inspector.
- **Island Masking** — Optionally constrain biome seed points to land areas using a grayscale island mask texture.
- **Seed Control** — Use a fixed seed for reproducible results, or enable random seed generation.
- **URP Support** — Applies a solid base terrain color using Unity's Universal Render Pipeline (URP) Lit shader with proper shadow support.
- **Memory Safe** — Cleans up instanced materials on destroy to prevent memory leaks.

## How It Works

1. Random seed points are generated within the map bounds (or within the island mask, if provided).
2. Each pixel is assigned the color of the nearest seed point, creating a Voronoi partition.
3. The resulting texture is stored internally for use by other systems (e.g., spawning logic), while the terrain renderer displays a solid base color.

## Setup

1. Attach `VoronoiDiagram` to a GameObject in your scene.
2. Configure the following in the Inspector:

| Property                   | Description                                                     |
| -------------------------- | --------------------------------------------------------------- |
| **Map Width / Height**     | Resolution of the generated Voronoi texture.                    |
| **Num Of Regions**         | Number of biome regions to generate.                            |
| **Biomes**                 | List of biomes, each with a name and color.                     |
| **Island Mask**            | _(Optional)_ Grayscale texture — white = land, black = water.   |
| **Land Threshold**         | Minimum grayscale value to count as land (0–1).                 |
| **Base Terrain Color**     | Solid color applied to the terrain renderer.                    |
| **Seed / Use Random Seed** | Control randomization.                                          |
| **Texture Renderer**       | The `Renderer` component to apply the base terrain material to. |

3. Call `GenerateDiagram()` from another script to generate the Voronoi map.

## Usage

```csharp
// Example: Generate on start
VoronoiDiagram voronoi = GetComponent<VoronoiDiagram>();
voronoi.GenerateDiagram();

// Access the generated texture for spawning or other logic
Texture2D biomeMap = voronoi.GeneratedTexture;
```

## Requirements

- **Unity 2020.3+** (or any version with URP support)
- **Universal Render Pipeline (URP)** package installed

## License

This project is open source. Feel free to use, modify, and distribute it.

## Credits

- Original Voronoi diagram concept and code based on [Peer Play's tutorial](https://www.youtube.com/watch?v=-fYI_5hQcOI).
