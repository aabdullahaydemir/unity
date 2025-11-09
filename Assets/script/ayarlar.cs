using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class ayarlar : MonoBehaviour
{
   // public static float zaman_ayari;
    public Toggle secim;
    public Color yesilrenk, kirmizirenk;

    // Start is called before the first frame update
    void Start()
    {
        secim = GetComponent<Toggle>();
        secim.onValueChanged.AddListener(delegate {
            ToogleValueChangedOccured(secim);
        });        
        if (PlayerPrefs.GetInt("ses_ayar") == 1)
        {
            secim.isOn = true;
            secim.image.color = yesilrenk;
        }
        else if (PlayerPrefs.GetInt("ses_ayar") == 0)
        {
            secim.isOn = false;
            secim.image.color = kirmizirenk;
        }

    }
    
    void ToogleValueChangedOccured(Toggle tglValue)
    {
        if (tglValue.isOn == true)
        {
            PlayerPrefs.SetInt("ses_ayar",1);
            secim.image.color = yesilrenk;          
        }
        else if (tglValue.isOn == false)
        {
            PlayerPrefs.SetInt("ses_ayar", 0);
            secim.image.color = kirmizirenk;
        }

    }
    // Update is called once per frame
    void Update()
    {
        
    }   
}
