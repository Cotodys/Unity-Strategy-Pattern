using UnityEngine;

public class WeaponUI : MonoBehaviour
{
    [SerializeField] private PlayerAttack _playerAttack;

    public void EquipSword()
    {
        _playerAttack.SetAttack(new SwordAttack());
        Debug.Log("Выбрано оружие: Меч");
    }

    public void EquipBow()
    {
        _playerAttack.SetAttack(new BowAttack());
        Debug.Log("Выбрано оружие: Лук");
    }

    public void EquipFireball()
    {
        _playerAttack.SetAttack(new FirebollAttack());
        Debug.Log("Выбрано оружие: Огненный шар");
    }
}
