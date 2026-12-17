using UnityEngine;

public class Poison : Interactable
{
    protected override void Apply(PlayerController player)
    {
        player.Energy = player.Energy / 2;
        base.Apply(player);
    }
}