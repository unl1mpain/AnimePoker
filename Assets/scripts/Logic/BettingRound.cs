using System;
using System.Collections.Generic;
using UnityEngine;

public enum RoundStateType
{
    NotStarted,
    PlayersAct,
    RoundEnded
}

public class BettingRound
{
    public RoundStateType RoundState { get; private set; }
    public event Action RoundEndedAction;
    private int maxStake;
    private readonly List<Player> playerList = new List<Player>();
    private int playerCount;
    private int currentIndex;
    private Player CurrentPlayer => playerList[currentIndex];
    public event Action<int> StakeMade;

    public void NextTurn()
    {
        int turnsWithoutMove = 0;
        while (turnsWithoutMove < playerList.Count)
        {
            if (PlayerMustAct(CurrentPlayer))
            {
                RoundState = RoundStateType.PlayersAct;
                CurrentPlayer.MoveDecider.RequestMove(new PlayerInfo(maxStake, CurrentPlayer));
                return;
            }
            currentIndex = (currentIndex + 1) % playerCount; // индекс сдвигается здесь, поэтому в OnMoveChosen сдвиг не нужен
            turnsWithoutMove++;
        }
        RoundState = RoundStateType.RoundEnded;
        foreach (Player player in playerList)
        {
            Debug.Log(string.Join(", ", player.ChipsCount, player.CurrentStake, player.HasAllIn));
            player.MoveDecider.MoveChosen -= OnMoveChosen;
        }
        RoundEndedAction?.Invoke();
    }

    public BettingRound(List<Player> players)
    {
        playerList = players;
        playerCount = players.Count;
    }

    public void StartRound() // TODO: префлоп
    {
        foreach (Player player in playerList)
        {
            player.MoveDecider.MoveChosen += OnMoveChosen;
            player.StartBettingRound();
        }
        currentIndex = 0;
        maxStake = 0;
        RoundState = RoundStateType.NotStarted;
        NextTurn();
    }

    private void OnMoveChosen(TurnAction action) // TODO: all-in
    {
        if (RoundState != RoundStateType.PlayersAct || CurrentPlayer.HasFolded || !ActionIsValid(action))
        {
            if (!ActionIsValid(action))
            {
                Debug.Log("Действие недоступно!");
                Debug.Log(action.MoveType);
            }
            return;
        }
            

        switch (action.MoveType)
        {
            case TurnActionType.Fold:
                CurrentPlayer.Fold();
                Debug.Log("Player folded");
                break;

            case TurnActionType.Check:
                CurrentPlayer.Check();
                break;

            case TurnActionType.Call:
                int stakeBefore = CurrentPlayer.CurrentStake;
                CurrentPlayer.NewStake(maxStake);
                if (maxStake != CurrentPlayer.CurrentStake)
                {
                    StakeMade?.Invoke(CurrentPlayer.CurrentStake - stakeBefore);
                    Debug.Log("AllIn made to");
                    Debug.Log(CurrentPlayer.CurrentStake);
                    break;
                }
                StakeMade?.Invoke(maxStake - stakeBefore);
                Debug.Log("Call made to");
                Debug.Log(CurrentPlayer.CurrentStake);
                break;

            case TurnActionType.Raise:
                maxStake = action.RaiseTo;
                StakeMade?.Invoke(maxStake - CurrentPlayer.CurrentStake);
                CurrentPlayer.NewStake(action.RaiseTo);
                Debug.Log("Raise made to");
                Debug.Log(maxStake);
                break;
            default:
                throw new System.ArgumentException("Непонятный ввод");
        }

        NextTurn();
    }

    private bool ActionIsValid(TurnAction action)
    {
        TurnActionType moveType = action.MoveType;
        switch (moveType)
        {
            case TurnActionType.Fold:
                return true;

            case TurnActionType.Check:
                if (CurrentPlayer.CurrentStake != maxStake)
                {
                    return false;
                    throw new System.ArgumentException("Нельзя сделать чек, ставка слишком мала!");
                }
                return true;

            case TurnActionType.Call:
                if (CurrentPlayer.CurrentStake >= maxStake)
                {
                    return false;
                    throw new System.ArgumentException("Нельзя сделать call, ставка и так слишком большая!");
                }
                return true;

            case TurnActionType.Raise:
                if (action.RaiseTo <= maxStake)
                {
                    return false;
                    throw new System.ArgumentException("Нельзя сделать Raise, рейз меньше макс ставки");
                }
                else if (CurrentPlayer.ChipsCount < (action.RaiseTo - CurrentPlayer.CurrentStake))
                {
                    return false;
                    throw new System.ArgumentException("Нельзя сделать Raise, не хватает денег");
                }
                return true;

            default:
                {
                    return false;
                }
        }
    }

    private bool PlayerMustAct(Player player)
    {
        if (player.HasFolded || player.HasAllIn)
            return false;
        if (player.FirstMoveMade == false || player.CurrentStake < maxStake)
            return true;

        return false;
    }
}
