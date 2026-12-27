using System.Collections.Generic;
using SuperTiled2Unity;
using UnityEngine;

/// <summary>
/// Reads Portal_&lt;target&gt;_&lt;edge&gt; objects and turns them into walk-through
/// triggers. Gated openings stay blocked by a solid ledge, never a prompt.
/// </summary>
public static class TiledEdgePortals
{
    public static void Decorate(GameObject map, string roomId, TiledRoomPlaytest playtest)
    {
        if (map == null)
        {
            return;
        }

        SuperObject[] objects = map.GetComponentsInChildren<SuperObject>(true);
        for (int i = 0; i < objects.Length; i++)
        {
            SuperObject superObject = objects[i];
            if (!IsPortal(superObject))
            {
                continue;
            }

            ConfigurePortal(superObject, roomId, playtest);
        }
    }

    public static TiledEdgePortal FindArrivalPortal(GameObject destMap, string destRoomId, TiledEdgePortal source)
    {
        if (destMap == null || source == null)
        {
            return null;
        }

        TiledEdgePortal[] portals = destMap.GetComponentsInChildren<TiledEdgePortal>(true);
        TiledEdgePortal best = null;
        int bestScore = -1;
        for (int i = 0; i < portals.Length; i++)
        {
            TiledEdgePortal candidate = portals[i];
            if (candidate.TargetRoom != source.RoomId)
            {
                continue;
            }

            int score = 0;
            if (candidate.Gate == source.Gate)
            {
                score += 4;
            }

            if (candidate.OneWay == source.OneWay)
            {
                score += 2;
            }

            if (IsOppositeEdge(source.Edge, candidate.Edge))
            {
                score += 3;
            }

            if (source.OneWay && candidate.PortalType == "room_entry")
            {
                score += 5;
            }

            if (score > bestScore)
            {
                bestScore = score;
                best = candidate;
            }
        }

        return best;
    }

    public static bool GateBlocks(string gate)
    {
        if (string.IsNullOrEmpty(gate) || gate == "none" || gate == "optional")
        {
            return false;
        }

        string lower = gate.ToLowerInvariant();
        if (lower.Contains("drop shortcut")
            || lower.Contains("secret crack")
            || lower.Contains("hard jump"))
        {
            return false;
        }

        return true;
    }

    private static bool IsPortal(SuperObject superObject)
    {
        if (superObject == null)
        {
            return false;
        }

        if (!string.IsNullOrEmpty(superObject.m_TiledName) && superObject.m_TiledName.StartsWith("Portal_"))
        {
            return true;
        }

        string type = superObject.m_Type;
        return type == "room_transition" || type == "room_entry";
    }

    private static void ConfigurePortal(SuperObject superObject, string roomId, TiledRoomPlaytest playtest)
    {
        GameObject target = superObject.gameObject;
        string portalType = superObject.m_Type;
        string targetRoom = GetProperty(superObject, "target_room");
        string edge = GetProperty(superObject, "edge");
        string gate = GetProperty(superObject, "gate");
        bool oneWay = GetProperty(superObject, "one_way") == "true";
        ParsePortalName(superObject.m_TiledName, ref targetRoom, ref edge);
        bool roomEntry = portalType == "room_entry";
        bool blocked = GateBlocks(gate);

        Vector2 size = TiledEdgePortal.ObjectSize(target.transform);
        Vector3 center = TiledEdgePortal.ObjectCenter(target.transform);

        if (blocked)
        {
            BoxCollider2D solid = target.GetComponent<BoxCollider2D>();
            if (solid == null)
            {
                solid = target.AddComponent<BoxCollider2D>();
            }

            solid.isTrigger = false;
            solid.enabled = true;
            solid.size = size;
            solid.offset = target.transform.InverseTransformPoint(center);
            target.layer = 6;
            return;
        }

        BoxCollider2D trigger = target.GetComponent<BoxCollider2D>();
        if (trigger == null)
        {
            trigger = target.AddComponent<BoxCollider2D>();
        }

        trigger.isTrigger = true;
        trigger.enabled = true;
        trigger.size = size;
        trigger.offset = target.transform.InverseTransformPoint(center);

        Rigidbody2D body = target.GetComponent<Rigidbody2D>();
        if (body == null)
        {
            body = target.AddComponent<Rigidbody2D>();
        }

        body.bodyType = RigidbodyType2D.Kinematic;
        body.simulated = true;
        body.gravityScale = 0f;

        TiledEdgePortal portal = target.GetComponent<TiledEdgePortal>();
        if (portal == null)
        {
            portal = target.AddComponent<TiledEdgePortal>();
        }

        portal.RoomId = roomId;
        portal.TargetRoom = targetRoom;
        portal.Edge = edge;
        portal.PortalType = portalType;
        portal.Gate = gate;
        portal.OneWay = oneWay || roomEntry;
        portal.CanTravel = !roomEntry && !string.IsNullOrEmpty(targetRoom) && targetRoom != "ASCENT";
        if (playtest != null)
        {
            portal.Bind(playtest);
        }
    }

    private static string GetProperty(SuperObject superObject, string name)
    {
        SuperCustomProperties properties = superObject.GetComponent<SuperCustomProperties>();
        if (properties != null && properties.TryGetCustomProperty(name, out CustomProperty property))
        {
            return property.m_Value;
        }

        return string.Empty;
    }

    private static void ParsePortalName(string portalName, ref string targetRoom, ref string edge)
    {
        if (string.IsNullOrEmpty(portalName) || !portalName.StartsWith("Portal_"))
        {
            return;
        }

        string[] parts = portalName.Split('_');
        if (parts.Length < 3)
        {
            return;
        }

        if (string.IsNullOrEmpty(targetRoom))
        {
            targetRoom = parts[1];
        }

        if (string.IsNullOrEmpty(edge))
        {
            edge = parts[parts.Length - 1];
        }
    }

    private static bool IsOppositeEdge(string from, string to)
    {
        return (from == "west" && to == "east")
            || (from == "east" && to == "west")
            || (from == "ceiling" && to == "floor")
            || (from == "floor" && to == "ceiling");
    }
}
