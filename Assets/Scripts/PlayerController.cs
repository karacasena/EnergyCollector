using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private int maxEnergy = 100;

    private int energy;

    public int Energy
    {
        get { return energy; }
        set
        {
            if (value < 0)
            {
                energy = 0;
            }
            else if (value > maxEnergy)
            {
                energy = maxEnergy;
            }
            else
            {
                energy = value;
            }
        }
    }

    public bool IsAlive
    {
        get { return energy > 0; }
    }

    private void Start()
    {
        Energy = maxEnergy;
        Debug.Log("Oyun basladi. Enerji: " + Energy);
    }

    private void Update()
    {
        if (!IsAlive)
        {
            return;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(x, 0f, z);
        transform.Translate(move * speed * Time.deltaTime);
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 200, 30), "Enerji: " + Energy);
    }
}