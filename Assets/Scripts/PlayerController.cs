using UnityEngine;

public class PlayerController : MonoBehaviour, IResettable
{
    [SerializeField] private float startSpeed = 4f;
    [SerializeField] private float maxSpeed = 8f;
    [SerializeField] private int maxEnergy = 100;
    [SerializeField] private int targetScore = 100;
    [SerializeField] private float areaLimit = 4.7f;

    private int energy;
    private float speed;
    private Vector3 startPosition;
    private ScoreBoard board;

    public int Energy
    {
        get { return energy; }
        set
        {
            // Guard: always between 0 and maxEnergy.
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

    public float Speed
    {
        get { return speed; }
        set
        {
            // Guard: always between 0 and maxSpeed.
            if (value < 0f)
            {
                speed = 0f;
            }
            else if (value > maxSpeed)
            {
                speed = maxSpeed;
            }
            else
            {
                speed = value;
            }
        }
    }

    public bool IsAlive
    {
        get { return energy > 0; }
    }

    public ScoreBoard Board
    {
        get { return board; }
    }

    private void Awake()
    {
        startPosition = transform.position;
        board = new ScoreBoard(targetScore);
        ResetState();
    }

    // GameManager calls this only while the game is being played.
    public void Move()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // ClampMagnitude: going diagonally is not faster than going straight.
        Vector3 direction = Vector3.ClampMagnitude(new Vector3(x, 0f, z), 1f);
        Vector3 position = transform.position + direction * Speed * Time.deltaTime;

        // The player cannot leave the plane.
        position.x = Mathf.Clamp(position.x, -areaLimit, areaLimit);
        position.z = Mathf.Clamp(position.z, -areaLimit, areaLimit);
        transform.position = position;
    }

    public void ResetState()
    {
        Energy = maxEnergy;
        Speed = startSpeed;
        transform.position = startPosition;
        board.ResetState();
    }
}
