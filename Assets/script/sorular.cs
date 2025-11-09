
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using GoogleMobileAds.Api;
public class sorular : MonoBehaviour
{
    public GameObject sonuc_paneli;

    public void sonuc_panli_ac()
    {
        if (sonuc_paneli != null)
        {
            sonuc_paneli.SetActive(true);
            dogru_sayisi_yazisi.text = "" + PlayerPrefs.GetInt("dogru_sayisi");
            yanlis_sayisi_yazisi.text = "" + PlayerPrefs.GetInt("yanlis_sayisi");

        }
    }
    //private InterstitialAd interstitial;
    public Text dogru_sayisi_yazisi;
    public Text yanlis_sayisi_yazisi;
    public Button buton_1;
    public Button buton_2;
    public Button buton_3;
    public Button buton_4;
    public Button buton_5;
    public static int soru_no_ata;
    public static int dogru_sayisi=0;
    public static int yanlis_sayisi=0;
    static string soru_kac;
    float zaman=2;
    //butuna týklanýrsa 0 olucak.
    int cevap_sikki=1;
    public static int soru_no_yeni;
    public static int ilk;
    public static int son;
    public static int tiklanan_hangisi=0;
    public static int soru_no_atama;
    public static int tekrar_tiklamama_icin=1;
    int cevap;
    int tekrar=0;
    public Color  yesilrenk,kirmizirenk;
   
    void Update()
    {
        if (tekrar==0)
        {
            if (PlayerPrefs.GetInt("deneme") == 1)
            {
                if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
                {                    
                    ornek.deneme_1(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
                {
                    ornek.deneme_1(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
                {
                    ornek.deneme_1(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
                {
                    ornek.deneme_1(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
                {
                    ornek.deneme_1(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
                {
                    ornek.deneme_1(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
            }
            else if (PlayerPrefs.GetInt("deneme") == 2)
            {
                if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
                {
                    ornek.deneme_2(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
                {
                    ornek.deneme_2(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
                {
                    ornek.deneme_2(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
                {
                    ornek.deneme_2(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
                {
                    ornek.deneme_2(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
                {
                    ornek.deneme_2(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
            }
            else if (PlayerPrefs.GetInt("deneme") == 3)
            {
                if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
                {
                    ornek.deneme_3(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
                {
                    ornek.deneme_3(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
                {
                    ornek.deneme_3(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
                {
                    ornek.deneme_3(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
                {
                    ornek.deneme_3(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
                {
                    ornek.deneme_3(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
            }
            else if (PlayerPrefs.GetInt("deneme") == 4)
            {
                if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
                {
                    ornek.deneme_4(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
                {
                    ornek.deneme_4(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
                {
                    ornek.deneme_4(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
                {
                    ornek.deneme_4(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
                {
                    ornek.deneme_4(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
                {
                    ornek.deneme_4(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
            }
            else if (PlayerPrefs.GetInt("deneme") == 5)
            {
                if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
                {
                    ornek.deneme_5(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
                {
                    ornek.deneme_5(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
                {
                    ornek.deneme_5(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
                {
                    ornek.deneme_5(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
                {
                    ornek.deneme_5(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
                {
                    ornek.deneme_5(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
            }
            else if (PlayerPrefs.GetInt("deneme") == 6)
            {
                if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
                {
                    ornek.deneme_6(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
                {
                    ornek.deneme_6(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
                {
                    ornek.deneme_6(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
                {
                    ornek.deneme_6(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;
                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
                {
                    ornek.deneme_6(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;

                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
                {
                    ornek.deneme_6(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;

                }
            }
            else if (PlayerPrefs.GetInt("deneme") == 7)
            {
                if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
                {
                    ornek.deneme_7(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;

                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
                {
                    ornek.deneme_7(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;

                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
                {
                    ornek.deneme_7(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;

                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
                {
                    ornek.deneme_7(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;

                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
                {
                    ornek.deneme_7(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;

                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
                {
                    ornek.deneme_7(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;

                }
            }
            else if (PlayerPrefs.GetInt("deneme") == 8)
            {
                if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
                {
                    ornek.deneme_8(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;

                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
                {
                    ornek.deneme_8(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;

                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
                {
                    ornek.deneme_8(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;

                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
                {
                    ornek.deneme_8(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;

                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
                {
                    ornek.deneme_8(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;

                }
                else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
                {
                    ornek.deneme_8(PlayerPrefs.GetInt("soru_numarasi_yeni"));
                    cevap = PlayerPrefs.GetInt("cevap");
                    tekrar = 1;

                }
            }
        }

       
        
        if (cevap_sikki == 0)
        {
            zaman_sayaci.tikladi = 1;
            zaman -= Time.deltaTime;
            if (zaman <= 0)
            {

                sahne_degis();
                tiklanan_hangisi = 0;
                cevap_sikki = 1;
                zaman_sayaci.tikladi = 0;
            }

        }

        if (tiklanan_hangisi != 0)
        {
            if (tiklanan_hangisi == 1)
            {
                if (cevap == 2)
                {
                    buton_2.image.color = Color.green;
                    tiklanan_hangisi = 0;
                }
                else if (cevap == 3)
                {
                    buton_3.image.color = Color.green;
                    tiklanan_hangisi = 0;
                }
                else if (cevap == 4)
                {
                    buton_4.image.color = Color.green;
                    tiklanan_hangisi = 0;
                }
                else if (cevap == 5)
                {
                    buton_5.image.color = Color.green;
                    tiklanan_hangisi = 0;
                }
            }
            else if (tiklanan_hangisi == 2)
            {
                if (cevap == 1)
                {
                    buton_1.image.color = Color.green;
                    tiklanan_hangisi = 0;
                }
                else if (cevap == 3)
                {
                    buton_3.image.color = Color.green;
                    tiklanan_hangisi = 0;
                }
                else if (cevap == 4)
                {
                    buton_4.image.color = Color.green;
                    tiklanan_hangisi = 0;
                }
                else if (cevap == 5)
                {
                    buton_5.image.color = Color.green;
                    tiklanan_hangisi = 0;
                }
            }
            else if (tiklanan_hangisi == 3)
            {
                if (cevap == 2)
                {
                    buton_2.image.color = Color.green;
                    tiklanan_hangisi = 0;
                }
                else if (cevap == 1)
                {
                    buton_1.image.color = Color.green;
                    tiklanan_hangisi = 0;
                }
                else if (cevap == 4)
                {
                    buton_4.image.color = Color.green;
                    tiklanan_hangisi = 0;
                }
                else if (cevap == 5)
                {
                    buton_5.image.color = Color.green;
                    tiklanan_hangisi = 0;
                }
            }
            else if (tiklanan_hangisi == 4)
            {
                if (cevap == 2)
                {
                    buton_2.image.color = Color.green;
                    tiklanan_hangisi = 0;
                }
                else if (cevap == 3)
                {
                    buton_3.image.color = Color.green;
                    tiklanan_hangisi = 0;
                }
                else if (cevap == 1)
                {
                    buton_1.image.color = Color.green;
                    tiklanan_hangisi = 0;
                }
                else if (cevap == 5)
                {
                    buton_5.image.color = Color.green;
                    tiklanan_hangisi = 0;
                }

            }
            else if (tiklanan_hangisi == 5)
            {
                if (cevap == 2)
                {
                    buton_2.image.color = Color.green;
                    tiklanan_hangisi = 0;
                }
                else if (cevap == 3)
                {
                    buton_3.image.color = Color.green;
                    tiklanan_hangisi = 0;
                }
                else if (cevap == 4)
                {
                    buton_4.image.color = Color.green;
                    tiklanan_hangisi = 0;
                }
                else if (cevap == 1)
                {
                    buton_1.image.color = Color.green;
                    tiklanan_hangisi = 0;
                }

            }
        }

    }   
    //float zaman=60;   
    public void sahne_degis()
    {
        if (PlayerPrefs.GetInt("soru_numarasi_yeni") < 6)
        {
            soru_no_yeni= PlayerPrefs.GetInt("soru_numarasi_yeni");
            ilk = soru_no_yeni;
            soru_no_yeni += 1;
            son = soru_no_yeni;
            Debug.Log("sahne degis"+son);
            if (ilk != son)
            {
                soru_no_atama = son;
                PlayerPrefs.SetInt("soru_numarasi_yeni", son);              

                if (PlayerPrefs.GetInt("deneme") == 1)
                {
                    tekrar_tiklamama_icin = 1;
                    SceneManager.LoadScene(2);
                }
                else if (PlayerPrefs.GetInt("deneme") == 2)
                {
                    tekrar_tiklamama_icin = 1;
                    SceneManager.LoadScene(2);
                }
                else if (PlayerPrefs.GetInt("deneme") == 3)
                {
                    tekrar_tiklamama_icin = 1;
                    SceneManager.LoadScene(2);
                }
                else if (PlayerPrefs.GetInt("deneme") == 4)
                {
                    tekrar_tiklamama_icin = 1;
                    SceneManager.LoadScene(2);
                }
                else if (PlayerPrefs.GetInt("deneme") == 5)
                {
                    tekrar_tiklamama_icin = 1;
                    SceneManager.LoadScene(2);
                }
                else if (PlayerPrefs.GetInt("deneme") == 6)
                {
                    tekrar_tiklamama_icin = 1;
                    SceneManager.LoadScene(2);
                }
                else if (PlayerPrefs.GetInt("deneme") == 7)
                {
                    tekrar_tiklamama_icin = 1;
                    SceneManager.LoadScene(2);
                }
                else if (PlayerPrefs.GetInt("deneme") == 8)
                {
                    tekrar_tiklamama_icin = 1;
                    SceneManager.LoadScene(2);
                }
            }
            else
            {
                dogru_sayisi = 0;
                yanlis_sayisi = 0;
}
        }
        else
        {
            PlayerPrefs.SetInt("soru_numarasi_yeni", 1);
            tekrar_tiklamama_icin = 1;
            soru_no_yeni = 1;
            sonuc_panli_ac();
            dogru_sayisi = 0;
            yanlis_sayisi = 0;
            //SceneManager.LoadScene(1);

        }
    }    
    public void btn_1(){
        if(tekrar_tiklamama_icin == 1){
            if ( cevap == 1)
            {
                if (PlayerPrefs.GetInt("ses_ayar") == 1)
                {
                    FindObjectOfType<ses_yonetici>().Play("dogru");
                }
                FindObjectOfType<ses_yonetici>().Play("dogru");
                buton_1.image.color = yesilrenk;
                dogru_sayisi += 1;
                PlayerPrefs.SetInt("dogru_sayisi", dogru_sayisi);
                cevap_sikki = 0;
                tekrar_tiklamama_icin = 2;
                
            }
            else
            {
                if (PlayerPrefs.GetInt("ses_ayar") == 1)
                {
                    FindObjectOfType<ses_yonetici>().Play("yanlis");
                }
                buton_1.image.color = kirmizirenk;
                yanlis_sayisi += 1;
                PlayerPrefs.SetInt("yanlis_sayisi", yanlis_sayisi);
                tiklanan_hangisi = 1;
                cevap_sikki = 0;
                tekrar_tiklamama_icin = 2;
            }
        }
        
    }
    public void btn_2(){
        if (tekrar_tiklamama_icin == 1)
        {
            if (cevap != 0 && cevap == 2)
            {
                if (PlayerPrefs.GetInt("ses_ayar") == 1)
                {
                    FindObjectOfType<ses_yonetici>().Play("dogru");
                }
                buton_2.image.color = yesilrenk;
                dogru_sayisi += 1;
                PlayerPrefs.SetInt("dogru_sayisi", dogru_sayisi);
                cevap_sikki = 0;
                tekrar_tiklamama_icin = 2;
            }
            else
            {
                if (PlayerPrefs.GetInt("ses_ayar") == 1)
                {
                    FindObjectOfType<ses_yonetici>().Play("yanlis");
                }
                buton_2.image.color = kirmizirenk;
                yanlis_sayisi += 1;
                PlayerPrefs.SetInt("yanlis_sayisi", yanlis_sayisi);
                tiklanan_hangisi = 2;
                cevap_sikki = 0;
                tekrar_tiklamama_icin = 2;
            }
        }
    }
    public void btn_3(){
        if (tekrar_tiklamama_icin == 1)
        {
            if (cevap != 0 && cevap == 3)
            {
                if (PlayerPrefs.GetInt("ses_ayar") == 1)
                {
                    FindObjectOfType<ses_yonetici>().Play("dogru");
                }
                buton_3.image.color = yesilrenk;
                dogru_sayisi += 1;
                PlayerPrefs.SetInt("dogru_sayisi", dogru_sayisi);
                cevap_sikki = 0;
                tekrar_tiklamama_icin = 2;
            }
            else
            {
                if (PlayerPrefs.GetInt("ses_ayar") == 1)
                {
                    FindObjectOfType<ses_yonetici>().Play("yanlis");
                }
                buton_3.image.color = kirmizirenk;
                yanlis_sayisi += 1;
                PlayerPrefs.SetInt("yanlis_sayisi", yanlis_sayisi);
                tiklanan_hangisi = 3;
                cevap_sikki = 0;
                tekrar_tiklamama_icin = 2;
            }
        }        
    }
    public void btn_4(){
        if (tekrar_tiklamama_icin == 1)
        {
            if (cevap != 0 && cevap == 4)
            {
                if (PlayerPrefs.GetInt("ses_ayar") == 1)
                {
                    FindObjectOfType<ses_yonetici>().Play("dogru");
                }
                buton_4.image.color = yesilrenk;
                dogru_sayisi += 1;
                PlayerPrefs.SetInt("dogru_sayisi", dogru_sayisi);
                cevap_sikki = 0;
                tekrar_tiklamama_icin = 2;
            }
            else
            {
                if (PlayerPrefs.GetInt("ses_ayar") == 1)
                {
                    FindObjectOfType<ses_yonetici>().Play("yanlis");
                }
                buton_4.image.color = kirmizirenk;
                yanlis_sayisi += 1;
                PlayerPrefs.SetInt("yanlis_sayisi", yanlis_sayisi);
                tiklanan_hangisi = 4;
                cevap_sikki = 0;
                tekrar_tiklamama_icin = 2;
            }
        }
    }
     public void btn_5(){
        if (tekrar_tiklamama_icin == 1)
        {
            if (cevap != 0 && cevap == 5)
            {
                if (PlayerPrefs.GetInt("ses_ayar") == 1)
                {
                    FindObjectOfType<ses_yonetici>().Play("dogru");
                }
                buton_5.image.color = yesilrenk;
                dogru_sayisi += 1;
                PlayerPrefs.SetInt("dogru_sayisi", dogru_sayisi);               
                cevap_sikki = 0;
                tekrar_tiklamama_icin = 2;
            }
            else
            {
                if (PlayerPrefs.GetInt("ses_ayar") == 1)
                {
                    FindObjectOfType<ses_yonetici>().Play("yanlis");
                }                
                buton_5.image.color = kirmizirenk;
                yanlis_sayisi += 1;
                PlayerPrefs.SetInt("yanlis_sayisi", yanlis_sayisi);
                tiklanan_hangisi = 5;
                cevap_sikki = 0;
                tekrar_tiklamama_icin = 2;
            }
        }  
    }  
    
}
