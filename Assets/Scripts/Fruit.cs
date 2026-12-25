using UnityEngine;

// Gives energy and score. It does not override Animate, so it uses the parent's turn.
public class Fruit : Interactable
{
    [SerializeField] private string fruitName = "Apple";

    private Collectible data;

    protected override void Awake()
    {
        base.Awake();
        data = new Collectible(fruitName, amount);
    }

    protected override void Apply(PlayerController player)
    {
        player.Energy = player.Energy + data.Points;
        player.Board.Add(data);
    }
}
