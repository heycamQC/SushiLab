
using System;
using UnityEngine;

public abstract class DecoratorWallet : MonoBehaviour
{
    // Devuelve el saldo disponible en memoria.
    // No debe realizar una petición remota
    // cada vez que se consulta.
    public abstract bool TryGetBalance(
        out int balance
    );

    // Solicita una compra a la economía existente.
    // El resultado debe entregarse en el hilo
    // principal de Unity.
    public abstract void TryPurchase(
        string itemId,
        int price,
        Action<bool, string> onComplete
    );
}
