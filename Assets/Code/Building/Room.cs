using UnityEngine;
using System.Collections.Generic;

public class Room : MonoBehaviour
{
    List<Vector3> includedCells;
    List<Surface> walls;
    
    void Start()
    {
        includedCells = new List<Vector3>();
    }
    
    public void addCells(List<Vector3> cells)
    {
        includedCells = cells;
    }

    public void addWalls(List<Surface> w)
    {
        walls = w;
    }
}
