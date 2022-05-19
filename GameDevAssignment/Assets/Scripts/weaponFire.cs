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
    private bool isOverheating;
    private int overheatMeter = 1000;
    private int overheat;
    public int overheatSpeed = 150;
    public float weaponKnockback = 10;
    public float weaponKnockbackHorizMultiplyer = 1f;
    public float weaponKnockbackMulitplyer = .5f;
    void Start()
    {
        bulletCount = totalBullets;
        shotLine = GetComponent<LineRenderer>();
        fpsCam = GetComponentInParent<Camera>();
        gunAudio = GetComponents<AudioSource>();
        rb = GameObject.Find("FirstPersonController").GetComponent<Rigidbody>();
        player = GameObject.Find("FirstPersonController");
        ammo = GameObject.Find("Ammo").GetComponent<TextMeshProUGUI>();
        overheat = overheatMeter;
        gm = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    void Update()
    {
        if (gm.isRunning())
        {
            if (!reloading)
            {
                ammo.text = "Charges: " + bulletCount;
                if (Input.GetKeyDown(KeyCode.R) && bulletCount != totalBullets)
                {
                    ammo.text = "Reloading...";
                    bulletCount = 0;
                    reloading = true;
                    ws.reloading = true;
                    StartCoroutine(reload());

                }
            }


            if (Input.GetButton("Fire1") && Time.time > nextFire && bulletCount > 0 && !isOverheating && !reloading)
            {

                overheatMeter -= overheatSpeed;



                StartCoroutine(WeaponKnockback());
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
            }
            else
            {

                if (overheatMeter < overheat)
                {
                    overheatMeter += 5;
                }

            }
            if (isOverheating)
            {
                ammo.text = "Overheat!";
                StartCoroutine(reload());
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

    public IEnumerator WeaponKnockback()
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
        }

    }
    public enum weaponType
    {
        TYPE_SINGLEFIRE,
        TYPE_ROCKET
    }
}

