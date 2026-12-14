using UnityEngine;

public class Player
{
    public int ChipsCount {  get; private set; }
    public int CurrentStake { get; private set; }
    public bool FirstMoveMade { get; private set; }
    public IMoveDecider MoveDecider { get; private set; }
    public bool HasFolded { get; private set; }
    public bool HasAllIn {  get; private set; }
    public HoleCards Hole { get ; private set; }
    public Player(int chipsCount, IMoveDecider moveDecider)
    {
        ChipsCount = chipsCount;
        MoveDecider = moveDecider;
        Hole = new HoleCards();
    }

    public void StartBettingRound()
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
            CurrentStake = ChipsCount + CurrentStake;
            ChipsCount = 0;
            Debug.Log("All in!");
            HasAllIn = true;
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

    public void StartDeal(Card card1, Card card2)
    {
        Hole.ClearHand();
        Hole.AddCard(card1);
        Hole.AddCard(card2);
        HasFolded = false;
        FirstMoveMade = false;
        HasAllIn = false;
    }

    public void GetWinnings(int winnedChips)
    {
        ChipsCount += winnedChips;
    }
}
