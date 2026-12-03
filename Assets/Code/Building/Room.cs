using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class Room
{
    //stores the cells it watches and the walls
    [SerializeField] List<Vector3> includedCells;
    [SerializeField] List<Surface> walls;
    
    void Start()
    {
        includedCells = new List<Vector3>();
    }

    public List<Vector3> getCells()
    {
        return includedCells;
    }

    public List<Surface> getWalls()
    {
        return walls;
    }
    
    public void addCells(List<Vector3> cells)
    {
        includedCells = cells;
    }

    public void addWalls(List<Surface> w)
    {
        walls = w;
    }

    public bool containsCell(Vector3 cell)
    {
        if (includedCells.Contains(cell))
        {
            return true;
        }

        return false;
    }
}
