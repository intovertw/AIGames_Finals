using UnityEngine;

public interface IEnemy
{
    public void Search();
    public void DealDamage(float damageDealt);
    public void TakeDamage(float damageTaken);
}
