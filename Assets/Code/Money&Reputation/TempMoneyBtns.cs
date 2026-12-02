using UnityEngine;

public class MoneyButtons : MonoBehaviour
{
    // Temporary script for the buttons to add and remove money 
    public void AddMoney()
    {
        MoneyManager.Instance.AddMoney(10);
    }

    public void RemoveMoney()
    {
        MoneyManager.Instance.RemoveMoney(10);
    }
}