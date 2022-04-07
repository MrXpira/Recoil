using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Vector3 startPos;
    public float despawnDistance;
    // Start is called before the first frame update
    void Start()
    {
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if(Mathf.Abs(Vector3.Distance(startPos, transform.position)) > despawnDistance)
        {
            Destroy(gameObject);
        }
    }
}
