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
    private readonly List<Player> playerList;
    public DealController(List<Player> players)
    {
        bettingRound = new BettingRound(players);
        bettingRound.RoundEndedAction += OnRoundEnded;
        playerList = players;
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
            // отдать деньги все челу 

            return;
        }

        if (canMoveCount > 1) // не сбросивших оба, и оба могут ходить: запуск следующей стадии
        {
            currentDealStage++;
            bettingRound.StartRound();
            return;
        }

        currentDealStage = DealStage.Showdown;
        // не сбросивших оба, но ходить может только один (фолд или алл ин), карты до ривера и вскрытие
    }

}
