using UnityEngine;
using System.Collections.Generic;

public enum ResourceType
{
    Lumber,
    Textiles,
    Metal
}

public class ResourceBase : MonoBehaviour
{
    public ResourceType type;
    public List<ResourceBase> recipe;
    public float value;
}
