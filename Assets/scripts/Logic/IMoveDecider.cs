public interface IMoveDecider
{
    public event System.Action<TurnAction> MoveChosen;
    void RequestMove(PlayerInfo gameStateInfo);
}
