using System;
using UnityEngine;

[Serializable]
public class GameSaveData
{
    public int version = 1;
    public string checkpointId = "testRoom_start";
    public float checkpointX = -16f;
    public float checkpointY = -6.62f;
    public int currency;
    public int recollection;
    public bool scourgeOwned;
    public bool litanyUnlocked = true;
    public bool beatificUnlocked;
    public bool sprintUnlocked;
    public bool wallJumpUnlocked;
    public bool memory1Accepted;
    public bool memory1Rejected;
    public string visitedZones = "";
    public bool hasPin;
    public float pinX;
    public float pinY;
    public int talismanSlots = 2;
    public bool dummyTalismanEquipped;
    public bool dummyNpcMet;
    public int dummyQuestState;
    public Vector3 CheckpointPosition =>
        new Vector3(checkpointX, checkpointY, 0f);

    public bool HasRestedCheckpoint =>
        !string.IsNullOrEmpty(checkpointId) && checkpointId != "testRoom_start";

    public void SetCheckpoint(string id, Vector3 position)
    {
        checkpointId = id;
        checkpointX = position.x;
        checkpointY = position.y;
    }
    public bool dummyTalismanOwned;
    public bool healthUpgradeOwned;
    public int lastCurrencyLost;
}