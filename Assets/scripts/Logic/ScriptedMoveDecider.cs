using System;
using System.Collections.Generic;



public class ScriptedMoveDecider : IMoveDecider
{
    public event Action<TurnAction> MoveChosen;
    Queue<TurnAction> moves = new Queue<TurnAction>();
    public ScriptedMoveDecider(params TurnAction[] actions)
    {
        foreach (TurnAction a in actions) moves.Enqueue(a);
    }
    public void RequestMove(PlayerInfo playerInfo)
    {

        TurnAction next = moves.Dequeue(); // достанет рейз до 20
        MoveChosen?.Invoke(next);
    }
}
