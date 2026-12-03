using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.Security.AccessControl;

public class ObjectBase : MonoBehaviour
{
    [SerializeField] ResourceBase output;
    [SerializeField] List<ResourceType> input;
    [SerializeField] int outStorage;
    [SerializeField] List<ResourceType> inStorage;
    [SerializeField] int maxStorage;
    [SerializeField] float timer;
    Coroutine producingFunction;

    public void startProducingResources()
    {
        producingFunction = StartCoroutine(produceResources());
    }

    public void stopProducingResources()
    {
        StopCoroutine(producingFunction);
    }

    public bool tryAddInput(ResourceType resource)
    {
        if (inStorage.Count < maxStorage)
        {
            if (input.Contains(resource))
            {
                inStorage.Add(resource);
                return true;
            }
        }
        return false;
    }

    IEnumerator produceResources()
    {
        int count = 0;

        foreach (ResourceType resource in input)
        {
            if (inStorage.Contains(resource))
            {
                count++;
            }
        }
        
        if (count == input.Count)
        {
            while (timer > 0)
            {
                if (outStorage > maxStorage) break;

                yield return new WaitForSeconds(1f);
                timer--;
            }

            outStorage++;
            foreach (ResourceType resource in input)
            {
                input.Remove(resource);
            }
            producingFunction = StartCoroutine(produceResources());
        }        
    }

    public bool checkOutStorage()
    {
        return outStorage < maxStorage;
    }
}
