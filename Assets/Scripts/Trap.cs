using UnityEngine;

// Takes energy. It moves left and right.
public class Trap : Interactable
{
    [SerializeField] private float moveRange = 1.5f;
    [SerializeField] private float moveSpeed = 1.5f;

    protected override void Apply(PlayerController player)
    {
        player.Energy = player.Energy - amount;
    }

    public override void Animate()
    {
        // Sin gives a value between -1 and 1, so the trap goes left and right.
        float offset = Mathf.Sin(Time.time * moveSpeed) * moveRange;
        transform.position = startPosition + new Vector3(offset, 0f, 0f);
    }
}
