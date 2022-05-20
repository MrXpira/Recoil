using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ammorb : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(Vector3.up / 14);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            weaponFire wf = other.gameObject.GetComponentInChildren<weaponFire>();
            wf.currentBullets = wf.totalBullets;
            wf.ammo.text = "Charges: " + wf.totalBullets;
            wf.reloading = false;
            wf.ws.reloading = false;
            Destroy(gameObject);
        }
    }
}
