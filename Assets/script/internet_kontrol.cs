using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class internet_kontrol : MonoBehaviour
{
    public GameObject baglanti_paneli;
    public void cikis()
    {
        Application.Quit();
    }
    // Start is called before the first frame update
    void Start()
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            baglanti_paneli.SetActive(true);
        }
        if (Application.internetReachability != NetworkReachability.NotReachable)
        {
            baglanti_paneli.SetActive(false);
        }
    }

    // Update is called once per frame
    public void devam()
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            baglanti_paneli.SetActive(true);
        }
        if (Application.internetReachability != NetworkReachability.NotReachable)
        {
            baglanti_paneli.SetActive(false);
        }
    }
}
