using System;
using UnityEngine;

//
public enum EmployeeTask
{
    Wait,
    MakeItem,
    Checkout,
    MoveItem
}

//A Child class of the moving NPCs to be used for Employee NPCs
public class Employees : MovingNPCs
{

    public EmployeeTask currentTask;
    private bool hasTask;
    //GameObject for debug purposes change to specific type later
    [SerializeField] private GameObject _exclamationMark;

    //Would have a variable for held item
    //e.g. private GameObject _heldItem;

    public Employees(float moveSpeed) : base(moveSpeed)
    {
        moveSpeed = 1;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Adjust behaviours based on time of day
    }

    // Update is called once per frame
    void Update()
    {

    }

    //Called at the end of most tasks to figure out what the next task is
    public void NextTask()
    {
        switch (currentTask)
        {
            case EmployeeTask.Wait:
                //Wait in assigned location
                EmployeeWait();
                break;
            case EmployeeTask.MakeItem:
                MakeItem();
                break;
            case EmployeeTask.MoveItem:
                MoveItem();
                break;
            case EmployeeTask.Checkout:
                break;
        }
    }

    private void EmployeeWait()
    {
        while (!hasTask)
        {
            //Zero for placeholder
            //Set a destination as "Waiting" area, so the employees don't stand in the way of the customers
            //Set an exclamation mark above their head when they have nothing to do
            //Only way to leave this state is to be assigned a task
            WalkToDestination(Vector3.zero);

            if (currentTask != EmployeeTask.Wait)
            {
                NextTask();
            }

        }
    }



    public void MoveToTask()
    {
        WalkToDestination(Vector3.zero);
    }

    public void MakeItem()
    {
        //Go to bench to interact
        //Task should be stored on bench, not on NPC function to avoid multiple NPCs trying to do same task
        //Stop here until task complete, which will change task
    }

    public void MoveItem()
    {
        //Move item depending on location to move to
        //Add to overall inventory
        //Remove from held item
        //Is complete when held item is removed
        //e.g.
        //  If (!_heldItem){
        //      currentTask = Wait
        //      NextTask();
        //  }
    }

    public void Checkout()
    {
        //Go to checkout (Set Location for npc, moved by player)
        //Wait (task on checkout not here)
        //When cleared 
    }
    
}
