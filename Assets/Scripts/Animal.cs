using System;
using UnityEngine;

public abstract class Animal : MonoBehaviour
{
    // ENCAPSULATION
    public int legCount
    {
        get => m_legCount;
        set
        { 
            if (value <= 0 || value >= 5)
            {
                throw new Exception("Cannot have 0 < legs < 5");
            } else
            {
                m_legCount = value;
            }
        }
    }

    private int m_legCount;


    protected abstract string primaryColor { get; }

    protected abstract string animalName { get; }

    protected abstract int defaultLegCount { get; }

    protected virtual void Awake()
    {
        legCount = defaultLegCount;
        Debug.Log($"{animalName} is awake, {legCount}, default was {defaultLegCount}");
    }

    // ABSTRACTION
    public string GetDisplayText()
    {
        return $"I am a {animalName}. I have {legCount} legs and am primarily {primaryColor}";
    }
}
