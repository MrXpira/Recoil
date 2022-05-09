using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponSwitch : MonoBehaviour
{

    public State activeWeapon;
    public GameObject[] weapons;
    public weaponFire weaponShoot;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!weaponShoot.isReloading)
        {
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
            else if (Input.GetKeyDown("4"))
            {
                activeWeapon = State.ACTIVEWEAPON_ROCKETLAUNCHER;
                showCurrentWeapon();
            }

        }
        
    }

    public enum State
    {
        ACTIVEWEAPON_SCRAPPER,
        ACTIVEWEAPON_STANDARDISSUE,
        ACTIVEWEAPON_OLDRIFLE,
        ACTIVEWEAPON_ROCKETLAUNCHER
    };

    private void showCurrentWeapon()
    {
        if (activeWeapon == State.ACTIVEWEAPON_SCRAPPER)
        {
            weapons[0].SetActive(true);
            weapons[1].SetActive(false);
            weapons[2].SetActive(false);
            weapons[3].SetActive(false);
        }
        if (activeWeapon == State.ACTIVEWEAPON_STANDARDISSUE)
        {
            weapons[0].SetActive(false);
            weapons[1].SetActive(true);
            weapons[2].SetActive(false);
            weapons[3].SetActive(false);
        }
        if (activeWeapon == State.ACTIVEWEAPON_OLDRIFLE)
        {
            weapons[0].SetActive(false);
            weapons[1].SetActive(false);
            weapons[2].SetActive(true);
            weapons[3].SetActive(false);
        }
        if (activeWeapon == State.ACTIVEWEAPON_ROCKETLAUNCHER)
        {
            weapons[0].SetActive(false);
            weapons[1].SetActive(false);
            weapons[2].SetActive(false);
            weapons[3].SetActive(true);
        }
    }
}
