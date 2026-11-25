using UnityEngine;
using TMPro;

public class CardView : MonoBehaviour
{
    [SerializeField] private TMP_Text label;

    public void Show(Card card)
    {
        label.text = $"{RankToText(card.Rank)} {SuitToText(card.Suit)}";
    }

    private string RankToText(Rank rank)
    {
        string name = rank switch
        {
            Rank.Ace => "A",
            Rank.King => "K",
            Rank.Queen => "Q",
            Rank.Jack => "J",
            Rank.Ten => "10",
            Rank.Nine => "9",
            Rank.Eight => "8",
            Rank.Seven => "7",
            Rank.Six => "6",
            Rank.Five => "5",
            Rank.Four => "4",
            Rank.Three => "3",
            Rank.Two => "2",
            _ => throw new System.ArgumentOutOfRangeException()
        };
        return name;
    }

    private string SuitToText(Suit suit)
    {
        string name = suit switch
        {
            Suit.Spades => "S",
            Suit.Hearts => "H",
            Suit.Diamonds => "D",
            Suit.Clubs => "C",
            _ => throw new System.ArgumentOutOfRangeException()
        };
        return name;
    }
}
