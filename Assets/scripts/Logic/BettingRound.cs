using System.Collections.Generic;

public enum RoundStateType
{
    NotStarted,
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

    public void NextTurn() 
    {
        int turnsWithoutMove = 0;
        while (turnsWithoutMove < playerList.Count)
        {
            if (PlayerMustAct(CurrentPlayer))
            {
                RoundState = RoundStateType.PlayersAct;
                CurrentPlayer.MoveDecider.RequestMove();
                return;
            }
            currentIndex = (currentIndex + 1) % playerCount;
            turnsWithoutMove++;
        }
        RoundState = RoundStateType.RoundEnded;
        foreach (Player player in playerList)
        {
            player.MoveDecider.MoveChosen -= OnMoveChosen;
        }
    }

    public BettingRound(List<Player> players)
    {
        playerList = players;
        playerCount = players.Count;
        foreach (Player player in playerList)
        {
            player.MoveDecider.MoveChosen += OnMoveChosen;
        }
    }

    private void OnMoveChosen(TurnAction action)
    {
    }

    private bool PlayerMustAct(Player player)
    {
        if (player.FirstMoveMade == false || player.CurrentStake < maxStake)
            return true;
        return false;
    }
}
