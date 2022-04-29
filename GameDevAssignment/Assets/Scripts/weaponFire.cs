using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class weaponFire : MonoBehaviour
{
    private Camera fpsCam;
    public int recoilForce = 5;
    public int damage = 1;
    public float fireRate = .35f;
    public float weaponRange = 50f;
    public float hitForce = 100f;
    public Transform gunEnd;
    public GameObject theScrapper;
    public GameObject standardIssue;
    public GameObject oldRifle;
    private WaitForSeconds shotDuration = new WaitForSeconds(0.1f);
    private AudioSource gunAudio;
    private LineRenderer shotLine;
    private float nextFire;
    public Rigidbody rb;
    public State activeWeapon;
    private GameObject player;

    void Start()
    {
        shotLine = GetComponent<LineRenderer>();
        fpsCam = GetComponentInParent<Camera>();
        gunAudio = GetComponent<AudioSource>();
        rb = GameObject.Find("FirstPersonController").GetComponent<Rigidbody>();
        player = GameObject.Find("FirstPersonController");
        
        activeWeapon = State.ACTIVEWEAPON_SCRAPPER;
    }

    void Update()
    {
        //amogus
        if (Input.GetKeyDown("1"))
        {
            activeWeapon = State.ACTIVEWEAPON_SCRAPPER;
            showCurrentWeapon();
        }
        else if (Input.GetKeyDown("2"))
        {
            activeWeapon = State.ACTIVEWEAPON_STANDARDISSUE;
            showCurrentWeapon();
        }
        else if (Input.GetKeyDown("3"))
        {
            activeWeapon = State.ACTIVEWEAPON_OLDRIFLE;
            showCurrentWeapon();
        }
        if (Input.GetButton("Fire1") && Time.time > nextFire)
        {
            nextFire = Time.time + fireRate;
            StartCoroutine(ShotEffect());
            Vector3 rayOrigin = fpsCam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 0));
            RaycastHit hit;
            shotLine.SetPosition(0, gunEnd.position);
            if (Physics.Raycast(rayOrigin, fpsCam.transform.forward, out hit, weaponRange))
            {
                shotLine.SetPosition(1, hit.point);
                BasicEnemy health = hit.collider.GetComponent<BasicEnemy>();
                if (health != null)
                {
                    health.TakeDamage(damage);
                }
            }
            else
            {
                shotLine.SetPosition(1, rayOrigin + (fpsCam.transform.forward * weaponRange));
            }

            if (!player.GetComponent<FirstPersonController>().IsGrounded || Camera.main.transform.rotation.eulerAngles.x >= 20)
            {
                rb.AddForce(fpsCam.transform.forward * -recoilForce, ForceMode.Impulse);
                
            }
                
        }
    }

    private IEnumerator ShotEffect()
    {
        gunAudio.Play();
        shotLine.enabled = true;
        yield return shotDuration;
        shotLine.enabled = false;
    }

    public enum State{
        ACTIVEWEAPON_SCRAPPER,
        ACTIVEWEAPON_STANDARDISSUE,
        ACTIVEWEAPON_OLDRIFLE
    };

    private void showCurrentWeapon()
    {
        if(activeWeapon == State.ACTIVEWEAPON_SCRAPPER)
        {
            theScrapper.SetActive(true);
            standardIssue.SetActive(false);
            oldRifle.SetActive(false);
        }
        if (activeWeapon == State.ACTIVEWEAPON_STANDARDISSUE)
        {
            theScrapper.SetActive(false);
            standardIssue.SetActive(true);
            oldRifle.SetActive(false);
        }
        if (activeWeapon == State.ACTIVEWEAPON_OLDRIFLE)
        {
            theScrapper.SetActive(false);
            standardIssue.SetActive(false);
            oldRifle.SetActive(true);
        }
    }
}

