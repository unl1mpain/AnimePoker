using System.Collections.Generic;

public enum DealStage
{
    Preflop,
    Flop,
    Turn,
    River,
    Showdown
}
public class DealController
{
    private DealStage currentDealStage;
    private int Bank;
    private BettingRound bettingRound;
    public DealController(List<Player> players)
    {
        bettingRound = new BettingRound(players);
        bettingRound.RoundEndedAction += OnRoundEnded;
    }

    private void OnRoundEnded()
    {

    }
    
}
