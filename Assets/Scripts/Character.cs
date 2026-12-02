using System;
using TMPro;
using UnityEngine;

public class Character : MonoBehaviour
{
    public TextMeshProUGUI CharacterText;

    private int m_Health = 100;
    public int Health
    {
        get => m_Health;
        set
        {
            if (value < 0 || value > 100)
            {
                Debug.LogError("Health cannot be under 0 or over 100");
            } else
            {
                m_Health = value;
            }
        }
    }


    private int m_AttackPower = 10;
    public int AttackPower
    {
        get => m_AttackPower;
        set
        {
            if (value <= 0 || value > 100)
            {
                Debug.LogError("Attack power cannot be <= 0 or > 100");
            } else
            {
                m_AttackPower = value;
            }
        }

    }


    public virtual void DealDamage()
    {
        CharacterText.text = $"I attack and deal {AttackPower} damage";
    }

    public void TakeDamage(int damage)
    {
        try
        {
            m_Health -= damage;
        }
        catch (Exception)
        {
            m_Health = 0;
        }
    }
}
