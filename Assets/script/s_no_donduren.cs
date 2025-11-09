using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class s_no_donduren : MonoBehaviour
{

    public Text soru_no_dondur;
    public static int soru_no_ata;
    // Start is called before the first frame update
    void Start()
    {
        if(sorular.soru_no_atama == PlayerPrefs.GetInt("soru_numarasi_yeni"))
        {
            soru_no_ata = PlayerPrefs.GetInt("soru_numarasi_yeni");
            soru_no_dondur.text = "" + soru_no_ata;
        }
        else
        {

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
