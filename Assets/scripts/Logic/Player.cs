public class Player
{
    public int ChipsCount {  get; private set; }
    public int CurrentStake { get; private set; }
    public bool FirstMoveMade { get; private set; }
    public IMoveDecider MoveDecider { get; private set; }
    public void NewRound()
    {
        FirstMoveMade = false;
        CurrentStake = 0;
    }

    public void NewStake(int stake)
    {
        if (stake > ChipsCount)
        {
            throw new System.ArgumentException("Ставка слишком велика!");
        }
        CurrentStake = stake;
    }
}
