using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{
    public GameObject player;
    public GameObject explosion;
    private GameObject explode;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag != "Player")
        {
            explode = Instantiate(explosion, transform.position, transform.rotation);
            Destroy(gameObject);
            StartCoroutine(explosionDeinstantiate());
        }
    }

    private IEnumerator explosionDeinstantiate()
    {
        Debug.Log("hello");
        yield return new WaitForSeconds(3);
        Destroy(explosion);
    }
}
