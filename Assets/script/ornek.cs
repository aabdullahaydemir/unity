using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ornek : MonoBehaviour
{
    //public static int cevap;
    public static int cevap_1_1 = 3;
    public static int cevap_1_2 = 5;
    public static int cevap_1_3 = 4;
    public static int cevap_1_4 = 4;
    public static int cevap_1_5 = 1;
    public static int cevap_1_6 = 3;


    public static int cevap_2_1 = 1;
    public static int cevap_2_2 = 4;
    public static int cevap_2_3 = 5;
    public static int cevap_2_4 = 2;
    public static int cevap_2_5 = 3;
    public static int cevap_2_6 = 2;


    public static int cevap_3_1 = 4;
    public static int cevap_3_2 = 1;
    public static int cevap_3_3 = 2;
    public static int cevap_3_4 = 5;
    public static int cevap_3_5 = 4;
    public static int cevap_3_6 = 2;

    public static int cevap_4_1 = 5;
    public static int cevap_4_2 = 4;
    public static int cevap_4_3 = 2;
    public static int cevap_4_4 = 4;
    public static int cevap_4_5 = 3;
    public static int cevap_4_6 = 2;

    public static int cevap_5_1 = 4;
    public static int cevap_5_2 = 3;
    public static int cevap_5_3 = 5;
    public static int cevap_5_4 = 2;
    public static int cevap_5_5 = 5;
    public static int cevap_5_6 = 2;

    public static int cevap_6_1 = 3;
    public static int cevap_6_2 = 5;
    public static int cevap_6_3 = 5;
    public static int cevap_6_4 = 2;
    public static int cevap_6_5 = 1;
    public static int cevap_6_6 = 5;

    public static int cevap_7_1 = 2;
    public static int cevap_7_2 = 1;
    public static int cevap_7_3 = 1;
    public static int cevap_7_4 = 4;
    public static int cevap_7_5 = 2;
    public static int cevap_7_6 = 5;

    public static int cevap_8_1 = 4;
    public static int cevap_8_2 = 2;
    public static int cevap_8_3 = 5;
    public static int cevap_8_4 = 5;
    public static int cevap_8_5 = 2;
    public static int cevap_8_6 = 1;

    public static void deneme_1(int soru)
    {
        if (soru==1)
        {
            PlayerPrefs.SetInt("cevap", cevap_1_1);
        }
        else if (soru == 2)
        {
            PlayerPrefs.SetInt("cevap", cevap_1_2);
        }
        else if (soru == 3)
        {
            PlayerPrefs.SetInt("cevap", cevap_1_3);
        }
        else if (soru == 4)
        {
            PlayerPrefs.SetInt("cevap", cevap_1_4);
        }
        else if (soru == 5)
        {
            PlayerPrefs.SetInt("cevap", cevap_1_5);
        }
        else if (soru == 6)
        {
            PlayerPrefs.SetInt("cevap", cevap_1_6);
        }   
   
    }
    public static void deneme_2(int soru)
    {
        if (soru == 1)
        {
            PlayerPrefs.SetInt("cevap", cevap_2_1);
        }
        else if (soru == 2)
        {
            PlayerPrefs.SetInt("cevap", cevap_2_2);
        }
        else if (soru == 3)
        {
            PlayerPrefs.SetInt("cevap", cevap_2_3);
        }
        else if (soru == 4)
        {
            PlayerPrefs.SetInt("cevap", cevap_2_4);
        }
        else if (soru == 5)
        {
            PlayerPrefs.SetInt("cevap", cevap_2_5);
        }
        else if (soru == 6)
        {
            PlayerPrefs.SetInt("cevap", cevap_2_6);
        }

    }
    public static void deneme_3(int soru)
    {
        if (soru == 1)
        {
            PlayerPrefs.SetInt("cevap", cevap_3_1);
        }
        else if (soru == 2)
        {
            PlayerPrefs.SetInt("cevap", cevap_3_2);
        }
        else if (soru == 3)
        {
            PlayerPrefs.SetInt("cevap", cevap_3_3);
        }
        else if (soru == 4)
        {
            PlayerPrefs.SetInt("cevap", cevap_3_4);
        }
        else if (soru == 5)
        {
            PlayerPrefs.SetInt("cevap", cevap_3_5);
        }
        else if (soru == 6)
        {
            PlayerPrefs.SetInt("cevap", cevap_3_6);
        }

    }
    public static void deneme_4(int soru)
    {
        if (soru == 1)
        {
            PlayerPrefs.SetInt("cevap", cevap_4_1);
        }
        else if (soru == 2)
        {
            PlayerPrefs.SetInt("cevap", cevap_4_2);
        }
        else if (soru == 3)
        {
            PlayerPrefs.SetInt("cevap", cevap_4_3);
        }
        else if (soru == 4)
        {
            PlayerPrefs.SetInt("cevap", cevap_4_4);
        }
        else if (soru == 5)
        {
            PlayerPrefs.SetInt("cevap", cevap_4_5);
        }
        else if (soru == 6)
        {
            PlayerPrefs.SetInt("cevap", cevap_4_6);
        }

    }
    public static void deneme_5(int soru)
    {
        if (soru == 1)
        {
            PlayerPrefs.SetInt("cevap", cevap_5_1);
        }
        else if (soru == 2)
        {
            PlayerPrefs.SetInt("cevap", cevap_5_2);
        }
        else if (soru == 3)
        {
            PlayerPrefs.SetInt("cevap", cevap_5_3);
        }
        else if (soru == 4)
        {
            PlayerPrefs.SetInt("cevap", cevap_5_4);
        }
        else if (soru == 5)
        {
            PlayerPrefs.SetInt("cevap", cevap_5_5);
        }
        else if (soru == 6)
        {
            PlayerPrefs.SetInt("cevap", cevap_5_6);
        }

    }
    public static void deneme_6(int soru)
    {
        if (soru == 1)
        {
            PlayerPrefs.SetInt("cevap", cevap_6_1);
        }
        else if (soru == 2)
        {
            PlayerPrefs.SetInt("cevap", cevap_6_2);
        }
        else if (soru == 3)
        {
            PlayerPrefs.SetInt("cevap", cevap_6_3);
        }
        else if (soru == 4)
        {
            PlayerPrefs.SetInt("cevap", cevap_6_4);
        }
        else if (soru == 5)
        {
            PlayerPrefs.SetInt("cevap", cevap_6_5);
        }
        else if (soru == 6)
        {
            PlayerPrefs.SetInt("cevap", cevap_6_6);
        }

    }
    public static void deneme_7(int soru)
    {
        if (soru == 1)
        {
            PlayerPrefs.SetInt("cevap", cevap_7_1);
        }
        else if (soru == 2)
        {
            PlayerPrefs.SetInt("cevap", cevap_7_2);
        }
        else if (soru == 3)
        {
            PlayerPrefs.SetInt("cevap", cevap_7_3);
        }
        else if (soru == 4)
        {
            PlayerPrefs.SetInt("cevap", cevap_7_4);
        }
        else if (soru == 5)
        {
            PlayerPrefs.SetInt("cevap", cevap_7_5);
        }
        else if (soru == 6)
        {
            PlayerPrefs.SetInt("cevap", cevap_7_6);
        }

    }
    public static void deneme_8(int soru)
    {
        if (soru == 1)
        {
            PlayerPrefs.SetInt("cevap", cevap_8_1);
        }
        else if (soru == 2)
        {
            PlayerPrefs.SetInt("cevap", cevap_8_2);
        }
        else if (soru == 3)
        {
            PlayerPrefs.SetInt("cevap", cevap_8_3);
        }
        else if (soru == 4)
        {
            PlayerPrefs.SetInt("cevap", cevap_8_4);
        }
        else if (soru == 5)
        {
            PlayerPrefs.SetInt("cevap", cevap_8_5);
        }
        else if (soru == 6)
        {
            PlayerPrefs.SetInt("cevap", cevap_8_6);
        }

    }
    public static void Ornek_Cevap()
    {
        if (PlayerPrefs.GetInt("deneme") == 1)
        {
            deneme_1(PlayerPrefs.GetInt("soru_numarasi_yeni"));
        }
        else if (PlayerPrefs.GetInt("deneme") == 2)
        {
            deneme_2(PlayerPrefs.GetInt("soru_numarasi_yeni") );
        }
        else if (PlayerPrefs.GetInt("deneme") == 3)
        {
            deneme_3(PlayerPrefs.GetInt("soru_numarasi_yeni"));
        }
        else if ( PlayerPrefs.GetInt("deneme") == 4)
        {
            deneme_4(PlayerPrefs.GetInt("soru_numarasi_yeni"));
        }
        else if (PlayerPrefs.GetInt("deneme") == 5)
        {
            deneme_5(PlayerPrefs.GetInt("soru_numarasi_yeni"));
        }
        else if ( PlayerPrefs.GetInt("deneme") == 6)
        {
            deneme_6(PlayerPrefs.GetInt("soru_numarasi_yeni"));

        }
        else if ( PlayerPrefs.GetInt("deneme") == 7)
        {
            deneme_7(PlayerPrefs.GetInt("soru_numarasi_yeni"));

        }
        else if (PlayerPrefs.GetInt("deneme") == 8)
        {
            deneme_8(PlayerPrefs.GetInt("soru_numarasi_yeni"));
        }
    }
    
}
