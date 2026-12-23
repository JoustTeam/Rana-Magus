using UnityEngine;

public class MoneyButtons : MonoBehaviour
{
    public int money = 10;
    // Temporary script for the buttons to add and remove money 
    public void AddMoney()
    {
        //MoneyManager.Instance.AddMoney(10);
        MoneyManager.Instance.ChangeMoney(money);
    }

    public void RemoveMoney()
    {
        //MoneyManager.Instance.RemoveMoney(10);
        MoneyManager.Instance.ChangeMoney(money * -1);
    }
}