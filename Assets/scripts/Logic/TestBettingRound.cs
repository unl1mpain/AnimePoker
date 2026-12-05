using UnityEngine;
using System.Collections.Generic;

public class TestBettingRound : MonoBehaviour
{
    private List<Player> players = new List<Player>();
    private BettingRound bettingRound;
    void Start()
    {
        Player player1 = new Player(100, new ScriptedMoveDecider(new TurnAction(TurnActionType.Raise, 20)));
        Player player2 = new Player(100, new ScriptedMoveDecider(new TurnAction(TurnActionType.Fold, 0)));
        players.Add(player1);
        players.Add(player2);
        bettingRound = new BettingRound(players);
        bettingRound.NextTurn();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
