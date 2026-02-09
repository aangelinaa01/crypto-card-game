using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.CryptoCards.Scripts.Class
{
    [System.Serializable]
    public class Deck
    {
        public List<Card> cards;

        public Deck()
        {
            cards = new List<Card>();
        }

        public void AddCardsFromJson(string json)
        {
            Card[] newCards = JsonUtility.FromJson<CardArray>(json).cards;
            cards.AddRange(newCards);
            Shuffle();
        }

        private void Shuffle()
        {
            for (int i = 0; i < cards.Count; i++)
            {
                Card temp = cards[i];
                int randomIndex = UnityEngine.Random.Range(i, cards.Count);
                cards[i] = cards[randomIndex];
                cards[randomIndex] = temp;
            }
        }
    }
}
