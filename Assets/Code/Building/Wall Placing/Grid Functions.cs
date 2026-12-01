using UnityEngine;
using System;
using System.Collections.Generic;

public class GridFunctions : MonoBehaviour //stores the grid layout reference for other scripts to call on without a reference
{
    public static GridFunctions Instance { get; private set; }

    public Grid grid;
    public Bounds worldBounds;
    public event Action<Vector3, float, float, Vector3, Vector3> mergeWall;
    public event Action<Vector3> callDebugSphere;
    public bool mergingWalls = false;

    public List<Room> allRooms;

    void Awake() //finds the grid upon initialisation (assuming there is only 1 grid object)
    {
        if (Instance != null)
        {
            Debug.LogError("Found more than one Grid Functions in the scene.");
        }
        Instance = this;

        worldBounds = GameObject.Find("CameraBounds").GetComponent<BoxCollider>().bounds;
        allRooms = new List<Room>();
    }

    public Vector3 getGridCell(Vector3 pos) //takes a world position and returns the bottom left corner of the nearest grid cell
    {
        Vector3Int cellPos = grid.WorldToCell(pos);
        return grid.CellToWorld(cellPos);
    }

    public Vector3 getGridCellCenter(Vector3 pos) //takes a world position and returns center of the nearest grid cell
    {
        Vector3Int cellPos = grid.WorldToCell(pos);
        return grid.GetCellCenterWorld(cellPos);
    }

    public Vector3 cycleDirection(Vector3 dir)
    {
        if (dir == new Vector3(1,0,0))
        {
            return new Vector3(0,0,1);
        }
        else if (dir == new Vector3(0,0,1))
        {
            return new Vector3(-1,0,0);
        }
        else if (dir == new Vector3(-1,0,0))
        {
            return new Vector3(0,0,-1);
        }
        else
        {
            return dir;
        }
    }

    public void MergeWalls(Transform wall1, Transform wall2) //merges two walls into one wall
    {
        if (!mergingWalls)
        {
            mergingWalls = true;  
            //getting the scripts of both walls
            Surface sur1 = wall1.gameObject.GetComponent<Surface>();
            Surface sur2 = wall2.gameObject.GetComponent<Surface>();

            //getting their start and end positions
            Vector3 startOfWall1 = sur1.startPos;
            Vector3 endOfWall1 = sur1.endPos;
            Vector3 startOfWall2 = sur2.startPos;
            Vector3 endOfWall2 = sur2.endPos;

            //getting their rotations and scales
            float rotation = wall1.localEulerAngles.y;
            float wall1Scale = wall1.localScale.x - 0.3f;
            float wall2Scale = wall2.localScale.x - 0.3f;
            
            //finding out which point they share/overlap and their midpoint
            List<Vector3> calculatedPos = findMidpoint(startOfWall1, endOfWall1, startOfWall2, endOfWall2, wall1Scale, wall2Scale, rotation);
            Vector3 midPoint = calculatedPos[2];
            wall1Scale = calculatedPos[3].x; //also getting the adjusted scale

            //calculating the new scale
            float newScale = wall1Scale + wall2Scale + 0.3f;

            midPoint.y = wall1.localScale.y / 2; //adjusting for height

            //spawning the new wall
            mergeWall(midPoint, newScale, rotation, calculatedPos[0], calculatedPos[1]);

            mergingWalls = false;
        }
    }

    //finds which point the walls share / overlap
    List<Vector3> findMidpoint(Vector3 startOfWall1, Vector3 endOfWall1, Vector3 startOfWall2, Vector3 endOfWall2, float wall1Scale, float wall2Scale, float rotation)
    {
        Vector3 midPoint = new Vector3(0,0,0);
        List<Vector3> returnValue = new List<Vector3>();

        //if the walls do share a point
        if (startOfWall1 == startOfWall2)
        {
            //find the mid point and note the start and end of the new wall
            midPoint = (endOfWall1 + endOfWall2) / 2;
            returnValue.Add(endOfWall1);
            returnValue.Add(endOfWall2);
        }
        else if (startOfWall1 == endOfWall2)
        {
            midPoint = (startOfWall2 + endOfWall1) / 2;
            returnValue.Add(startOfWall2);
            returnValue.Add(endOfWall1);
        }
        else if (endOfWall1 == startOfWall2)
        {
            midPoint = (startOfWall1 + endOfWall2) / 2;
            returnValue.Add(startOfWall1);
            returnValue.Add(endOfWall2);
        }
        else if (endOfWall1 == endOfWall2)
        {
            midPoint = (startOfWall1 + startOfWall2) / 2;
            returnValue.Add(startOfWall1);
            returnValue.Add(startOfWall2);
        }
        else //the midpoint is not the same, so we need to find the points in the overlap
        {
            //first make an ordered list of the positions (sorted by x then z), lowest first
            //this is because the biggest and smallest vectors are likely to be the end points:
            //         ----------  wall 1
            // -------------       wall 2
            // largest to smallest
            List<Vector3> orderedPositions = new List<Vector3>();

            orderedPositions.Add(startOfWall1);
            orderedPositions.Add(endOfWall1);
            orderedPositions.Add(startOfWall2);
            orderedPositions.Add(endOfWall2);

            orderedPositions.Sort((a,b) =>
            {
                int result = a.x.CompareTo(b.x);

                if (result == 0)
                    result = a.z.CompareTo(b.z);

                return result;
            });

            //then calculate the overlap based on the rotation
            if (rotation == 0)
            {
                //and then find the new scale
                float diff = Mathf.Abs(orderedPositions[2].x-orderedPositions[1].x);
                wall1Scale -= diff;
            }
            else if (rotation == 90)
            {
                float diff = Mathf.Abs(orderedPositions[2].z-orderedPositions[1].z);
                wall1Scale -= diff;
            }
            else
            {
                float diff = Mathf.Abs(orderedPositions[2].x-orderedPositions[1].x + orderedPositions[2].z-orderedPositions[1].z);
                wall1Scale -= diff;
            }

            //find the midpoint and note the start and end of the new wall
            midPoint = (orderedPositions[0] + orderedPositions[3]) / 2;
            returnValue.Add(orderedPositions[0]);
            returnValue.Add(orderedPositions[3]);
        }

        //add the values to the return list
        returnValue.Add(midPoint);
        returnValue.Add(new Vector3(wall1Scale,0,0)); //using this for ease of storage

        return returnValue;
    }


    public void DetectRoom(Vector3 startCell) //finds a room based on connecting walls
    {
        Debug.Log("LOOKING FOR ROOM");

        Room currentRoom = null;

        foreach (Room r in allRooms)
        {
            if (r.containsCell(startCell))
            {
                Debug.Log("Already in a room");
                currentRoom = r;
            }
        }

        Vector3 wallDir = new Vector3(0,0,0);
        Vector3 startDir = new Vector3(0,0,0);
        Vector3 upDir = new Vector3(0,0,0);

        for (int x=-1 ; x<2 ; x++)
        {
            for (int z=-1 ; z<2 ; z++)
            {
                if (Mathf.Abs(x) == Mathf.Abs(z)) continue;

                RaycastHit[] hits = Physics.RaycastAll(startCell, new Vector3(x,0,z), 1);
                Debug.DrawRay(startCell, new Vector3(x,0,z), Color.red, 60);

                if (hits.Length != 0)
                {
                    foreach (RaycastHit hit in hits) //otherwise check if it hit a surface
                    {
                        Surface checkSurface = hit.collider.gameObject.GetComponent<Surface>();
                        if (checkSurface != null)
                        {
                            wallDir = new Vector3(x,0,z);
                        }
                    }
                }
            }
        }

        if (wallDir.x == 0 && wallDir.z == 0)
        {
            wallDir.x = 1;
        }

        upDir = new Vector3(-wallDir.x,0,-wallDir.z);
        startDir = new Vector3(wallDir.z,0,wallDir.x);

        Room newRoom = FindRoomCells(startCell, startDir, upDir);
        if (currentRoom != null && newRoom != null)
        {
            Debug.Log("Update Room");
            currentRoom.addCells(newRoom.getCells());
            currentRoom.addWalls(newRoom.getWalls());
        }
        else if (currentRoom == null && newRoom != null)
        {
            allRooms.Add(newRoom);
        }
    }

    public Room FindRoomCells(Vector3 startPos, Vector3 startDirection, Vector3 upDirection) //uses floodfill to find the cells in a room
    {
        Debug.Log("Looking for cells");

        //initialising lists and variables
        Vector3 currentPos = startPos;
        Vector3 direction = startDirection;
        Vector3 startOfRow = currentPos;

        List<Vector3> foundCells = new List<Vector3>();
        List<Surface> foundWalls = new List<Surface>();

        bool foundAllCells = false;
        bool movedUp = false;
        bool checkedAllAreas = false;
        
        while (!foundAllCells && currentPos.x < worldBounds.max.x && currentPos.z < worldBounds.max.z && currentPos.x > worldBounds.min.x && currentPos.z > worldBounds.min.z) //limits how long it can look for
        {
            if (!foundCells.Contains(currentPos)) foundCells.Add(currentPos); //add the current position
            callDebugSphere(currentPos);

            //use raycasts to check the next cell
            RaycastHit[] hits = Physics.RaycastAll(currentPos, direction, 1);
            Debug.DrawRay(currentPos, direction, Color.green, 60);

            if (hits.Length == 0) //if nothing is there, move on to it
            {               
                currentPos += direction;
                currentPos = getGridCellCenter(currentPos);
            }
            else
            {
                Debug.Log("Occupied cell");
                Surface checkSurface = null;
                foreach (RaycastHit hit in hits) //otherwise check if it hit a surface
                {
                    checkSurface = hit.collider.gameObject.GetComponent<Surface>();
                    if (checkSurface != null)
                    {
                        break;
                    }
                }

                if (checkSurface != null) //if it did hit a surface
                {
                    if (checkSurface.type == SurfaceType.Wall) //check if it was a wall
                    {
                        Debug.Log("Wall in cell");
                        if (!foundWalls.Contains(checkSurface)) foundWalls.Add(checkSurface);

                        //then check up

                        hits = Physics.RaycastAll(currentPos, upDirection, 1);

                        if (hits.Length == 0) //if nothing is there. move and check left and right. if there is a free cell, move to it
                        {
                            currentPos += upDirection;

                            hits = Physics.RaycastAll(currentPos, direction, 1);

                            if (hits.Length == 0)
                            {
                                currentPos += direction;
                            }
                            else
                            {
                                foreach (RaycastHit hit in hits) //otherwise check if it hit a surface
                                {
                                    checkSurface = hit.collider.gameObject.GetComponent<Surface>();
                                    if (checkSurface != null)
                                    {
                                        if (checkSurface.type == SurfaceType.Wall)
                                        {
                                            if (!foundWalls.Contains(checkSurface)) foundWalls.Add(checkSurface);
                                        }
                                    }
                                }
                                
                                direction *= -1;
                                
                                hits = Physics.RaycastAll(currentPos, direction, 1);

                                if (hits.Length == 0)
                                {
                                    currentPos += direction;
                                }
                                else //if there are no free cells, declare itself trapped and end the search
                                {
                                    foreach (RaycastHit hit in hits) //otherwise check if it hit a surface
                                    {
                                        checkSurface = hit.collider.gameObject.GetComponent<Surface>();
                                        checkSurface = hit.collider.gameObject.GetComponent<Surface>();
                                        if (checkSurface != null)
                                        {
                                            if (checkSurface.type == SurfaceType.Wall)
                                            {
                                                if (!foundWalls.Contains(checkSurface)) foundWalls.Add(checkSurface);
                                            }
                                        }
                                    }

                                    if (!checkedAllAreas)
                                    {
                                        Debug.Log("Checking back from start");
                                        checkedAllAreas = true;
                                        currentPos = startPos;
                                        direction = startDirection*-1;
                                        upDirection *= -1;
                                    }
                                    else
                                    {
                                        Debug.Log("Trapped");
                                        foundAllCells = true;
                                        break;
                                    }
                                }
                            }
                        }
                        else
                        {
                            foreach (RaycastHit hit in hits) //otherwise check if it hit a surface
                            {
                                checkSurface = hit.collider.gameObject.GetComponent<Surface>();
                                checkSurface = hit.collider.gameObject.GetComponent<Surface>();
                                if (checkSurface != null)
                                {
                                    if (checkSurface.type == SurfaceType.Wall)
                                    {
                                        if (!foundWalls.Contains(checkSurface)) foundWalls.Add(checkSurface);
                                    }
                                }
                            }

                            if (!checkedAllAreas)
                            {
                                Debug.Log("Checking back from start");
                                checkedAllAreas = true;
                                currentPos = startPos;
                                direction = startDirection*-1;
                                upDirection *= -1;
                            }
                            else
                            {
                                Debug.Log("Trapped");
                                foundAllCells = true;
                                break;
                            }
                        }
                    }
                }
                else //move on as usual
                {
                    currentPos += direction;
                    currentPos = getGridCellCenter(currentPos);
                }
            }
        }

        //debug stuff
        Debug.Log(foundCells.Count);
        string d = "{ ";
        foreach (Vector3 s in foundCells)
        {
            d += s.ToString() + ", ";
        }
        d += " }";
        Debug.Log(d);

        //if all cells were found, make a new room
        if (foundAllCells)
        {
            Room newRoom = new Room();
            newRoom.addCells(foundCells);
            newRoom.addWalls(foundWalls);
            return newRoom;
        }

        return null;
    }

    List<Surface> addNeighbours(List<Surface> uncheckedWalls, Surface currentWall, List<Surface> connectingWalls) //finds the neighbours of a grid cell
    {
        List<Surface> newNeighbours = currentWall.getNeighbours();
        Debug.Log(newNeighbours.Count);

        if (newNeighbours.Count > 0) //if the wall has stored neighbours
        {
            //add them to the associated lists
            foreach(Surface s in newNeighbours)
            {
                if (s == connectingWalls[0])
                {
                    uncheckedWalls.Add(s);
                }
                else if (!uncheckedWalls.Contains(s) && !connectingWalls.Contains(s))
                {
                    uncheckedWalls.Add(s);
                }
            }
        }
        else //otherwise it is alone
        {
            Debug.Log("Lone wall");
        }

        return uncheckedWalls;
    }

    void createRoom(List<Vector3> cells)
    {
        Room room = new Room();
        room.addCells(cells);
    }
}
