using UnityEngine;

public class Trap : Interactable
{
    protected override void Apply(PlayerController player)
    {
        player.Energy = player.Energy - amount;
        base.Apply(player);

        if (!player.IsAlive)
        {
            Debug.Log("Enerji bitti. Oyun bitti!");
        }
    }
}