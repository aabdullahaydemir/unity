using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class sure_sayaci_degisimi : MonoBehaviour
{
    public Slider slider;
    public static int zaman_degis;
    public void sure(float sure)
    {
        zaman_degis = (int)sure;
        PlayerPrefs.SetInt("sure",zaman_degis);
    }
    // Start is called before the first frame update
    void Start()
    {
        slider.value = PlayerPrefs.GetInt("sure");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
