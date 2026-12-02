using UnityEngine;

public class Swordsman : Character
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AttackPower = 10;
        Health = 100;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void DealDamage()
    {
        CharacterText.text = $"I attack with a sword and do {AttackPower} damage";
    }
}
