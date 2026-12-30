using System;
using System.Collections.Generic;
using SuperTiled2Unity;
using SuperTiled2Unity.Editor;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Runs on every Tiled map import. Any tile painted in a layer named "Hazards"
/// becomes a damage trigger, so no tile collision setup is needed in Tiled.
/// </summary>
[AutoCustomTmxImporter]
public class TiledHazardImporter : CustomTmxImporter
{
    private const string HazardLayerName = "Hazards";

    // Keeps a player standing on the ground beside a hazard from being hit.
    private const float SideInset = 0.05f;
    private const float TopInset = 0.1f;

    public override void TmxAssetImported(TmxAssetImportedArgs args)
    {
        foreach (SuperTileLayer layer in args.ImportedSuperMap.GetComponentsInChildren<SuperTileLayer>())
        {
            if (string.Equals(layer.m_TiledName, HazardLayerName, StringComparison.OrdinalIgnoreCase))
            {
                BuildHazards(layer);
            }
        }
    }

    private static void BuildHazards(SuperTileLayer layer)
    {
        // Solid tiles painted here should hurt, not act as floor.
        foreach (Collider2D solid in layer.GetComponentsInChildren<Collider2D>())
        {
            solid.enabled = false;
        }

        bool any = false;
        foreach (Tilemap tilemap in layer.GetComponentsInChildren<Tilemap>())
        {
            foreach (RectInt block in FindBlocks(tilemap))
            {
                AddTrigger(layer.gameObject, tilemap, block);
                any = true;
            }
        }

        if (any)
        {
            layer.gameObject.AddComponent<TiledHazardLayer>();
        }
    }

    /// <summary>Groups painted cells into rows, then stacks rows of equal width.</summary>
    private static List<RectInt> FindBlocks(Tilemap tilemap)
    {
        var blocks = new List<RectInt>();
        BoundsInt bounds = tilemap.cellBounds;

        for (int y = bounds.yMin; y < bounds.yMax; y++)
        {
            int x = bounds.xMin;
            while (x < bounds.xMax)
            {
                if (!tilemap.HasTile(new Vector3Int(x, y, 0)))
                {
                    x++;
                    continue;
                }

                int start = x;
                while (x < bounds.xMax && tilemap.HasTile(new Vector3Int(x, y, 0)))
                {
                    x++;
                }

                int below = blocks.FindIndex(b => b.xMin == start && b.xMax == x && b.yMax == y);
                if (below >= 0)
                {
                    RectInt grown = blocks[below];
                    grown.height++;
                    blocks[below] = grown;
                }
                else
                {
                    blocks.Add(new RectInt(start, y, x - start, 1));
                }
            }
        }

        return blocks;
    }

    private static void AddTrigger(GameObject target, Tilemap tilemap, RectInt block)
    {
        Vector2 min = ToLocal(target, tilemap, block.xMin, block.yMin);
        Vector2 max = ToLocal(target, tilemap, block.xMax, block.yMax);
        min.x += SideInset;
        max.x -= SideInset;
        max.y -= TopInset;

        var trigger = target.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.offset = (min + max) * 0.5f;
        trigger.size = max - min;
    }

    private static Vector2 ToLocal(GameObject target, Tilemap tilemap, int x, int y)
    {
        Vector3 world = tilemap.transform.TransformPoint(tilemap.CellToLocal(new Vector3Int(x, y, 0)));
        return target.transform.InverseTransformPoint(world);
    }
}
