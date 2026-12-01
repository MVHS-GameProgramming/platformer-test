using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class CoinCollectionManager : MonoBehaviour
{

    private List<Coin> m_CoinList = new();


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Coin[] coins = FindObjectsByType<Coin>(FindObjectsSortMode.None);
        m_CoinList.AddRange(coins);
        foreach (Coin coin in m_CoinList)
        {
            coin.OnCoinCollected += HandleOnCoinCollected;
        }
    }

    private void HandleOnCoinCollected(Coin coin)
    {
        coin.OnCoinCollected -= HandleOnCoinCollected;
        m_CoinList.Remove(coin);

        if (m_CoinList.Count == 0)
        {
            Debug.Log("No more coins");
        }
    }


}
