using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CardSprite", menuName = "Cards/Card Sprite Set")]
public class CardSpriteSet : ScriptableObject
{
    [SerializeField] private List<CardSpriteEntry> cardSpriteEntrys = new List<CardSpriteEntry>();

    public Sprite GetSprite(Suit suit, Rank rank)
    {
        for (int i = 0; i < cardSpriteEntrys.Count; i++)
        {
            if (cardSpriteEntrys[i].Suit == suit && cardSpriteEntrys[i].Rank == rank)
            {
                return cardSpriteEntrys[i].CardIcon;
            }
        }
        throw new System.ArgumentException($"Нет спрайта для {rank} {suit}");
    }
}
