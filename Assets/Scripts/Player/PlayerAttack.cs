using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private IAttackStrategy _currentAttack;

    public void SetAttack(IAttackStrategy newAttack)
    {
        _currentAttack = newAttack;
    }

    private void Start()
    {
        SetAttack(new SwordAttack());
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            _currentAttack?.Attack();
        }
    }

}
