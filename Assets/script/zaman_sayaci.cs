using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class zaman_sayaci : MonoBehaviour
{
    
    public static float zaman;      
    public Text zaman_text;
    //0 olduðu sürece zaman azalýr.
    public static int tikladi=0;
    // Start is called before the first frame update    
    void Start()
    {
        zaman = PlayerPrefs.GetInt("sure");
        zaman_text.text=""+zaman;   
    }
    
    // Update is called once per frame
    void Update()
    {
        if (tikladi == 0)
        {
            if (0 <= zaman)
            {
                zaman -= Time.deltaTime;
                zaman_text.text = "" + (int)zaman;
            }
            else
            {
                SceneManager.LoadScene(1);                
            }
        }   
    }    
}
