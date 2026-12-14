using UnityEngine;

public class HealthCollectible : Collectible
{
    [SerializeField] private int healthIncrease = 50;

    protected override void Collect(Character character)
    {
        if (character == null)
        {
            return;
        }

        character.Health += healthIncrease;
    }
}
