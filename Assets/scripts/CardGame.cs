using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class CardGame : MonoBehaviour
{
    [SerializeField] private CardView cardPrefab;
    [SerializeField] private Transform boardContainer;
    [SerializeField] private Transform playerContainer;
    [SerializeField] private Transform enemyContainer;

    private GameSession gameSession;

    private void Start()
    {
        gameSession = new GameSession();
        gameSession.StateChanged += ReDraw;
        ReDraw();
        //TestThreePairs();
    }

    private void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame) // draw
        {
            DrawCard();
        }

        if (Keyboard.current.fKey.wasPressedThisFrame)  // очистка партии и старт новой
        {
            NewDeal();
        }

        if (Keyboard.current.hKey.wasPressedThisFrame) // проверка комбинации
        {
            Showdown();
        }
    }

    public void DrawCard()
    {
        gameSession.DrawCard();
    }

    public void NewDeal()
    {
        gameSession.NewDeal();
    }

    public void Showdown()
    {
        ShowdownOutput();
    }

    private void OnDestroy()
    {
        gameSession.StateChanged -= ReDraw;
    }

    private void ReDraw()
    {
        RedrawHand(boardContainer, gameSession.Board);
        RedrawHand(enemyContainer, gameSession.Players[1].Hole);
        RedrawHand(playerContainer, gameSession.Players[0].Hole);
    }

    private void RedrawHand(Transform container, Hand hand)
    {
        for (int i = 0; i < container.childCount; i++)
        {
            Destroy(container.GetChild(i).gameObject);
        }
        foreach (Card card in hand.GetHand())
        {
            Instantiate(cardPrefab, container).Show(card);
        }
    }

    private void ShowdownOutput()
    {
        var showdownResult = gameSession.ResolveShowdown();
        if (showdownResult == null)
        {
            Debug.Log("Нет комбинации");
            return;
        }
        Debug.Log("Your combination:");
        Debug.Log(showdownResult.PlayerResult.Category);
        Debug.Log(string.Join(", ", showdownResult.PlayerResult.Tiebreakers));

        Debug.Log("Enemy combination:");
        Debug.Log(showdownResult.EnemyResult.Category);
        Debug.Log(string.Join(", ", showdownResult.EnemyResult.Tiebreakers));

        Debug.Log("Winner is:");
        switch (showdownResult.Outcome)
        {
            case ResultType.PlayerWin:
                Debug.Log("YOUUU!!!!!!");
                break;
            case ResultType.EnemyWin:
                Debug.Log("enemy :(");
                break;
            case ResultType.Tie:
                Debug.Log("WTF EQUAL");
                break;
        }
    }

    private void TestThreePairs()
    {
        var cards = new List<Card>
        {
            new Card(Suit.Hearts, Rank.Ace),
            new Card(Suit.Hearts, Rank.King),
            new Card(Suit.Clubs, Rank.Queen),
            new Card(Suit.Hearts, Rank.Jack),
            new Card(Suit.Hearts, Rank.Ten),
            new Card(Suit.Spades, Rank.Three),
            new Card(Suit.Spades, Rank.Two)
        };

        var result = new StraightFlushChecker().Check(cards);
        Debug.Log(result == null ? "null" : $"{result.Category}: {string.Join(", ", result.Tiebreakers)}");
    }
}
