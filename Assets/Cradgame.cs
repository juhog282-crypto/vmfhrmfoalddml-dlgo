using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Cradgame : MonoBehaviour
{
    public List<Card> cards;
    public List<Sprite> Sprites;
    private Card firstCard = null;
    private Card secondCard = null;
    private bool isChecking;
    
  

    void Start()
    {
        StarGame();
    }


    List<int> GeneratePairNumbers(int cardCount)
    {

        int pairCount = cardCount / 2;
        List<int> newCardNumbers = new List<int>();
        for (int i = 0; i < pairCount; ++i)
        {
            newCardNumbers.Add(i);
            newCardNumbers.Add(i);
        }


        for (int i = newCardNumbers.Count - 1; i > 0; i--)
        {
            int rnd = Random.Range(0, i + 1);
            int temp = newCardNumbers[i];
            newCardNumbers[i] = newCardNumbers[rnd];
            newCardNumbers[rnd] = temp;

        }
        return newCardNumbers;
    }

    private void StarGame()
    {
        List<int> randomPairNumbers = GeneratePairNumbers(cards.Count);
        for (int i = 0; i < cards.Count; ++i)
        {
            cards[i].SetCardNumber(randomPairNumbers[i]);
            cards[i].Setlmage(Sprites[randomPairNumbers[i]]);
            cards[i].isFront = false;
        }

    }
    private void CheckCard()
    {
        isChecking = true;

        if (firstCard.cardNumber == secondCard.cardNumber)
        {
            firstCard.isMatched = true;
            secondCard.isMatched = true;

            firstCard.ChangeColor(Color.magenta);

            secondCard.ChangeColor(Color.magenta);

            firstCard = null;
            secondCard = null;

        }
        else
        {
            Invoke("HideCard", 1.0f);
        }
    }

    public void HideCard()
    {
        firstCard.isFront = false;
        secondCard.isFront = false;

        firstCard.Flip(false);


        firstCard = null;
        secondCard = null;

        isChecking = false;
    }
    public void OnClickCard(Card card)
    {
        if(isChecking)
        {
            return;
        }
        if (firstCard == null)

        {
            firstCard = card;
            firstCard.Flip(true);

        }
        else if(firstCard != card)
        {
            secondCard = card;
            secondCard.Flip(true); 
        }

        if (firstCard != null && secondCard != null)
        {
            CheckCard();
        }
    }
}

   






