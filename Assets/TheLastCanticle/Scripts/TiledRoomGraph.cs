using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// First Breach room graph: labeled doors and the room each door opens into.
/// </summary>
public static class TiledRoomGraph
{
    public enum DoorKind
    {
        Entrance,
        Exit,
        Branch,
        Return
    }

    public enum DoorAnchor
    {
        Spawn,
        ExitObject,
        Left,
        Right,
        Bottom,
        Top,
        BottomLeft,
        BottomRight,
        TopRight,
        Center
    }

    public struct DoorDef
    {
        public string RoomId;
        public string DoorId;
        public string Label;
        public DoorKind Kind;
        public DoorAnchor Anchor;
        public string DestRoom;
        public string DestDoor;
    }

    private static readonly DoorDef[] Doors =
    {
        Door("R01", "in", "ENTRANCE  START", DoorKind.Entrance, DoorAnchor.Spawn, "", ""),
        Door("R01", "out", "EXIT → R02", DoorKind.Exit, DoorAnchor.ExitObject, "R02", "in"),

        Door("R02", "in", "ENTRANCE ← R01", DoorKind.Entrance, DoorAnchor.Spawn, "R01", "out"),
        Door("R02", "out", "EXIT → R03", DoorKind.Exit, DoorAnchor.ExitObject, "R03", "in"),

        Door("R03", "in", "ENTRANCE ← R02", DoorKind.Entrance, DoorAnchor.Spawn, "R02", "out"),
        Door("R03", "out", "EXIT → R04", DoorKind.Exit, DoorAnchor.ExitObject, "R04", "in"),

        Door("R04", "in", "ENTRANCE ← R03", DoorKind.Entrance, DoorAnchor.Spawn, "R03", "out"),
        Door("R04", "west", "DOOR → R05", DoorKind.Exit, DoorAnchor.Left, "R05", "in"),
        Door("R04", "east", "DOOR → R09", DoorKind.Exit, DoorAnchor.ExitObject, "R09", "in"),
        Door("R04", "high", "LEDGE → R13", DoorKind.Exit, DoorAnchor.TopRight, "R13", "in"),
        Door("R04", "down", "DROP → R17", DoorKind.Branch, DoorAnchor.BottomLeft, "R17", "in"),
        Door("R04", "vault", "VAULT → R23", DoorKind.Branch, DoorAnchor.Bottom, "R23", "in"),
        Door("R04", "fromR08", "DROP FROM R08", DoorKind.Return, DoorAnchor.Center, "R08", "out"),
        Door("R04", "fromR12", "LEDGE FROM R12", DoorKind.Return, DoorAnchor.TopRight, "R12", "out"),

        Door("R05", "in", "ENTRANCE ← R04", DoorKind.Entrance, DoorAnchor.Spawn, "R04", "west"),
        Door("R05", "out", "EXIT → R06", DoorKind.Exit, DoorAnchor.ExitObject, "R06", "in"),
        Door("R05", "branch", "DOOR → R20", DoorKind.Branch, DoorAnchor.Bottom, "R20", "in"),

        Door("R06", "in", "ENTRANCE ← R05", DoorKind.Entrance, DoorAnchor.Spawn, "R05", "out"),
        Door("R06", "out", "EXIT → R07", DoorKind.Exit, DoorAnchor.ExitObject, "R07", "in"),
        Door("R06", "down", "STAIR → R21", DoorKind.Branch, DoorAnchor.Bottom, "R21", "in"),
        Door("R06", "cell", "CELL → R18", DoorKind.Branch, DoorAnchor.BottomRight, "R18", "in"),

        Door("R07", "in", "ENTRANCE ← R06", DoorKind.Entrance, DoorAnchor.Spawn, "R06", "out"),
        Door("R07", "out", "EXIT → R08", DoorKind.Exit, DoorAnchor.ExitObject, "R08", "in"),

        Door("R08", "in", "ENTRANCE ← R07", DoorKind.Entrance, DoorAnchor.Spawn, "R07", "out"),
        Door("R08", "out", "DROP → R04", DoorKind.Exit, DoorAnchor.ExitObject, "R04", "fromR08"),

        Door("R09", "in", "ENTRANCE ← R04", DoorKind.Entrance, DoorAnchor.Spawn, "R04", "east"),
        Door("R09", "out", "EXIT → R10", DoorKind.Exit, DoorAnchor.ExitObject, "R10", "in"),

        Door("R10", "in", "ENTRANCE ← R09", DoorKind.Entrance, DoorAnchor.Spawn, "R09", "out"),
        Door("R10", "out", "EXIT → R11", DoorKind.Exit, DoorAnchor.Top, "R11", "in"),
        Door("R10", "branch", "DOOR → R19", DoorKind.Branch, DoorAnchor.Right, "R19", "in"),

        Door("R11", "in", "ENTRANCE ← R10", DoorKind.Entrance, DoorAnchor.Spawn, "R10", "out"),
        Door("R11", "out", "EXIT → R12", DoorKind.Exit, DoorAnchor.ExitObject, "R12", "in"),

        Door("R12", "in", "ENTRANCE ← R11", DoorKind.Entrance, DoorAnchor.Spawn, "R11", "out"),
        Door("R12", "out", "DROP → R04", DoorKind.Exit, DoorAnchor.ExitObject, "R04", "fromR12"),
        Door("R12", "branch", "DOOR → R22", DoorKind.Branch, DoorAnchor.Top, "R22", "in"),

        Door("R13", "in", "ENTRANCE ← R04", DoorKind.Entrance, DoorAnchor.Spawn, "R04", "high"),
        Door("R13", "out", "GATE → R14", DoorKind.Exit, DoorAnchor.ExitObject, "R14", "in"),
        Door("R13", "lift", "LIFT → R04", DoorKind.Return, DoorAnchor.Bottom, "R04", "high"),

        Door("R14", "in", "ENTRANCE ← R13", DoorKind.Entrance, DoorAnchor.Spawn, "R13", "out"),
        Door("R14", "out", "EXIT → R15", DoorKind.Exit, DoorAnchor.Top, "R15", "in"),
        Door("R14", "crack", "CRACK → R24", DoorKind.Branch, DoorAnchor.Right, "R24", "in"),

        Door("R15", "in", "ENTRANCE ← R14", DoorKind.Entrance, DoorAnchor.Spawn, "R14", "out"),
        Door("R15", "out", "EXIT → R16", DoorKind.Exit, DoorAnchor.ExitObject, "R16", "in"),

        Door("R16", "in", "ENTRANCE ← R15", DoorKind.Entrance, DoorAnchor.Spawn, "R15", "out"),
        Door("R16", "out", "EXIT UP  CIRCLE 1", DoorKind.Exit, DoorAnchor.Top, "", ""),

        Door("R17", "in", "ENTRANCE ← R04", DoorKind.Entrance, DoorAnchor.Spawn, "R04", "down"),
        Door("R17", "out", "BACK → R04", DoorKind.Return, DoorAnchor.ExitObject, "R04", "down"),

        Door("R18", "in", "ENTRANCE ← R06", DoorKind.Entrance, DoorAnchor.Spawn, "R06", "cell"),
        Door("R18", "out", "BACK → R06", DoorKind.Return, DoorAnchor.ExitObject, "R06", "cell"),

        Door("R19", "in", "ENTRANCE ← R10", DoorKind.Entrance, DoorAnchor.Spawn, "R10", "branch"),
        Door("R19", "out", "BACK → R10", DoorKind.Return, DoorAnchor.ExitObject, "R10", "branch"),

        Door("R20", "in", "ENTRANCE ← R05", DoorKind.Entrance, DoorAnchor.Spawn, "R05", "branch"),
        Door("R20", "out", "BACK → R05", DoorKind.Return, DoorAnchor.ExitObject, "R05", "branch"),

        Door("R21", "in", "ENTRANCE ← R06", DoorKind.Entrance, DoorAnchor.Spawn, "R06", "down"),
        Door("R21", "out", "BACK → R06", DoorKind.Return, DoorAnchor.ExitObject, "R06", "down"),

        Door("R22", "in", "ENTRANCE ← R12", DoorKind.Entrance, DoorAnchor.Spawn, "R12", "branch"),
        Door("R22", "out", "BACK → R12", DoorKind.Return, DoorAnchor.ExitObject, "R12", "branch"),

        Door("R23", "in", "ENTRANCE ← R04", DoorKind.Entrance, DoorAnchor.Spawn, "R04", "vault"),
        Door("R23", "out", "BACK → R04", DoorKind.Return, DoorAnchor.ExitObject, "R04", "vault"),

        Door("R24", "in", "ENTRANCE ← R14", DoorKind.Entrance, DoorAnchor.Spawn, "R14", "crack"),
        Door("R24", "out", "BACK → R14", DoorKind.Return, DoorAnchor.ExitObject, "R14", "crack")
    };

    public static string RoomIdFromName(string mapName)
    {
        if (string.IsNullOrEmpty(mapName) || mapName.Length < 3)
        {
            return "";
        }

        if (mapName[0] == 'R' && char.IsDigit(mapName[1]) && char.IsDigit(mapName[2]))
        {
            return mapName.Substring(0, 3);
        }

        return "";
    }

    public static List<DoorDef> GetDoors(string roomId)
    {
        List<DoorDef> result = new List<DoorDef>();
        for (int i = 0; i < Doors.Length; i++)
        {
            if (Doors[i].RoomId == roomId)
            {
                result.Add(Doors[i]);
            }
        }

        return result;
    }

    public static bool TryGetDoor(string roomId, string doorId, out DoorDef door)
    {
        for (int i = 0; i < Doors.Length; i++)
        {
            if (Doors[i].RoomId == roomId && Doors[i].DoorId == doorId)
            {
                door = Doors[i];
                return true;
            }
        }

        door = default(DoorDef);
        return false;
    }

    public static Vector2Int GetOverviewCell(string roomId)
    {
        switch (roomId)
        {
            case "R16": return new Vector2Int(3, 0);
            case "R15": return new Vector2Int(3, 1);
            case "R24": return new Vector2Int(2, 2);
            case "R14": return new Vector2Int(3, 2);
            case "R13": return new Vector2Int(3, 3);
            case "R08": return new Vector2Int(1, 4);
            case "R12": return new Vector2Int(5, 4);
            case "R22": return new Vector2Int(6, 4);
            case "R07": return new Vector2Int(1, 5);
            case "R11": return new Vector2Int(5, 5);
            case "R21": return new Vector2Int(0, 6);
            case "R06": return new Vector2Int(1, 6);
            case "R18": return new Vector2Int(2, 6);
            case "R10": return new Vector2Int(5, 6);
            case "R19": return new Vector2Int(6, 6);
            case "R05": return new Vector2Int(1, 7);
            case "R20": return new Vector2Int(2, 7);
            case "R09": return new Vector2Int(5, 7);
            case "R04": return new Vector2Int(3, 8);
            case "R03": return new Vector2Int(3, 9);
            case "R02": return new Vector2Int(3, 10);
            case "R17": return new Vector2Int(2, 11);
            case "R01": return new Vector2Int(3, 11);
            case "R23": return new Vector2Int(4, 11);
            default: return Vector2Int.zero;
        }
    }

    public static Color ColorForKind(DoorKind kind)
    {
        switch (kind)
        {
            case DoorKind.Entrance:
                return new Color(0.25f, 0.9f, 0.4f, 0.92f);
            case DoorKind.Exit:
                return new Color(1f, 0.78f, 0.2f, 0.92f);
            case DoorKind.Branch:
                return new Color(0.35f, 0.75f, 1f, 0.92f);
            default:
                return new Color(0.85f, 0.55f, 1f, 0.92f);
        }
    }

    private static DoorDef Door(
        string roomId,
        string doorId,
        string label,
        DoorKind kind,
        DoorAnchor anchor,
        string destRoom,
        string destDoor
    )
    {
        DoorDef door;
        door.RoomId = roomId;
        door.DoorId = doorId;
        door.Label = label;
        door.Kind = kind;
        door.Anchor = anchor;
        door.DestRoom = destRoom;
        door.DestDoor = destDoor;
        return door;
    }
}
