using UnityEngine;

public class Player
{
    public int ChipsCount {  get; private set; }
    public int CurrentStake { get; private set; }
    public bool FirstMoveMade { get; private set; }
    public IMoveDecider MoveDecider { get; private set; }
    public bool HasFolded { get; private set; }
    public bool HasAllIn {  get; private set; }

    public Player(int chipsCount, IMoveDecider moveDecider)
    {
        ChipsCount = chipsCount;
        MoveDecider = moveDecider;
    }

    public void NewRound()
    {
        FirstMoveMade = false;
        CurrentStake = 0;
    }

    public void Fold()
    {
        FirstMoveMade = true;
        HasFolded = true;
        Debug.Log("Chips left:");
        Debug.Log(ChipsCount);
    }

    public void NewStake(int stake)
    {
        if (stake >= (ChipsCount + CurrentStake)) // дублирование кода переделать бы по хорошему
        {
            HasAllIn = true;
            CurrentStake = ChipsCount + CurrentStake;
            ChipsCount = 0;
            Debug.Log("All in!");
            FirstMoveMade = true;
            return;
            //throw new System.ArgumentException("Ставка слишком велика!");
        }
        ChipsCount -= (stake - CurrentStake);
        CurrentStake = stake;
        FirstMoveMade = true;
        Debug.Log("Chips left:");
        Debug.Log(ChipsCount);
    }

    public void Check()
    {
        FirstMoveMade = true;
        Debug.Log("Check made");
        Debug.Log("Chips left:");
        Debug.Log(ChipsCount);
    }
}
