using System;
using UnityEngine;


public class EasyBotMoveDecider : IMoveDecider
{
    public event Action<TurnAction> MoveChosen;
    public void RequestMove(PlayerInfo playerInfo)
    {
        DoMove(playerInfo);
    }

    private void DoMove(PlayerInfo playerInfo)
    {
        int currentStake = playerInfo.CurrentStake;
        int maxStake = playerInfo.MaxStake;
        int chipsCount = playerInfo.ChipsCount; 

        if (maxStake > chipsCount + currentStake)
        {
            Debug.Log("грустинка");
        }
            
        if (currentStake == maxStake)
        {
            Debug.Log("хочу чекнуть");
            MoveChosen?.Invoke(new TurnAction(TurnActionType.Check, maxStake));
        }
            
        else
        {
            Debug.Log("придется колнуть");
            MoveChosen?.Invoke(new TurnAction(TurnActionType.Call, maxStake));
        }
    }
}
