using UnityEngine;

public class Chicken : Animal
{
    // POLYMORPHISM
    protected override string primaryColor => "Brown";
    protected override string animalName => "Chicken";
    // INHERITANCE
    protected override int defaultLegCount => 2;
}
