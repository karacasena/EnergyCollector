using UnityEngine;

// Cuts the energy in half. It turns like the parent and also moves up and down.
public class Poison : Interactable
{
    [SerializeField] private float jumpHeight = 0.2f;

    protected override void Apply(PlayerController player)
    {
        player.Energy = player.Energy / 2;
    }

    public override void Animate()
    {
        base.Animate();

        float height = Mathf.Abs(Mathf.Sin(Time.time * 3f)) * jumpHeight;
        transform.position = startPosition + new Vector3(0f, height, 0f);
    }
}
