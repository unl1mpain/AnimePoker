using UnityEngine;

public class Player
{
    public int ChipsCount {  get; private set; }
    public int CurrentStake { get; private set; }
    public bool FirstMoveMade { get; private set; }
    public IMoveDecider MoveDecider { get; private set; }
    public bool HasFolded { get; private set; }
    public void NewRound()
    {
        FirstMoveMade = false;
        CurrentStake = 0;
    }

    public void Fold()
    {
        FirstMoveMade = true;
        HasFolded = true;
    }

    public void NewStake(int stake)
    {
        if (stake > (ChipsCount + CurrentStake))
        { 
            throw new System.ArgumentException("Ставка слишком велика!");
        }
        ChipsCount -= (stake - CurrentStake);
        CurrentStake = stake;
        FirstMoveMade = true;
    }

    public void Check()
    {
        FirstMoveMade = true;
        Debug.Log("Check made");
    }
}
