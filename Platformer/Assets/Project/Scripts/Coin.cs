using System;
using UnityEngine;

public class Coin : MonoBehaviour
{


    public event Action<Coin> OnCoinCollected;


    public void OnTriggerEnter2D(Collider2D collision)
    {
        bool isPlayer = collision.gameObject.CompareTag("Player");
        if (isPlayer)
        {
            OnCoinCollected?.Invoke(this);
            Destroy(gameObject);
        }
    }



}
