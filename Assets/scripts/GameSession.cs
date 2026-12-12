using System;
public class GameSession
{
    private readonly Deck currentDeck;
    private readonly HandEvaluator evaluator = new HandEvaluator();
    public Hand Board { get; }
    public int PlayersCount = 2;
    public Player[] Players;
    //public HoleCards PlayerHand { get; }
    //public HoleCards EnemyHand { get; }
    public event Action StateChanged;

    public GameSession()
    {
        currentDeck = new Deck();
        Board = new Hand();

        Players = new Player[PlayersCount];
        for (int i = 0; i < PlayersCount; i++)
        {
            Players[i] = new Player(100, new EasyBotMoveDecider());
        }

        //PlayerHand = new HoleCards();
        //EnemyHand = new HoleCards();

        NewDeal();
    }

    public void NewDeal() 
    {
        Board.ClearHand();
        currentDeck.Reset();

        foreach (Player player in Players)
        {
            player.StartDeal(currentDeck.Draw(), currentDeck.Draw());
        }

        Board.AddCard(currentDeck.Draw());
        Board.AddCard(currentDeck.Draw());
        Board.AddCard(currentDeck.Draw());

        StateChanged?.Invoke();
    }

    public void DrawCard() 
    {
        if (Board.IsFull) return;
        Board.AddCard(currentDeck.Draw());
        StateChanged?.Invoke();
    }

    public ShowdownResult ResolveShowdown()
    {
        var playerResult = evaluator.Evaluate(Players[0].Hole.GetHand(), Board.GetHand());
        var enemyResult = evaluator.Evaluate(Players[1].Hole.GetHand(), Board.GetHand());

        if (playerResult == null || enemyResult == null)
        {
            return null;
        }

        ResultType showdownResultType;
        var comparison = playerResult.CompareTo(enemyResult);
        if (comparison < 0)
        {
            showdownResultType = ResultType.EnemyWin;
        }
        else if (comparison > 0)
        {
            showdownResultType = ResultType.PlayerWin;
        }
        else
        {
            showdownResultType = ResultType.Tie;
        }

        return new ShowdownResult(playerResult, enemyResult, showdownResultType);
    }
}
