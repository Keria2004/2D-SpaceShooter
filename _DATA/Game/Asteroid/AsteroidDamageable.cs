using UnityEngine;

public class AsteroidDamageable : Damageable
{
    protected override void Death()
    {
        base.Death();
        ScoreManager.Instance.AddScore(1);       
    }
}
