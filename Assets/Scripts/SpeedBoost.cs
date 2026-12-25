using UnityEngine;

// Makes the player faster until the game restarts. It turns very fast.
public class SpeedBoost : Interactable
{
    protected override void Apply(PlayerController player)
    {
        player.Speed = player.Speed + amount;
    }

    public override void Animate()
    {
        transform.Rotate(0f, 360f * Time.deltaTime, 0f);
    }
}
