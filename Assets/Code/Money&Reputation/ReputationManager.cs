using UnityEngine;
using TMPro;

public class ReputationManager : MonoBehaviour
{
    public static ReputationManager Instance;

    public float reputation = 50f;

    public TMP_Text reputationText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        UpdateReputationUI();
    }
/*
    // Function that increases player's rep to a max of 100
    public void IncreaseReputation(float amount)
    {
        reputation += amount;
        reputation = Mathf.Clamp(reputation, 0f, 100f);

        UpdateReputationUI();
    }

    // Function that decreases player's rep to a min of 0
    public void DecreaseReputation(float amount)
    {
        reputation -= amount;
        reputation = Mathf.Clamp(reputation, 0f, 100f);

        UpdateReputationUI();
    }
*/
    public void ChangeReputation(float amount)
    {
        reputation += amount;
        reputation = Mathf.Clamp(reputation, 0f, 100f);

        UpdateReputationUI();
    }

    // Function that updates the player's rep on screen
    private void UpdateReputationUI()
    {
        if (reputationText != null)
        {
            reputationText.text = "Reputation: " +
                Mathf.RoundToInt(reputation) + "/100";
        }
    }
}
