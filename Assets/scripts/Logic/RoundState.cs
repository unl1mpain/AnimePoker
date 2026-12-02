using System.Collections.Generic;

public class RoundState
{
    public bool RoundEnded {  get; private set; }
    private int maxStake;
    private readonly List<Player> playerList = new List<Player>();
    private int playerCount;

    public RoundState(List<Player> players)
    {
        playerList = players;
        playerCount = players.Count;
    }

    public void RoundLogic()
    {
        while (!RoundEnded)
        {

        }    
    }

    private bool PlayerMustAct(Player player)
    {
        if (player.FirstMoveMade == false || player.CurrentStake < maxStake)
            return true;
        return false;
    }
}
