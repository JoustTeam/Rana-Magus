using UnityEngine;
using TMPro;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance;

    public int currentMoney = 100;
    public float rep = 1f;

    public TMP_Text moneyText;

    private void Awake()
    {
        Instance = this;
        UpdateMoneyUI();
    }

    // Changes money received based on reputation
    private float GetMoneyMultiplier()
    {
        float reputation = ReputationManager.Instance.reputation;
        /*
        if (reputation < 20)
            return 0.5f;

        else if (reputation < 40)
            return 0.75f;
        
        else if (reputation < 60)
            return 1f;
        
        else if (reputation < 80)
            return 1.25f;
        
        else
            return 1.5f;
        */
        return (reputation * 2.0f) / 100.0f;
    }
/*
    public void AddMoney(int amount)
    {
        // Adds money, likely once item is sold (Change in future to fit shops)
        if (amount <= 0) return;

        // Finds out how much money to give based off of the multiplier
        float multiplier = GetMoneyMultiplier();
        int finalAmount = Mathf.RoundToInt(amount * multiplier);

        // Stores the amount of money the player has
        currentMoney += finalAmount;
        UpdateMoneyUI();

        // Increases customer reputation
        if (ReputationManager.Instance != null)
        {
            ReputationManager.Instance.IncreaseReputation(1f);
        }
    }

    public bool RemoveMoney(int amount)
    {
        // Checks if enough money is available
        if (amount <= 0) return false;

        // Finds out how much money to give based off of the multiplier (Same as before)
        float multiplier = GetMoneyMultiplier();
        int finalAmount = Mathf.RoundToInt(amount * multiplier);

        if (currentMoney >= finalAmount)
        {
            currentMoney -= finalAmount;
            UpdateMoneyUI();

            // Decrease customer reputation
            if (ReputationManager.Instance != null)
            {
                ReputationManager.Instance.DecreaseReputation(1f);
            }
            // Just for now to test it out, will change to be under a different condition later

            return true;
        }

        Debug.Log("Not enough money!");
        return false;
    }
*/
    public bool ChangeMoney(float amount)
    {
        float multiplier = GetMoneyMultiplier();
        int finalAmount = Mathf.RoundToInt(amount * multiplier);
        currentMoney += finalAmount;

        UpdateMoneyUI();
        if (finalAmount >= 0 && ReputationManager.Instance != null)
        {
            ReputationManager.Instance.ChangeReputation(rep);
        }
        else if(finalAmount <= 0 && ReputationManager.Instance != null)
        {
            ReputationManager.Instance.ChangeReputation(rep * -1);
        }

        return true;
    }

    public void UpdateMoneyUI()
    {
        // When called, update money values on screen
        if (moneyText != null)
        {
            moneyText.text = "Money: " + NumberFormating.Format(currentMoney);
        }
    }
}
