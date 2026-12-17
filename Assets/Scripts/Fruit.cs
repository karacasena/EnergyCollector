using UnityEngine;

public class Fruit : MonoBehaviour
{
    [SerializeField] private string fruitName = "Elma";
    [SerializeField] private int points = 25;

    private Collectible data;

    private void Start()
    {
        data = new Collectible(fruitName, points);
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            player.Energy = player.Energy + data.Points;
            Debug.Log(data.Name + " toplandi! +" + data.Points + "  Enerji: " + player.Energy);
            Destroy(gameObject);
        }
    }
}
