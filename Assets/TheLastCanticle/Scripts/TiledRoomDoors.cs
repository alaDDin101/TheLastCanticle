using System.Collections.Generic;
using SuperTiled2Unity;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Builds visible entrance/exit markers and optional overview connection lines.
/// </summary>
public static class TiledRoomDoors
{
    public const string MarkerRootName = "DoorMarkers";
    public const string LinkRootName = "DoorLinks";

    private static Sprite doorSprite;

    public static void Decorate(GameObject map, TiledRoomPlaytest playtest)
    {
        if (map == null)
        {
            return;
        }

        Transform existing = map.transform.Find(MarkerRootName);
        if (existing != null)
        {
            if (Application.isPlaying)
            {
                Object.Destroy(existing.gameObject);
            }
            else
            {
                Object.DestroyImmediate(existing.gameObject);
            }
        }

        string roomId = TiledRoomGraph.RoomIdFromName(map.name);
        List<TiledRoomGraph.DoorDef> doors = TiledRoomGraph.GetDoors(roomId);
        GameObject root = new GameObject(MarkerRootName);
        root.transform.SetParent(map.transform, false);

        for (int i = 0; i < doors.Count; i++)
        {
            CreateDoor(root.transform, map, doors[i], playtest);
        }
    }

    public static Transform FindDoor(GameObject map, string doorId)
    {
        if (map == null)
        {
            return null;
        }

        Transform root = map.transform.Find(MarkerRootName);
        if (root == null)
        {
            return null;
        }

        return root.Find("Door_" + doorId);
    }

    public static void DrawOverviewLinks(Transform editRoot)
    {
        if (editRoot == null)
        {
            return;
        }

        Transform existing = editRoot.Find(LinkRootName);
        if (existing != null)
        {
            if (Application.isPlaying)
            {
                Object.Destroy(existing.gameObject);
            }
            else
            {
                Object.DestroyImmediate(existing.gameObject);
            }
        }

        GameObject linkRoot = new GameObject(LinkRootName);
        linkRoot.transform.SetParent(editRoot, false);
        HashSet<string> drawn = new HashSet<string>();

        for (int i = 0; i < editRoot.childCount; i++)
        {
            Transform room = editRoot.GetChild(i);
            if (room.name == LinkRootName)
            {
                continue;
            }

            string roomId = TiledRoomGraph.RoomIdFromName(room.name);
            List<TiledRoomGraph.DoorDef> doors = TiledRoomGraph.GetDoors(roomId);
            for (int d = 0; d < doors.Count; d++)
            {
                TiledRoomGraph.DoorDef door = doors[d];
                if (string.IsNullOrEmpty(door.DestRoom))
                {
                    continue;
                }

                string key = LinkKey(door.RoomId, door.DoorId, door.DestRoom, door.DestDoor);
                if (!drawn.Add(key))
                {
                    continue;
                }

                Transform from = FindDoor(room.gameObject, door.DoorId);
                Transform destRoom = FindRoom(editRoot, door.DestRoom);
                Transform to = destRoom != null ? FindDoor(destRoom.gameObject, door.DestDoor) : null;
                if (from == null || to == null)
                {
                    continue;
                }

                CreateLink(linkRoot.transform, from.position, to.position, door.RoomId + " → " + door.DestRoom);
            }
        }
    }

    private static void CreateDoor(
        Transform parent,
        GameObject map,
        TiledRoomGraph.DoorDef def,
        TiledRoomPlaytest playtest
    )
    {
        Vector3 position = ResolveDoorPosition(map, def);
        GameObject doorObject = new GameObject("Door_" + def.DoorId);
        doorObject.transform.SetParent(parent, true);
        doorObject.transform.position = position;

        Color color = TiledRoomGraph.ColorForKind(def.Kind);
        SpriteRenderer renderer = doorObject.AddComponent<SpriteRenderer>();
        renderer.sprite = GetDoorSprite();
        renderer.color = color;
        renderer.sortingOrder = 24;
        doorObject.transform.localScale = new Vector3(1.8f, 3.6f, 1f);

        GameObject labelObject = new GameObject("Label");
        labelObject.transform.SetParent(parent, true);
        labelObject.transform.position = position + LabelOffsetFor(def);
        labelObject.transform.localScale = Vector3.one;
        TextMesh text = labelObject.AddComponent<TextMesh>();
        text.text = def.Label;
        text.fontSize = 64;
        text.characterSize = playtest != null ? 0.09f : 0.16f;
        text.anchor = TextAnchor.LowerCenter;
        text.alignment = TextAlignment.Center;
        text.color = Color.white;
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
        {
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }

        if (font != null)
        {
            text.font = font;
        }

        MeshRenderer meshRenderer = labelObject.GetComponent<MeshRenderer>();
        if (meshRenderer != null)
        {
            if (font != null)
            {
                meshRenderer.sharedMaterial = font.material;
            }

            meshRenderer.sortingOrder = 25;
        }

        Rigidbody2D body = doorObject.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.simulated = true;
        body.gravityScale = 0f;

        BoxCollider2D box = doorObject.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = new Vector2(1.35f, 1.15f);

        TiledRoomDoor door = doorObject.AddComponent<TiledRoomDoor>();
        door.RoomId = def.RoomId;
        door.DoorId = def.DoorId;
        door.Label = def.Label;
        door.DestRoom = def.DestRoom;
        door.DestDoor = def.DestDoor;
        door.DoorColor = color;
        door.ArriveOffset = ArriveOffsetFor(def);
        if (playtest != null)
        {
            door.Bind(playtest);
        }
    }

    private static Vector3 ResolveDoorPosition(GameObject map, TiledRoomGraph.DoorDef def)
    {
        if (def.Anchor == TiledRoomGraph.DoorAnchor.Spawn)
        {
            Transform spawn = FindNamed(map.transform, "PlayerSpawn");
            if (spawn != null)
            {
                return StandDoorOnFloor(map, spawn);
            }
        }

        if (def.Anchor == TiledRoomGraph.DoorAnchor.ExitObject)
        {
            Transform exit = FindNamed(map.transform, "ExitNext");
            if (exit != null)
            {
                return StandDoorOnFloor(map, exit);
            }
        }

        Bounds bounds = MapBounds(map);
        float x = bounds.center.x;
        float y = FloorY(map, bounds.center.x, bounds.min.y + 2f);
        float mainFloor = MainFloorY(map, bounds);

        if (TryPlaceHubDoor(def, bounds, map, mainFloor, out Vector3 hubPosition))
        {
            return hubPosition;
        }

        switch (def.Anchor)
        {
            case TiledRoomGraph.DoorAnchor.Left:
                x = bounds.min.x + 1.4f;
                y = FloorY(map, x, mainFloor);
                break;
            case TiledRoomGraph.DoorAnchor.Right:
                x = bounds.max.x - 1.4f;
                y = FloorY(map, x, mainFloor);
                break;
            case TiledRoomGraph.DoorAnchor.Bottom:
                x = bounds.center.x;
                y = FloorY(map, x, bounds.min.y + 2f);
                break;
            case TiledRoomGraph.DoorAnchor.BottomLeft:
                x = bounds.min.x + 4f;
                y = FloorY(map, x, bounds.min.y + 2f);
                break;
            case TiledRoomGraph.DoorAnchor.BottomRight:
                x = bounds.max.x - 4f;
                y = FloorY(map, x, bounds.min.y + 2f);
                break;
            case TiledRoomGraph.DoorAnchor.Top:
                FindHighestTop(map, bounds, out x, out y);
                break;
            case TiledRoomGraph.DoorAnchor.TopRight:
                x = bounds.max.x - 10f;
                y = TopY(map, x, bounds.max.y - 6f);
                break;
            default:
                x = bounds.center.x;
                y = FloorY(map, x, mainFloor);
                break;
        }

        return new Vector3(x, y + 1.8f, 0f);
    }

    private static bool TryPlaceHubDoor(
        TiledRoomGraph.DoorDef def,
        Bounds bounds,
        GameObject map,
        float mainFloor,
        out Vector3 position
    )
    {
        position = Vector3.zero;
        if (def.RoomId != "R04")
        {
            return false;
        }

        float x;
        float y;
        float spawnX = bounds.min.x + 5f;
        Transform spawn = FindNamed(map.transform, "PlayerSpawn");
        if (spawn != null)
        {
            spawnX = ObjectCenter(spawn).x;
        }

        switch (def.DoorId)
        {
            case "west":
                x = spawnX + 9f;
                y = mainFloor;
                break;
            case "fromR08":
                x = bounds.center.x - 8f;
                y = mainFloor;
                break;
            case "high":
                FindTopNear(map, bounds.max.x - 11f, bounds.max.y - 6f, out x, out y);
                break;
            case "fromR12":
                FindTopNear(map, bounds.max.x - 16f, bounds.max.y - 6f, out x, out y);
                break;
            case "down":
                x = spawnX + 16f;
                y = FloorY(map, x, bounds.min.y + 2f);
                break;
            case "vault":
                x = bounds.center.x;
                y = FloorY(map, x, bounds.min.y + 2f);
                break;
            default:
                return false;
        }

        position = new Vector3(x, y + 1.8f, 0f);
        return true;
    }

    private static float MainFloorY(GameObject map, Bounds bounds)
    {
        Transform spawn = FindNamed(map.transform, "PlayerSpawn");
        if (spawn != null)
        {
            return ObjectBottom(spawn);
        }

        return bounds.min.y + bounds.size.y * 0.35f;
    }

    private static Vector3 LabelOffsetFor(TiledRoomGraph.DoorDef def)
    {
        if (def.RoomId == "R04" && def.DoorId == "fromR12")
        {
            return new Vector3(-1.4f, 2.6f, 0f);
        }

        if (def.RoomId == "R04" && def.DoorId == "high")
        {
            return new Vector3(1.4f, 2.05f, 0f);
        }

        if (def.RoomId == "R04" && def.DoorId == "west")
        {
            return new Vector3(0f, 2.8f, 0f);
        }

        if (def.RoomId == "R04" && def.DoorId == "in")
        {
            return new Vector3(-0.6f, 2.05f, 0f);
        }

        if (def.Kind == TiledRoomGraph.DoorKind.Return)
        {
            return new Vector3(0f, 2.4f, 0f);
        }

        return new Vector3(0f, 2.05f, 0f);
    }

    private static Vector3 ArriveOffsetFor(TiledRoomGraph.DoorDef def)
    {
        switch (def.Anchor)
        {
            case TiledRoomGraph.DoorAnchor.Right:
            case TiledRoomGraph.DoorAnchor.ExitObject:
            case TiledRoomGraph.DoorAnchor.TopRight:
            case TiledRoomGraph.DoorAnchor.BottomRight:
                return new Vector3(-1.6f, 0.2f, 0f);
            case TiledRoomGraph.DoorAnchor.Top:
                return new Vector3(0f, -0.4f, 0f);
            default:
                return new Vector3(1.6f, 0.2f, 0f);
        }
    }

    private static Vector3 StandDoorOnFloor(GameObject map, Transform marker)
    {
        Vector3 center = ObjectCenter(marker);
        float bottom = ObjectBottom(marker);
        float floor = FloorY(map, center.x, bottom);
        return new Vector3(center.x, floor + 1.8f, 0f);
    }

    private static Vector3 ObjectCenter(Transform target)
    {
        SuperObject superObject = target.GetComponent<SuperObject>();
        if (superObject != null)
        {
            // SuperTiled2Unity stores the Tiled top-left and flips Y, so the rect extends downward.
            float width = superObject.m_Width / 32f;
            float height = superObject.m_Height / 32f;
            return target.position + new Vector3(width * 0.5f, -height * 0.5f, 0f);
        }

        return target.position;
    }

    private static float ObjectBottom(Transform target)
    {
        SuperObject superObject = target.GetComponent<SuperObject>();
        if (superObject != null)
        {
            return target.position.y - superObject.m_Height / 32f;
        }

        return target.position.y;
    }

    private static Bounds MapBounds(GameObject map)
    {
        SuperMap superMap = map.GetComponent<SuperMap>();
        if (superMap == null)
        {
            superMap = map.GetComponentInChildren<SuperMap>();
        }

        if (superMap != null)
        {
            Vector3 origin = map.transform.position;
            Vector3 center = origin + new Vector3(superMap.m_Width * 0.5f, -superMap.m_Height * 0.5f, 0f);
            return new Bounds(center, new Vector3(superMap.m_Width, superMap.m_Height, 1f));
        }

        Renderer[] renderers = map.GetComponentsInChildren<Renderer>();
        if (renderers.Length > 0)
        {
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
            {
                bounds.Encapsulate(renderers[i].bounds);
            }

            return bounds;
        }

        return new Bounds(map.transform.position, new Vector3(40f, 22f, 1f));
    }

    private static float FloorY(GameObject map, float worldX, float fallback)
    {
        Tilemap collision = FindTilemap(map, "Collision");
        if (collision == null)
        {
            return fallback;
        }

        Vector3Int cell = collision.WorldToCell(new Vector3(worldX, fallback, 0f));
        float best = fallback;
        float bestDistance = float.MaxValue;
        for (int y = collision.cellBounds.yMin; y <= collision.cellBounds.yMax; y++)
        {
            Vector3Int probe = new Vector3Int(cell.x, y, 0);
            if (!collision.HasTile(probe))
            {
                continue;
            }

            Vector3Int above = new Vector3Int(cell.x, y + 1, 0);
            if (collision.HasTile(above))
            {
                continue;
            }

            float top = collision.GetCellCenterWorld(probe).y + collision.cellSize.y * 0.5f;
            float distance = Mathf.Abs(top - fallback);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = top;
            }
        }

        return best;
    }

    private static void FindHighestTop(GameObject map, Bounds bounds, out float x, out float y)
    {
        x = bounds.center.x;
        y = TopY(map, x, bounds.max.y - 6f);
        for (float probeX = bounds.min.x + 4f; probeX <= bounds.max.x - 4f; probeX += 1f)
        {
            float probeY = TopY(map, probeX, bounds.min.y);
            if (probeY > y + 0.1f)
            {
                y = probeY;
                x = probeX;
            }
        }
    }

    private static void FindTopNear(GameObject map, float worldX, float fallback, out float x, out float y)
    {
        x = worldX;
        y = TopY(map, worldX, float.NaN);
        if (!float.IsNaN(y))
        {
            return;
        }

        for (float offset = 1f; offset <= 8f; offset += 1f)
        {
            float leftY = TopY(map, worldX - offset, float.NaN);
            if (!float.IsNaN(leftY))
            {
                x = worldX - offset;
                y = leftY;
                return;
            }

            float rightY = TopY(map, worldX + offset, float.NaN);
            if (!float.IsNaN(rightY))
            {
                x = worldX + offset;
                y = rightY;
                return;
            }
        }

        y = fallback;
    }

    private static float TopY(GameObject map, float worldX, float fallback)
    {
        Tilemap collision = FindTilemap(map, "Collision");
        Tilemap oneWay = FindTilemap(map, "OneWay");
        float best = fallback;
        bool found = false;
        found |= HighestTileY(collision, worldX, ref best);
        found |= HighestTileY(oneWay, worldX, ref best);
        return found ? best : fallback;
    }

    private static bool HighestTileY(Tilemap tilemap, float worldX, ref float best)
    {
        if (tilemap == null)
        {
            return false;
        }

        Vector3Int cell = tilemap.WorldToCell(new Vector3(worldX, 0f, 0f));
        bool found = false;
        bool inCeiling = true;
        for (int y = tilemap.cellBounds.yMax; y >= tilemap.cellBounds.yMin; y--)
        {
            Vector3Int probe = new Vector3Int(cell.x, y, 0);
            bool hasTile = tilemap.HasTile(probe);
            if (inCeiling)
            {
                if (!hasTile)
                {
                    inCeiling = false;
                }

                continue;
            }

            if (!hasTile)
            {
                continue;
            }

            Vector3Int above = new Vector3Int(cell.x, y + 1, 0);
            if (tilemap.HasTile(above))
            {
                continue;
            }

            float top = tilemap.GetCellCenterWorld(probe).y + tilemap.cellSize.y * 0.5f;
            if (!found || top > best)
            {
                best = top;
            }

            found = true;
            break;
        }

        return found;
    }

    private static Tilemap FindTilemap(GameObject map, string layerName)
    {
        Tilemap[] tilemaps = map.GetComponentsInChildren<Tilemap>(true);
        for (int i = 0; i < tilemaps.Length; i++)
        {
            if (tilemaps[i].gameObject.name == layerName)
            {
                return tilemaps[i];
            }
        }

        return null;
    }

    private static Transform FindRoom(Transform editRoot, string roomId)
    {
        for (int i = 0; i < editRoot.childCount; i++)
        {
            Transform child = editRoot.GetChild(i);
            if (TiledRoomGraph.RoomIdFromName(child.name) == roomId)
            {
                return child;
            }
        }

        return null;
    }

    private static void CreateLink(Transform parent, Vector3 from, Vector3 to, string name)
    {
        GameObject link = new GameObject(name);
        link.transform.SetParent(parent, true);
        LineRenderer line = link.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.SetPosition(0, from);
        line.SetPosition(1, to);
        line.startWidth = 0.35f;
        line.endWidth = 0.35f;
        line.sortingOrder = 22;
        line.useWorldSpace = true;
        Shader shader = Shader.Find("Sprites/Default");
        if (shader != null)
        {
            line.sharedMaterial = new Material(shader);
        }

        line.startColor = new Color(1f, 0.85f, 0.35f, 0.9f);
        line.endColor = new Color(0.35f, 0.9f, 0.45f, 0.9f);
    }

    private static string LinkKey(string roomA, string doorA, string roomB, string doorB)
    {
        string left = roomA + ":" + doorA;
        string right = roomB + ":" + doorB;
        return string.CompareOrdinal(left, right) < 0 ? left + "|" + right : right + "|" + left;
    }

    private static Sprite GetDoorSprite()
    {
        if (doorSprite != null)
        {
            return doorSprite;
        }

        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        texture.filterMode = FilterMode.Point;
        doorSprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        return doorSprite;
    }

    private static Transform FindNamed(Transform root, string name)
    {
        if (root.name == name)
        {
            return root;
        }

        for (int i = 0; i < root.childCount; i++)
        {
            Transform found = FindNamed(root.GetChild(i), name);
            if (found != null)
            {
                return found;
            }
        }

        return null;
    }
}
