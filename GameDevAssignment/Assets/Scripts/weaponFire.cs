using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponFire : MonoBehaviour
{
    private Rigidbody playerRb;
    private Camera fpsCam;
    public int recoilForce = 100;
    public int damage = 1;
    public float fireRate = .35f;
    public float weaponRange = 50f;
    public float hitForce = 100f;
    public Transform gunEnd;
    private WaitForSeconds shotDuration = new WaitForSeconds(0.1f);
    private AudioSource gunAudio;
    private LineRenderer shotLine;
    private float nextFire;
    public BasicEnemy enemyScript;
    public PlayerMovement pm;

    void Start()
    {
        //playerRb = GetComponentInParent<Rigidbody>();
        shotLine = GetComponent<LineRenderer>();
        fpsCam = GetComponentInParent<Camera>();
        gunAudio = GetComponent<AudioSource>();
        pm = GameObject.Find("FirstPersonPlayer").GetComponent<PlayerMovement>();
    }

    void Update()
    {
        //Debug.Log(fpsCam.transform.forward);
        if (Input.GetButtonDown("Fire1") && Time.time > nextFire)
        {
            nextFire = Time.time + fireRate;
            StartCoroutine(ShotEffect());
            Vector3 rayOrigin = fpsCam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 0));
            RaycastHit hit;
            shotLine.SetPosition(0, gunEnd.position);
            if (Physics.Raycast(rayOrigin, fpsCam.transform.forward, out hit, weaponRange))
            {
                shotLine.SetPosition(1, hit.point);
            }
            else
            {
                shotLine.SetPosition(1, rayOrigin + (fpsCam.transform.forward * weaponRange));
            }
            pm.calculateVelocity(fpsCam.transform.forward * -recoilForce, true);
            //playerRb.AddForce(fpsCam.transform.forward * -recoilForce, ForceMode.Impulse);
            //Debug.Log(fpsCam.transform.forward * -recoilForce);
        }
    }

    private IEnumerator ShotEffect()
    {
        gunAudio.Play();
        shotLine.enabled = true;
        yield return shotDuration;
        shotLine.enabled = false;
    }
}
