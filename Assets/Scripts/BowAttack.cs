using UnityEngine;

public class BowAttack : IAttackStrategy
{
    public void Attack()
    {
        Debug.Log("Выстрел из лука");
    }
}
