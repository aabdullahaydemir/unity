using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GoogleMobileAds.Api;
public class soru_yazdir : MonoBehaviour
{

    //soru_yazdir soru_yaz = new soru_yazdir();
    public Text soru_yazisi_yazdir;
    public Text a_sikki_yazdir;
    public Text b_sikki_yazdir;
    public Text c_sikki_yazdir;
    public Text d_sikki_yazdir;
    public Text e_sikki_yazdir;
    public static int kontrol=0;
    void Start()
    {   /*     
        if (sorular.soru_no_yeni==1)
        {
            PlayerPrefs.SetInt("soru_numarasi_yeni",1);
            //bu kontrolü ilk soru ilk açýlýþta çýkmýyor o yüzden yapýyorum.    
        }        
        else
        {
            PlayerPrefs.GetInt("soru_numarasi_yeni");           
        }      */       
        yazdir();        
    }   
    private void Update()
    {
       
        //denemeler true false olmadýysa         
        if (PlayerPrefs.GetInt("deneme")==0&& kontrol ==0 && PlayerPrefs.GetInt("soru_numarasi_yeni") ==1)
        {
            yazdir();
            //ikinci olarak update durdurmak için kontrol yazdýk
            if (PlayerPrefs.GetInt("deneme") != 0)
            {
                yazdir();
                kontrol = 1;
            }
            
        }
    }
    public void yazdir()
    {

        if (PlayerPrefs.GetInt("deneme") == 1)
        {
            if (PlayerPrefs.GetInt("soru_numarasi_yeni")== 1)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_1_1;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_1_1;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_1_1;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_1_1;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_1_1;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_1_1;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_1_2;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_1_2;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_1_2;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_1_2;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_1_2;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_1_2;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_1_3;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_1_3;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_1_3;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_1_3;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_1_3;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_1_3;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_1_4;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_1_4;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_1_4;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_1_4;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_1_4;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_1_4;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_1_5;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_1_5;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_1_5;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_1_5;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_1_5;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_1_5;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_1_6;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_1_6;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_1_6;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_1_6;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_1_6;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_1_6;
            }
        }
        else if ( PlayerPrefs.GetInt("deneme") == 2)
        {
            if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_2_1;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_2_1;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_2_1;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_2_1;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_2_1;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_2_1;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_2_2;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_2_2;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_2_2;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_2_2;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_2_2;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_2_2;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_2_3;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_2_3;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_2_3;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_2_3;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_2_3;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_2_3;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_2_4;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_2_4;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_2_4;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_2_4;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_2_4;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_2_4;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_2_5;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_2_5;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_2_5;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_2_5;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_2_5;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_2_5;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_2_6;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_2_6;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_2_6;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_2_6;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_2_6;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_2_6;
            }
        }
        else if ( PlayerPrefs.GetInt("deneme") == 3)
        {
            if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_3_1;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_3_1;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_3_1;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_3_1;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_3_1;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_3_1;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_3_2;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_3_2;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_3_2;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_3_2;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_3_2;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_3_2;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_3_3;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_3_3;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_3_3;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_3_3;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_3_3;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_3_3;
                Debug.Log("Tarkan");
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_3_4;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_3_4;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_3_4;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_3_4;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_3_4;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_3_4;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_3_5;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_3_5;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_3_5;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_3_5;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_3_5;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_3_5;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_3_6;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_3_6;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_3_6;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_3_6;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_3_6;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_3_6;
            }
        }
        else if ( PlayerPrefs.GetInt("deneme") == 4)
        {
            if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_4_1;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_4_1;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_4_1;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_4_1;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_4_1;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_4_1;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_4_2;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_4_2;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_4_2;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_4_2;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_4_2;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_4_2;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_4_3;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_4_3;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_4_3;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_4_3;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_4_3;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_4_3;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_4_4;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_4_4;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_4_4;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_4_4;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_4_4;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_4_4;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_4_5;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_4_5;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_4_5;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_4_5;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_4_5;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_4_5;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_4_6;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_4_6;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_4_6;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_4_6;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_4_6;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_4_6;
            }
        }
        else if ( PlayerPrefs.GetInt("deneme") == 5)
        {
            if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_5_1;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_5_1;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_5_1;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_5_1;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_5_1;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_5_1;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_5_2;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_5_2;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_5_2;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_5_2;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_5_2;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_5_2;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_5_3;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_5_3;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_5_3;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_5_3;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_5_3;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_5_3;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_5_4;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_5_4;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_5_4;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_5_4;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_5_4;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_5_4;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_5_5;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_5_5;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_5_5;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_5_5;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_5_5;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_5_5;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_5_6;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_5_6;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_5_6;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_5_6;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_5_6;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_5_6;
            }
        }
        else if (PlayerPrefs.GetInt("deneme") == 6)
        {
            if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_6_1;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_6_1;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_6_1;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_6_1;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_6_1;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_6_1;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_6_2;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_6_2;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_6_2;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_6_2;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_6_2;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_6_2;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_6_3;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_6_3;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_6_3;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_6_3;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_6_3;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_6_3;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_6_4;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_6_4;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_6_4;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_6_4;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_6_4;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_6_4;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_6_5;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_6_5;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_6_5;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_6_5;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_6_5;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_6_5;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_6_6;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_6_6;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_6_6;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_6_6;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_6_6;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_6_6;
            }
        }
        else if (PlayerPrefs.GetInt("deneme") == 7)
        {
            if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_7_1;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_7_1;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_7_1;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_7_1;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_7_1;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_7_1;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_7_2;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_7_2;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_7_2;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_7_2;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_7_2;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_7_2;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_7_3;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_7_3;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_7_3;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_7_3;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_7_3;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_7_3;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_7_4;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_7_4;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_7_4;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_7_4;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_7_4;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_7_4;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_7_5;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_7_5;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_7_5;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_7_5;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_7_5;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_7_5;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_7_6;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_7_6;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_7_6;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_7_6;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_7_6;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_7_6;
            }
        }
        else if (PlayerPrefs.GetInt("deneme") == 8)
        {
            if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_8_1;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_8_1;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_8_1;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_8_1;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_8_1;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_8_1;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_8_2;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_8_2;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_8_2;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_8_2;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_8_2;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_8_2;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_8_3;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_8_3;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_8_3;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_8_3;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_8_3;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_8_3;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_8_4;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_8_4;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_8_4;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_8_4;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_8_4;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_8_4;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_8_5;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_8_5;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_8_5;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_8_5;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_8_5;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_8_5;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
            {
                soru_yazisi_yazdir.text = soru_yazilari.soru_yazisi_8_6;
                a_sikki_yazdir.text = soru_yazilari.a_sikki_8_6;
                b_sikki_yazdir.text = soru_yazilari.b_sikki_8_6;
                c_sikki_yazdir.text = soru_yazilari.c_sikki_8_6;
                d_sikki_yazdir.text = soru_yazilari.d_sikki_8_6;
                e_sikki_yazdir.text = soru_yazilari.e_sikki_8_6;
            }
        }
    }
    
    
}
