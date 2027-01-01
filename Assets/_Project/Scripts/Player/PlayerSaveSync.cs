using UnityEngine;

[RequireComponent(typeof(PlayerHealth))]
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(PlayerHeal))]
public class PlayerSaveSync : MonoBehaviour
{
    private PlayerHealth health;
    private PlayerMovement movement;
    private PlayerHeal heal;
    private PlayerAttack attack;
    private void Awake()
    {
        health = GetComponent<PlayerHealth>();
        movement = GetComponent<PlayerMovement>();
        heal = GetComponent<PlayerHeal>();
        attack = GetComponent<PlayerAttack>();
        GameSaveData save = SaveService.Load(SaveService.ActiveSlot);
        Vector3 spawn = save.HasRestedCheckpoint
            ? save.CheckpointPosition
            : transform.position;
        health.SetRespawnPoint(spawn);
        transform.position = spawn;
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.position = spawn;
            rb.linearVelocity = Vector2.zero;
        }
        movement.BeatificUnlocked = save.beatificUnlocked;
        if (attack != null) attack.ScourgeOwned = save.scourgeOwned; heal.RestoreRecollection(save.recollection);
    }

    private void OnEnable()
    {
        health.Died += OnDied;
    }

    private void OnDisable()
    {
        health.Died -= OnDied;
    }

    public void RestAtCheckpoint(string checkpointId, Vector3 position)
    {
        GameSaveData save = SaveService.Current;
        save.SetCheckpoint(checkpointId, position);
        health.SetRespawnPoint(position);
        health.Heal(health.MaxHealth);
        SyncToSave();
        SaveService.Save();
        ResetEnemies();
    }

    private void OnDied()
    {
        GameSaveData save = SaveService.Current;
        save.lastCurrencyLost = save.currency;
        save.currency = 0; SyncToSave();
        SaveService.Save();
        ResetEnemies();
    }

    private void SyncToSave()
    {
        GameSaveData save = SaveService.Current;
        save.recollection = heal.Resource;
        save.beatificUnlocked = movement.BeatificUnlocked;
        save.scourgeOwned = attack != null && attack.ScourgeOwned; save.sprintUnlocked = false;
        save.wallJumpUnlocked = false;
    }

    private void ResetEnemies()
    {
        FirstEnemy[] enemies = FindObjectsByType<FirstEnemy>(
            FindObjectsSortMode.None);
        foreach (FirstEnemy enemy in enemies)
        {
            enemy.ResetEnemy();
        }
    }
}