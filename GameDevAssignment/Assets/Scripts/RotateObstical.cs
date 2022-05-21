using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateObstical : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(Vector3.up * Time.deltaTime * 20, Space.Self);
    }
}
