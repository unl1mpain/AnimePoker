using System.Collections.Generic;

public enum RoundStateType
{
    RoundStarted,
    PlayersAct,
    RoundEnded
}

public class BettingRound
{
    public RoundStateType RoundState { get; private set; }
    public bool RoundEnded => RoundState == RoundStateType.RoundEnded;
    private int maxStake;
    private readonly List<Player> playerList = new List<Player>();
    private int playerCount;
    private int currentIndex;
    private Player CurrentPlayer => playerList[currentIndex];

    public BettingRound(List<Player> players)
    {
        playerList = players;
        playerCount = players.Count;
    }

    public void NextTurn() 
    {
        int turnsWithoutMove = 0;
        while (RoundState != RoundStateType.PlayersAct)
        {
            if (PlayerMustAct(CurrentPlayer))
            {
                RoundState = RoundStateType.PlayersAct;
                return;
            }
            currentIndex = (currentIndex + 1) % playerCount;
            turnsWithoutMove++;
            if (turnsWithoutMove == playerList.Count)
            {
                RoundState = RoundStateType.RoundEnded;
                return;
            }
        }
    }

    private bool PlayerMustAct(Player player)
    {
        if (player.FirstMoveMade == false || player.CurrentStake < maxStake)
            return true;
        return false;
    }
}
