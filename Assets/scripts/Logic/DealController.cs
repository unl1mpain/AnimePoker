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
    private int Bank = 0;
    private BettingRound bettingRound;
    private readonly List<Player> playerList;
    public DealController(List<Player> players)
    {
        bettingRound = new BettingRound(players);
        bettingRound.RoundEndedAction += OnRoundEnded;
        bettingRound.StakeMade += OnStakeMade;

        playerList = players;
        currentDealStage = DealStage.Preflop;
    }

    private void OnRoundEnded()
    {
        int notFoldedCount = 0;
        int canMoveCount = 0;
        for (int i = 0; i < playerList.Count; i++)
        {
            if (!playerList[i].HasFolded)
            {
                notFoldedCount++;
            }

            if (!playerList[i].HasFolded && !playerList[i].HasAllIn)
            {
                canMoveCount++;
            }
        }

        if (notFoldedCount == 1) // остался один не сбросивший, он забирает банк без вскрытия
        {
            foreach (Player player in playerList)
            {
                if (!player.HasFolded)
                {
                    player.GetWinnings(Bank);
                    Bank = 0;
                }
            }

            return;
        }

        if (canMoveCount > 1) // не сбросивших оба, и оба могут ходить: запуск следующей стадии
        {
            currentDealStage++;
            if (currentDealStage == DealStage.Showdown)
            {
                ShowdownStart();
                return;
            }
            bettingRound.StartRound();
            return;
        }

        currentDealStage = DealStage.Showdown;
        ShowdownStart();
        // не сбросивших оба, но ходить может только один (фолд или алл ин), карты до ривера и вскрытие
    }

    private void OnStakeMade(int RaiseBankBy)
    {
        Bank += RaiseBankBy;
    }
    
    private void ShowdownStart()
    {
        if (playerList[0].CurrentStake < playerList[1].CurrentStake)
        {
            int refund = playerList[1].CurrentStake - playerList[0].CurrentStake;
            playerList[1].GetWinnings(refund);
            Bank -= refund;
        }
        else if (playerList[0].CurrentStake > playerList[1].CurrentStake)
        {
            int refund = playerList[0].CurrentStake - playerList[1].CurrentStake;
            playerList[0].GetWinnings(refund);
            Bank -= refund;
        }
    }
}
