 using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class MovingNPCs : MonoBehaviour
{

    //Dictionary for tracking individual timer values
    public Dictionary<GameObject, float> TimerStorage = new Dictionary<GameObject, float>();
    private NavMeshAgent agent;
    //public MonoBehaviour locationMarker; 
    public GameObject[] allPossibleDestinations;
    public GameObject debugDestination;

    //Mostly used for debug to seperate NPCs
    [Header("Leave blank for no names")]
    public string[] NPCNames;

    public TextMeshProUGUI nameTag;

    //Constructor for SpawnPoint to use to create NPCs
    public MovingNPCs(float moveSpeed)
    {
        _moveSpeed = moveSpeed;
    }

    [SerializeField] public float _moveSpeed;
    private Vector3 _targetLocation;


    //Need something to determine time of day

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        

        //Picks a random name from the list if it is not empty and it can find the text

        if (nameTag != null)
        {
            if (NPCNames.Length == 0)
            {
                nameTag.text = NPCNames[Random.Range(0, NPCNames.Length)];
            }
            else
            {
                nameTag.text = "";
            }
        }

        agent = GetComponent<NavMeshAgent>();
        StartMovement();

        //Temporary for testing
        //agent.destination = _targetLocation;
        //PauseMovement(5);
    }


    // Update is called once per frame
    void Update()
    {
        //checkStatus();

        
        //if (agent.velocity == Vector3.zero)
        //{
        //    Debug.Log("NPC Paused");
        //    PauseMovement(50);
        //}
    }

    public void CheckStatus()
    {
        //This can be used to pause it later

    }

    private void UpdateLocation(Vector3 targetLocation)
    {
        
        //Debug.Log(name + " moving to " + targetLocation);
        agent.destination = targetLocation;

        //Only one loop for finding memory issue
        Application.Quit();
        //StartMovement();
    }

    //Looks for all objects with the tag "NPCDestination" and adds them to a list of possible destinations
    //To be replaced with one to select destinations
    private void CalculateDestination()
    {
        Vector3 targetLocation;

        allPossibleDestinations = GameObject.FindGameObjectsWithTag("NPCDestination");

        int i = Random.Range(0, allPossibleDestinations.Length);
        targetLocation = allPossibleDestinations[i].transform.position;
        UpdateLocation(targetLocation);
    }


    /// <summary>
    /// Pauses movement for the time input, then continues by calling to update the destination
    /// Time is in milliseconds
    /// </summary>
    /// <param name="time"></param>
    public void StartMovement()
    {

        
        bool reachedDestination = (agent.velocity.x < 1 && agent.velocity.y < 1 && agent.velocity.z < 1);


        //Debug.Log(agent.remainingDistance);

        //float dist = agent.remainingDistance;
        //Needs to be entirely non-static or they all pause
        //isAtLocation = true;
        //if (dist != Mathf.Infinity && agent.pathStatus == NavMeshPathStatus.PathComplete && agent.remainingDistance == 0)
        if (reachedDestination)
        {

            //float totalPauseTime = 0f;
            //while (totalPauseTime < 2)
            //{
            //    totalPauseTime += Time.deltaTime;
            //    //Debug.Log(totalPauseTime);
            //}
            //Debug.Log("NPC moving");
            CalculateDestination();

        }
        else
        {
            //Try again if it's moving
            StartMovement();
            //Debug.Log("Try to count again");
        }

        //Getting stuck in a loop here!! 

    }

    public void WalkToDestination(Vector3 destination)
    {
        UpdateLocation(destination);
    }
}
