
using System;
using UnityEngine;

public class DecoratorEconomyWallet : DecoratorWallet
{
    public override bool TryGetBalance(out int balance)
    {
        balance = 0;

        if (EconomyManager.Instance == null)
            return false;

        balance = EconomyManager.Instance.Balance;

        return true;
    }

    public override void TryPurchase(
        string itemId,
        int price,
        Action<bool, string> onComplete)
    {
        EconomyManager economy = EconomyManager.Instance;

        if (economy == null)
        {
            onComplete?.Invoke(
                false,
                "Economia no disponible."
            );

            return;
        }

        if (price < 0 || string.IsNullOrEmpty(itemId))
        {
            onComplete?.Invoke(false, "Compra invalida.");
            return;
        }

        if (!economy.CanAfford(price))
        {
            onComplete?.Invoke(
                false,
                "No tienes suficientes Sushi Dolares."
            );

            return;
        }

        string transactionId =
            "decorator_" + itemId + "_" +
            Guid.NewGuid().ToString();

        bool success = economy.TrySpend(
            price,
            transactionId
        );

        onComplete?.Invoke(
            success,
            success
                ? "Compra realizada."
                : "No se pudo realizar la compra."
        );
    }
}
