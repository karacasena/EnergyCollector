using UnityEngine;

public class Trap : MonoBehaviour
{
    [SerializeField] private int damage = 20;

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            player.Energy = player.Energy - damage;
            Debug.Log("Tuzaga dustun! -" + damage + "  Enerji: " + player.Energy);

            if (!player.IsAlive)
            {
                Debug.Log("Enerji bitti. Oyun bitti!");
            }
        }
    }
}
