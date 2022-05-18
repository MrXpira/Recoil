using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KyleTheCollectablesVeryOwnScript : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.up / 14);
    }
    private void OnTriggerEnter(Collider other)
    {
        
    }
}
