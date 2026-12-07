using UnityEngine;


//A Child class of the moving NPCs to be used for Customer NPCs

//To be used in "AdjustReputation"
public enum reputationEffect
{
    Positive,
    Negative,
    VeryPositive,
    VeryNegative

}
public class Customers : MovingNPCs
{
    //Needs a way to select an item from a list of possible items
    public Customers(float moveSpeed) : base(moveSpeed)
    {
        moveSpeed = 1;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void EnterShop()
    {
        //Move to a location to start the loop
        //Exclamation above head to indicate request? 

        //WalkToDestination(Random Location in Main shop room);
    }

    public void MakeRequest()
    {
        //Make it so that when an NPC is clicked on they have a request
        //Pop-up above their head w/ what they want, or text box
    }

    public void CheckForItem()
    {
        //Possibly called when clicked on

        //Checks inventory for item/"asks" employee if the item is there
        //If item is there, go straight to buy item : BuyItem();
        //If not, wait for item : WaitForItem();

    }

    public void WaitForItem()
    {
        //If within timer and item found : BuyItem()
        //If timer finishes and still no item: CustomerFail()
    }

    public void CustomerFail()
    {
        //No item was found, show indicator of failure
        //After indication : Leave();
    }

    public void BuyItem()
    {
        //Remove item from inventory and add value to wallet
        //Happy customer based off of time left
        //If Cleared in short time (or immediately) AdjustReputation(reputationEffect.VeryPositive)
        //If Cleared in a longer time but within limit AdjustReputation(reputationEffect.Positive)
    }

    public void AdjustReputation(reputationEffect effect)
    {

        //Need to discuss reputation system before implementing
        switch (effect)
        {
            case reputationEffect.Positive:
                //Mild positive effect on overall reputation
                break;
            case reputationEffect.Negative:
                //Mild negative effect on overall reputation
                break;
            case reputationEffect.VeryNegative:
                //Very negative effect on overall reputation
                break;
            case reputationEffect.VeryPositive:
                //Very positive effect on overall reputation
                break;
        }

        Leave();
    }

    //To be used for browsing NPCs, filling space (Or when waiting for order to be fulfilled)
    public void Wander()
    {
        //Pick random locations until told otherwise
    }

    //Sends them back to spawn point to leave (Spawn Point should be just outside doors so can't be seen)
    public void Leave()
    {
        //Return to spawn point (outside door)
        //Destroy GameObject
    }
    
}
