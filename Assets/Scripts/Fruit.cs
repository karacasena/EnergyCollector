using UnityEngine;

public class Fruit : Interactable
{
    [SerializeField] private string fruitName = "Elma";

    private Collectible data;

    private void Start()
    {
        data = new Collectible(fruitName, amount);
    }

    protected override void Apply(PlayerController player)
    {
        player.Energy = player.Energy + data.Points;
        base.Apply(player);
    }
}