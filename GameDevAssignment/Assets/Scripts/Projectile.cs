using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Vector3 startPos;
    public float despawnDistance;
    public int damage = 10;
    public PlayerHealth player;
    //private bool alreadyHit = false;

    void Start()
    {
        startPos = transform.position;
        player = GameObject.Find("FirstPersonController").GetComponent<PlayerHealth>();

    }

    void Update()
    {
        if(Mathf.Abs(Vector3.Distance(startPos, transform.position)) > despawnDistance)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" /*&& !alreadyHit*/)
        {
            player.damagePlayer(damage);
        }
        if (other.gameObject.tag != "Enemy")
        {
            Destroy(gameObject);
        }
    }
}
