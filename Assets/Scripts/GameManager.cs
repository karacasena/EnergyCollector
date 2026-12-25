using System.Collections.Generic;
using UnityEngine;

// Controls the rules: playing, winning, losing and restarting.
public class GameManager : MonoBehaviour
{
    [SerializeField] private PlayerController player;

    private List<Interactable> interactables = new List<Interactable>();
    private List<IResettable> resettables = new List<IResettable>();
    private GameState state = GameState.Playing;

    public GameState State
    {
        get { return state; }
    }

    private void Start()
    {
        // Finds every child (Fruit, Trap, Poison, SpeedBoost) with the base type.
        interactables.AddRange(FindObjectsOfType<Interactable>());

        resettables.Add(player);
        resettables.AddRange(interactables);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Restart();
        }

        if (state != GameState.Playing)
        {
            return;
        }

        player.Move();

        // Polymorphism: one call, but each child runs its own Animate.
        foreach (Interactable item in interactables)
        {
            item.Animate();
        }

        CheckGameEnd();
    }

    private void CheckGameEnd()
    {
        if (!player.IsAlive)
        {
            state = GameState.Lost;
        }
        else if (player.Board.IsTargetReached)
        {
            state = GameState.Won;
        }
    }

    public void Restart()
    {
        foreach (IResettable item in resettables)
        {
            item.ResetState();
        }

        state = GameState.Playing;
    }
}
