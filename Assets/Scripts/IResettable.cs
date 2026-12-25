// Interface: a contract. Every class that signs it must have ResetState().
// GameManager uses it to restart the game without knowing the real class.
public interface IResettable
{
    void ResetState();
}
