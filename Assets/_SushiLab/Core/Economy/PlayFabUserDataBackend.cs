using System;
using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

public class PlayFabUserDataBackend : IBalanceBackend
{
    private const string Key = "SD_Balance";
    private readonly int startingBalance;
    private int cached;
    private readonly Queue<BalanceTransaction> pendingTransactions =
        new Queue<BalanceTransaction>();
    private bool transactionInProgress;

    private class BalanceTransaction
    {
        public int amount;
        public bool isAddition;
        public Action<bool, int> onDone;
    }

    public PlayFabUserDataBackend(int startingBalance) { this.startingBalance = startingBalance; }

    public void Load(Action<bool, int> onDone)
    {
        PlayFabClientAPI.GetUserData(new GetUserDataRequest { Keys = new List<string> { Key } },
            r =>
            {
                if (r.Data != null && r.Data.TryGetValue(Key, out var rec) && int.TryParse(rec.Value, out int b))
                {
                    cached = b;
                    onDone?.Invoke(true, cached);
                }
                else
                {
                    Write(startingBalance, onDone); // Primer inicio de sesión
                }
            },
            e => { Debug.LogError(e.GenerateErrorReport()); onDone?.Invoke(false, 0); });
    }

    public void Add(int amount, Action<bool, int> onDone)
    {
        EnqueueTransaction(amount, true, onDone);
    }

    public void Spend(int amount, Action<bool, int> onDone)
    {
        EnqueueTransaction(amount, false, onDone);
    }

    private void EnqueueTransaction(
        int amount,
        bool isAddition,
        Action<bool, int> onDone)
    {
        pendingTransactions.Enqueue(new BalanceTransaction
        {
            amount = amount,
            isAddition = isAddition,
            onDone = onDone
        });

        ProcessNextTransaction();
    }

    private void ProcessNextTransaction()
    {
        if (transactionInProgress || pendingTransactions.Count == 0)
            return;

        BalanceTransaction transaction = pendingTransactions.Dequeue();

        if (!transaction.isAddition && cached < transaction.amount)
        {
            transaction.onDone?.Invoke(false, cached);
            ProcessNextTransaction();
            return;
        }

        int newBalance = transaction.isAddition
            ? cached + transaction.amount
            : cached - transaction.amount;

        transactionInProgress = true;
        Write(newBalance, (ok, balance) =>
        {
            transactionInProgress = false;
            transaction.onDone?.Invoke(ok, balance);
            ProcessNextTransaction();
        });
    }

    private void Write(int value, Action<bool, int> onDone)
    {
        PlayFabClientAPI.UpdateUserData(
            new UpdateUserDataRequest { Data = new Dictionary<string, string> { { Key, value.ToString() } } },
            r => { cached = value; onDone?.Invoke(true, cached); },
            e => { Debug.LogError(e.GenerateErrorReport()); onDone?.Invoke(false, cached); });
    }
}