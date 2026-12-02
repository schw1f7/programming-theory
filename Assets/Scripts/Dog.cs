using UnityEngine;

public class Dog : Animal
{
    protected override string primaryColor => "Grey";
    protected override string animalName => "Dog";
    protected override int defaultLegCount => 4;
}
