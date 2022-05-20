using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{
    private weaponFire rocketWf;
    public GameObject player;
    public GameObject explosion;
    private float radius = 10.0f;
    void Start()
    {
        rocketWf = GameObject.Find("RocketLauncher").GetComponent<weaponFire>();
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.gameObject.name);
        if (other.gameObject.tag != "Player" && other.gameObject.tag != "Weapon")
        {
            damageEntities();
            Instantiate(explosion, transform.position, transform.rotation);
            Destroy(gameObject);
        }
    }

    private void damageEntities()
    {
        RaycastHit[] hitUp = Physics.SphereCastAll(transform.position, radius, Vector3.up, radius);
        RaycastHit[] hitDown = Physics.SphereCastAll(transform.position, radius, Vector3.down, radius);
        foreach (RaycastHit hit in hitUp)
        {
            if(hit.collider.gameObject.tag == "Enemy")
            {
                hit.collider.gameObject.GetComponent<BasicEnemy>().TakeDamage(rocketWf.damage);
            }
            if (hit.collider.gameObject.tag == "Player")
            {
                hit.collider.gameObject.GetComponent<PlayerHealth>().damagePlayer(rocketWf.damage);
                hit.collider.gameObject.GetComponent<Rigidbody>().AddForce((transform.position - hit.collider.gameObject.transform.position).normalized * -rocketWf.recoilForce, ForceMode.Impulse);
            }
        }
    }
}
