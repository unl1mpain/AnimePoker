using UnityEngine;

[System.Serializable]
public class CardSpriteEntry
{
    public Suit Suit;
    public Rank Rank;
    public Sprite CardIcon;

    public CardSpriteEntry(Suit suit, Rank rank, Sprite cardIcon)
    {
        Suit = suit;
        Rank = rank;
        CardIcon = cardIcon;
    }
}
