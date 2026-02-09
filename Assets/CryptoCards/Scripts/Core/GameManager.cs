using Assets.CryptoCards.Scripts.Class;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public Deck deck;

    void Start()
    {
        deck = new Deck();
        LoadCards(1);
    }

    public void LoadCards(int deckid)
    {
        string json = LoadJson(deckid);
        if (json != null)
        {
            deck.AddCardsFromJson(json);
        }
        else
        {
            Debug.LogError("Не удалось загрузить JSON файл.");
        }
    }

    public string LoadJson(int deckid)
    {
        TextAsset filename = Resources.Load<TextAsset>("deckpacks/deck" + deckid);
        if (filename == null)
        {
            return null;
        }
        return filename.text; 
    }
}

