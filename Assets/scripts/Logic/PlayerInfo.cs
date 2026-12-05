public class PlayerInfo
{
    public int MaxStake {  get; private set; }
    public int CurrentStake { get; private set; }
    public int ChipsCount { get; private set; }
    public PlayerInfo(int maxStake, Player player)   
    {
        MaxStake = maxStake;
        CurrentStake = player.CurrentStake;
        ChipsCount = player.ChipsCount;
    }
}
