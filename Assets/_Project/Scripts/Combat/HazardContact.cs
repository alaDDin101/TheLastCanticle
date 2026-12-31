using UnityEngine;

/// <summary>
/// Shared spike/pit contact: damage if the player can be hurt, then always
/// return them to last safe ground unless the hit was lethal.
/// Invincibility blocks damage and never blocks recovery.
/// </summary>
public static class HazardContact
{
    public static void Apply(Collider2D other, int damage, Vector2? sourcePosition = null, bool allowPogo = false)
    {
        if (other == null)
        {
            return;
        }
        FirstEnemy enemy = other.GetComponentInParent<FirstEnemy>();
        if (enemy != null)
        {
            enemy.TakeHazardDamage(
                allowPogo,
                sourcePosition ?? other.transform.position
            );
            return;
        }

        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (health == null || health.IsDead)
        {
            return;
        }

        PlayerSafeGround safeGround = health.GetComponent<PlayerSafeGround>();
        if (safeGround == null)
        {
            safeGround = health.gameObject.AddComponent<PlayerSafeGround>();
        }

        if (safeGround.IsRecovering || safeGround.RecoveredThisFrame)
        {
            return;
        }

        health.TakeDamage(damage, sourcePosition);
        if (health.IsDead)
        {
            return;
        }

        safeGround.Recover();
    }
}
