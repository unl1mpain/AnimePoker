public enum TurnActionType
{
    Fold,
    Call,
    Raise,
    Check
}

public class TurnAction
{
    public TurnActionType MoveType;
    public int RaiseTo;
}
