using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] protected int amount = 20;
    [SerializeField] private bool destroyOnTouch = true;

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            Apply(player);

            if (destroyOnTouch)
            {
                Destroy(gameObject);
            }
        }
    }

    protected virtual void Apply(PlayerController player)
    {
        Debug.Log(gameObject.name + " dokundu. Enerji: " + player.Energy);
    }
}