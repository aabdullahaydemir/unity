using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
//using GoogleMobileAds.Api;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class kpss_zaman_hesaplama : MonoBehaviour
{

    //Odullu

    //public Text kpss_ay;
    public Text kpss_gun;
    public Text kpss_saat;
    public Text kpss_dakika;
    public Text kpss_saniye;
    public int sinav_secim;
    //private float ay, gun, saat,dakika, saniye;
    private float gun, saat, dakika, saniye;

    // Start is called before the first frame update
    void Start()
    {

        //banner için

        //PlayerPrefs.SetInt("kpss_yil", 2022);
        // PlayerPrefs.SetInt("kpss_ay",8);
        if (sinav_secim == 1)
        {
            PlayerPrefs.SetInt("kpss_lisans_gun", 1);
            PlayerPrefs.SetInt("kpss_lisans_saat", 10);
            PlayerPrefs.SetInt("kpss_lisans_dakika", 15);
            PlayerPrefs.SetInt("kpss_lisans_second", 0);
        }
        else if (sinav_secim == 2)
        {
            PlayerPrefs.SetInt("kpss_onlisans_gun", 1);
            PlayerPrefs.SetInt("kpss_onlisans_saat", 10);
            PlayerPrefs.SetInt("kpss_onlisans_dakika", 15);
            PlayerPrefs.SetInt("kpss_onlisans_second", 0);
        }
        else if (sinav_secim == 3)
        {
            PlayerPrefs.SetInt("kpss_ortaogretim_gun", 1);
            PlayerPrefs.SetInt("kpss_ortaogretim_saat", 10);
            PlayerPrefs.SetInt("kpss_ortaogretim_dakika", 15);
            PlayerPrefs.SetInt("kpss_ortaogretim_second", 0);
        }
        /*if (PlayerPrefs.GetInt("kpss_ay") - DateTime.Now.Month >= 0)
        {
            ay = PlayerPrefs.GetInt("kpss_ay") - DateTime.Now.Month;
        }
        else
        {

            ay = 12 + PlayerPrefs.GetInt("kpss_ay") - DateTime.Now.Month;
        }*/
        if (sinav_secim == 1)
        {
            DateTime dt_lisans = new DateTime(2022, 7, 31);
            TimeSpan fark_lisans = dt_lisans - DateTime.Today;

            gun = Convert.ToInt32(fark_lisans.TotalDays.ToString());
        }
        else if (sinav_secim == 2)
        {
            DateTime dt_onlisans = new DateTime(2022, 10, 2);
            TimeSpan fark_onlisans = dt_onlisans - DateTime.Today;

            gun = Convert.ToInt32(fark_onlisans.TotalDays.ToString());
        }
        else if (sinav_secim == 3)
        {
            DateTime dt_ortaogretim = new DateTime(2022, 11, 6);
            TimeSpan fark_ortaogretim = dt_ortaogretim - DateTime.Today;

            gun = Convert.ToInt32(fark_ortaogretim.TotalDays.ToString());
        }


        //yil = PlayerPrefs.GetInt("kpss_yil") - DateTime.Now.Year;

        // gun = PlayerPrefs.GetInt("kpss_gun") - DateTime.Now.Day;
        if (sinav_secim == 1)
        {
            if (PlayerPrefs.GetInt("kpss_lisans_saat") - DateTime.Now.Hour >= 0)
            {
                saat = PlayerPrefs.GetInt("kpss_lisans_saat") - DateTime.Now.Hour;
            }
            else
            {
                --gun;
                saat = 24 + PlayerPrefs.GetInt("kpss_lisans_saat") - DateTime.Now.Hour;
            }
            if (PlayerPrefs.GetInt("kpss_lisans_dakika") - DateTime.Now.Minute >= 0)
            {
                dakika = PlayerPrefs.GetInt("kpss_lisans_dakika") - DateTime.Now.Minute;
            }
            else
            {
                --saat;
                dakika = 60 + PlayerPrefs.GetInt("kpss_lisans_dakika") - DateTime.Now.Minute;

            }
            if (PlayerPrefs.GetInt("kpss_lisans_saniye") - DateTime.Now.Second >= 0)
            {
                saniye = PlayerPrefs.GetInt("kpss_lisans_saniye") - DateTime.Now.Second;
            }
            else
            {
                saniye = 60 + PlayerPrefs.GetInt("kpss_lisans_saniye") - DateTime.Now.Second;
            }
        }
        else if (sinav_secim == 2)
        {
            if (PlayerPrefs.GetInt("kpss_onlisans_saat") - DateTime.Now.Hour >= 0)
            {
                saat = PlayerPrefs.GetInt("kpss_onlisans_saat") - DateTime.Now.Hour;
            }
            else
            {
                --gun;
                saat = 24 + PlayerPrefs.GetInt("kpss_onlisans_saat") - DateTime.Now.Hour;
            }
            if (PlayerPrefs.GetInt("kpss_onlisans_dakika") - DateTime.Now.Minute >= 0)
            {
                dakika = PlayerPrefs.GetInt("kpss_onlisans_dakika") - DateTime.Now.Minute;
            }
            else
            {
                --saat;
                dakika = 60 + PlayerPrefs.GetInt("kpss_onlisans_dakika") - DateTime.Now.Minute;

            }
            if (PlayerPrefs.GetInt("kpss_onlisans_saniye") - DateTime.Now.Second >= 0)
            {
                saniye = PlayerPrefs.GetInt("kpss_onlisans_saniye") - DateTime.Now.Second;
            }
            else
            {
                saniye = 60 + PlayerPrefs.GetInt("kpss_onlisans_saniye") - DateTime.Now.Second;
            }
        }
        else if (sinav_secim == 3)
        {
            if (PlayerPrefs.GetInt("kpss_ortaogretim_saat") - DateTime.Now.Hour >= 0)
            {
                saat = PlayerPrefs.GetInt("kpss_ortaogretim_saat") - DateTime.Now.Hour;
            }
            else
            {
                --gun;
                saat = 24 + PlayerPrefs.GetInt("kpss_ortaogretim_saat") - DateTime.Now.Hour;
            }
            if (PlayerPrefs.GetInt("kpss_ortaogretim_dakika") - DateTime.Now.Minute >= 0)
            {
                dakika = PlayerPrefs.GetInt("kpss_ortaogretim_dakika") - DateTime.Now.Minute;
            }
            else
            {
                --saat;
                dakika = 60 + PlayerPrefs.GetInt("kpss_ortaogretim_dakika") - DateTime.Now.Minute;

            }
            if (PlayerPrefs.GetInt("kpss_ortaogretim_saniye") - DateTime.Now.Second >= 0)
            {
                saniye = PlayerPrefs.GetInt("kpss_ortaogretim_saniye") - DateTime.Now.Second;
            }
            else
            {
                saniye = 60 + PlayerPrefs.GetInt("kpss_ortaogretim_saniye") - DateTime.Now.Second;
            }
        }


        // Debug.Log("ay"+DateTime.Now.Month);
        //Debug.Log("gün"+DateTime.Now.Day);
        // Debug.Log("saat"+DateTime.Now.Hour);       
        //Debug.Log("dakika"+DateTime.Now.Minute);
        // Debug.Log("saniye"+DateTime.Now.Second);
        /*
        ay =12;
        gun =365;
        saat = 1;
        dakika=1;
        saniye=1;
        */

    }

    // Update is called once per frame
    void Update()
    {
        saniye -= Time.deltaTime;
        //kpss.text = "" + ay + ":" + gün +":" + saat + ":" + dakika + ":" + (int)saniye;
        //kpss_ay.text = "" + ay;
        kpss_gun.text = "" + gun;
        kpss_saat.text = "" + saat;
        kpss_dakika.text = "" + dakika;
        kpss_saniye.text = "" + (int)saniye;
        if (saniye <= 0)
        {
            dakika--;
            saniye = 59;
            if (dakika <= 0)
            {
                saat--;
                dakika = 59;
                if (saat <= 0)
                {
                    gun--;
                    saat = 23;
                    /* if (gun <= 0)
                     {
                         ay--;
                         gun = 29;
                     }*/
                }
            }
        }

    }

}
