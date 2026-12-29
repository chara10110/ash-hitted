using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class CardCatalogExport
{
    [Serializable]
    private class Catalog
    {
        public List<GameCard> cards;
        public string[] types;
        public string[] keywords;
    }

    [MenuItem("Tools/Cards/Export runtime catalog")]
    public static void Run()
    {
        var cards = CardLibrary.GetDefaultCards().OrderBy(c => c.cardId).ToList();
        var ids = new HashSet<int>();
        foreach (var card in cards)
        {
            if (!ids.Add(card.cardId) || !File.Exists($"Assets/Resources/CardImages/{card.cardId}.png"))
                throw new InvalidOperationException($"重复 ID 或卡图不存在 {card.cardId}");
        }
        var catalog = new Catalog {
            cards = cards,
            types = cards.Select(c => c.cardType.ToString()).ToArray(),
            keywords = cards.Select(c => c.keyword == CardKeyword.None ? "" : c.keyword.ToString()).ToArray()
        };
        File.WriteAllText("Library/card_catalog.json", JsonUtility.ToJson(catalog));
        Debug.Log($"Exported {cards.Count} cards. Run python generate_excel.py to refresh CSV and Excel.");
    }
}
