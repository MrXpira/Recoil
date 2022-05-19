using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KyleTheCollectablesVeryOwnScript : MonoBehaviour
{
    double currentPos;
    private void Start()
    {
        currentPos = transform.position.y;
    }
    // Update is called once per frame
    void Update()
    {
       /* if (transform.position.y > currentPos + 4)
        {
            transform.Translate(-Vector3.up * Time.deltaTime * .5f);
        } else
        {
            transform.Translate(Vector3.up * Time.deltaTime * .5f);
        }*/
        

        transform.Rotate(Vector3.up / 14);

        // Goodjob Kyle!!!!!!!!!!!!!!!!!!!!! :D
    }
    
}
