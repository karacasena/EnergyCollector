using UnityEngine;

// Abstract base class: it cannot be added to an object by itself.
// It keeps the code that all children share.
public abstract class Interactable : MonoBehaviour, IResettable
{
    [SerializeField] protected int amount = 20;
    [SerializeField] private bool hideOnTouch = true;

    protected Vector3 startPosition;

    protected virtual void Awake()
    {
        startPosition = transform.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            Apply(player);
            Debug.Log(gameObject.name + " touched. Energy: " + player.Energy);

            if (hideOnTouch)
            {
                // Hidden, not destroyed, so ResetState can bring it back.
                gameObject.SetActive(false);
            }
        }
    }

    // Abstract: there is no default effect, every child must write its own.
    protected abstract void Apply(PlayerController player);

    // Virtual: the default is a slow turn, a child may override it.
    public virtual void Animate()
    {
        transform.Rotate(0f, 45f * Time.deltaTime, 0f);
    }

    public void ResetState()
    {
        transform.position = startPosition;
        gameObject.SetActive(true);
    }
}
