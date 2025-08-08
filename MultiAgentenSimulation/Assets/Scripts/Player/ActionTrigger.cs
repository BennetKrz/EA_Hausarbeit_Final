using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ActionTrigger : MonoBehaviour
{
    public List<GameObject> objectsInTrigger { get; private set; } = new();
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        objectsInTrigger.Add(other.gameObject);
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        objectsInTrigger.Remove(other.gameObject);
    }
}
