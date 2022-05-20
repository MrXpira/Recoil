using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class weaponFire : MonoBehaviour
{
    private GameManager gm;
    private Camera fpsCam;
    public WeaponSwitch ws;
    public int recoilForce;
    public int damage;
    public float fireRate;
    public float weaponRange;
    public float hitForce;
    public Transform gunEnd;
    private WaitForSeconds shotDuration = new WaitForSeconds(0.1f);
    private AudioSource[] gunAudio;
    private LineRenderer shotLine;
    public GameObject rocket;
    private float nextFire;
    public Rigidbody rb;
    private GameObject player;
    public weaponType type;
    public TextMeshProUGUI ammo;
    public int reloadTime;
    public int totalBullets;
    public int bulletCount;
    public bool reloading;

    void Start()
    {
        bulletCount = totalBullets;
        shotLine = GetComponent<LineRenderer>();
        fpsCam = GetComponentInParent<Camera>();
        gunAudio = GetComponents<AudioSource>();
        rb = GameObject.Find("FirstPersonController").GetComponent<Rigidbody>();
        player = GameObject.Find("FirstPersonController");
        ammo = GameObject.Find("Ammo").GetComponent<TextMeshProUGUI>();
        gm = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    void Update()
    {
        Debug.Log(bulletCount);
        if (gm.isRunning())
        {
            if (!reloading)
            {
                //ammo.text = "Charges: " + bulletCount;
                if (Input.GetKeyDown(KeyCode.R) && bulletCount != totalBullets)
                {
                    ammo.text = "Reloading...";
                    bulletCount = 0;
                    reloading = true;
                    ws.reloading = true;
                    StartCoroutine(reload());

                }
            }


            if (Input.GetButton("Fire1") && Time.time > nextFire && bulletCount > 0 && !reloading)
            {
                nextFire = Time.time + fireRate;
                if (type == weaponType.TYPE_SINGLEFIRE)
                {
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
                if (type == weaponType.TYPE_ROCKET)
                {
                    Rigidbody projRb = Instantiate(rocket, gunEnd.position, gunEnd.transform.rotation).GetComponent<Rigidbody>();
                    projRb.AddForce(transform.forward * 40f, ForceMode.Impulse);
                    gunAudio[0].Play();
                }
                bulletCount -= 1;
                ammo.text = "Charges: " + bulletCount;
            }
        }
    }
    public bool isReloading {
        get { return reloading; }
    }

    public IEnumerator reload()
    {
        gunAudio[1].Play();
        yield return new WaitForSeconds(reloadTime);
        if (reloading)
        {
            bulletCount = totalBullets;
        }
       
        ammo.text = "Charges: " + bulletCount;
        reloading = false;
        ws.reloading = false;
    }
    private IEnumerator ShotEffect()
    {
        gunAudio[0].Play();
        shotLine.enabled = true;
        yield return shotDuration;
        shotLine.enabled = false;
    }

    // Added a recoil "animation" to the weapon. Super buggy. Depricated
    /*public IEnumerator WeaponKnockback()
    {
        float currentRotation = transform.rotation.x;
        //Vector3 currentPos = transform.position;
        double counter = 0;
        for (int i = (int)weaponKnockback; i > 0; i--)
        {
            counter += Time.deltaTime;
            if (counter >= fireRate)
            {
                transform.eulerAngles = new Vector3(currentRotation, 0, 0);
                //transform.position = currentPos;
            }
            transform.Rotate(-weaponKnockbackMulitplyer, 0, 0);
            //transform.Translate(new Vector3(0, 0, weaponKnockbackHorizMultiplyer), Space.Self);
            yield return null;
        }
        for (int i = (int)weaponKnockback; i > 0; i--)
        {
            counter += Time.deltaTime;
            if (counter >= fireRate)
            {
                transform.eulerAngles = new Vector3(currentRotation, 0, 0);
                //transform.position = currentPos;
            }
            transform.Rotate(weaponKnockbackMulitplyer, 0, 0);
            //transform.position = currentPos;
            yield return null;
        }*/

   // }
    public enum weaponType
    {
        TYPE_SINGLEFIRE,
        TYPE_ROCKET
    }
}

