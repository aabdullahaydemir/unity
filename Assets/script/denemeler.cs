using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using GoogleMobileAds.Api;
using UnityEngine.UI;
public class denemeler : MonoBehaviour
{
    public static bool banner_kontrol_denemeler=false;    
    private int reklamgosterildi;
    public GameObject yukleniyor_paneli;
    private InterstitialAd interstitial;
    private int kontrol = 0;   
    public static int deneme;
    //deneme 1 için kontrol deneme = 0 yapýnca 2.soruda duruyor. bu yüzden baþak bir deðer daha tanýmlayalým.
    public static int deneme1 = 0;
    float reklam_gecikme_beklemesi = 1;
    //float reklam_gecikme_beklemesi = 10;
    bool yuklenmedi=false;
    //BANNER REKLAM    
    //private BannerView bannerView;

    // Start is called before the first frame update
    /*
    private void RequestBanner()
    {
#if UNITY_ANDROID
        string banner = "ca-app-pub-9008778366057696/1600097563";
#elif UNITY_IPHONE
            string adUnitId = "ca-app-pub-3940256099942544/2934735716";
#else
        string adUnitId = "unexpected_platform";
#endif

        // Create a 320x50 banner at the top of the screen.
        this.bannerView = new BannerView(banner, AdSize.Banner, AdPosition.Bottom);
        // Create an empty ad request.
        AdRequest request = new AdRequest.Builder().Build();

        // Load the banner with the request.
        this.bannerView.LoadAd(request);
    }*/
    private void RequestInterstitial()
    {
#if UNITY_ANDROID
        string adUnitId = "ca-app-pub-9008778366057696/2708648184";
#elif UNITY_IPHONE
        string adUnitId = "ca-app-pub-3940256099942544/4411468910";
#else
        string adUnitId = "unexpected_platform";
#endif

        // Initialize an InterstitialAd.
        this.interstitial = new InterstitialAd(adUnitId);

        // Called when an ad request has successfully loaded.
        this.interstitial.OnAdLoaded += HandleOnAdLoaded;
        // Called when an ad request failed to load.
        this.interstitial.OnAdFailedToLoad += HandleOnAdFailedToLoad;
        // Called when an ad is shown.
        this.interstitial.OnAdOpening += HandleOnAdOpened;
        // Called when the ad is closed.
        this.interstitial.OnAdClosed += HandleOnAdClosed;
        // Create an empty ad request.
        AdRequest request = new AdRequest.Builder().Build();
        // Load the interstitial with the request.
        this.interstitial.LoadAd(request);
    }
    public void HandleOnAdLoaded(object sender, EventArgs args)
    {
        yukleniyor_paneli.SetActive(false);
    }

    public void HandleOnAdFailedToLoad(object sender, AdFailedToLoadEventArgs args)
    {
        //yukleniyor_paneli.SetActive(true);
        //yuklenmedi = true;
        //gecis_reklami();
    }

    public void HandleOnAdOpened(object sender, EventArgs args)
    {
        yukleniyor_paneli.SetActive(false);
        //banner_kontrol_denemeler = true;
        //anasayfa.dongu_son = 1;
        yuklenmedi = false;
        gecis_reklami();
    }

    public void HandleOnAdClosed(object sender, EventArgs args)
    {
        anasayfa.banner_kontrol(1);
        interstitial.Destroy();
        kontrol = 1;
    }

    public void HandleOnAdLeavingApplication(object sender, EventArgs args)
    {
        yukleniyor_paneli.SetActive(false);
    }
    private void gecis_reklami()
    {
        if (!this.interstitial.IsLoaded())
        {
            yukleniyor_paneli.SetActive(false);
            banner_kontrol_denemeler = false;
            this.interstitial.Show();
            reklamgosterildi = 1;
            yuklenmedi = false;
        }
    }
    public void Start()
    {
        yukleniyor_paneli.SetActive(false);
        MobileAds.Initialize(initStatus => { });
        this.RequestInterstitial();       
        deneme = 0;
        deneme1 = 0;     
        PlayerPrefs.SetInt("deneme", 0);
        PlayerPrefs.SetInt("yanlis_sayisi", 0);
        PlayerPrefs.SetInt("dogru_sayisi", 0);
        PlayerPrefs.SetInt("soru_numarasi_yeni", 1);
       
    }
    private void Update()
    {  
        if (kontrol == 0)
        {
            reklam_gecikme_beklemesi -= Time.deltaTime;
            if (yuklenmedi == true && 10 == (int)reklam_gecikme_beklemesi)
            {
                AdRequest request = new AdRequest.Builder().Build();
                // Load the interstitial with the request.
                this.interstitial.LoadAd(request);
            }
            else if (yuklenmedi == true && 30 == (int)reklam_gecikme_beklemesi)
            {
                AdRequest request = new AdRequest.Builder().Build();
                // Load the interstitial with the request.
                this.interstitial.LoadAd(request);
            }
            else if (yuklenmedi == true && 50 == (int)reklam_gecikme_beklemesi)
            {
                AdRequest request = new AdRequest.Builder().Build();
                // Load the interstitial with the request.
                this.interstitial.LoadAd(request);
            }
            /*
            if (yuklenmedi == true && 2 == (int)reklam_gecikme_beklemesi)
            {
                AdRequest request = new AdRequest.Builder().Build();
                // Load the interstitial with the request.
                this.interstitial.LoadAd(request);
            }
            else if (yuklenmedi == true && 3 == (int)reklam_gecikme_beklemesi)
            {
                AdRequest request = new AdRequest.Builder().Build();
                // Load the interstitial with the request.
                this.interstitial.LoadAd(request);
            }
            else if (yuklenmedi == true && 4 == (int)reklam_gecikme_beklemesi)
            {
                AdRequest request = new AdRequest.Builder().Build();
                // Load the interstitial with the request.
                this.interstitial.LoadAd(request);
            }
            else if (yuklenmedi == true && 5 == (int)reklam_gecikme_beklemesi)
            {
                AdRequest request = new AdRequest.Builder().Build();
                // Load the interstitial with the request.
                this.interstitial.LoadAd(request);
            }
            else if (yuklenmedi == true && 6 == (int)reklam_gecikme_beklemesi)
            {
                AdRequest request = new AdRequest.Builder().Build();
                // Load the interstitial with the request.
                this.interstitial.LoadAd(request);
            }
            else if (yuklenmedi == true && 7 == (int)reklam_gecikme_beklemesi)
            {
                AdRequest request = new AdRequest.Builder().Build();
                // Load the interstitial with the request.
                this.interstitial.LoadAd(request);
            }
            else if (yuklenmedi == true && 8 == (int)reklam_gecikme_beklemesi)
            {
                AdRequest request = new AdRequest.Builder().Build();
                // Load the interstitial with the request.
                this.interstitial.LoadAd(request);
            }
            else if (yuklenmedi == true && 9 == (int)reklam_gecikme_beklemesi)
            {
                AdRequest request = new AdRequest.Builder().Build();
                // Load the interstitial with the request.
                this.interstitial.LoadAd(request);
            } 
            */
            if (reklam_gecikme_beklemesi <= 0)
            {
                if (reklamgosterildi != 1)
                {                    
                    kontrol = 1;
                    yukleniyor_paneli.SetActive(false);
                    banner_kontrol_denemeler = false;                    
                }
            }
        }
        PlayerPrefs.SetInt("yanlis_sayisi", 0);
        PlayerPrefs.SetInt("dogru_sayisi", 0);
        sorular.dogru_sayisi = 0;
        sorular.yanlis_sayisi = 0;
        sorular.tiklanan_hangisi = 0;
        sorular.tekrar_tiklamama_icin = 1;
        if (kontrol == 1)
        {
            if (deneme == 1 && deneme1 == 0)
            {
                deneme1 = 1;
               
                //interstitial.Destroy();
                banner_kontrol_denemeler = false;
                SceneManager.LoadScene(2);
                //Debug.Log("deneme_1");
            }
            else if (deneme == 2)
            {
               
                //interstitial.Destroy();
                banner_kontrol_denemeler = false;
                SceneManager.LoadScene(2);
            }
            else if (deneme == 3)
            {

               
                //interstitial.Destroy();
                banner_kontrol_denemeler = false;
                SceneManager.LoadScene(2);
            }
            else if (deneme == 4)
            {

               
                //interstitial.Destroy();
                banner_kontrol_denemeler = false;
                SceneManager.LoadScene(2);
            }
            else if (deneme == 5)
            {

              
                //interstitial.Destroy();
                banner_kontrol_denemeler = false;
                SceneManager.LoadScene(2);
            }
            else if (deneme == 6)
            {

                
                //interstitial.Destroy();
                banner_kontrol_denemeler = false;
                SceneManager.LoadScene(2);
            }
            else if (deneme == 7)
            {
                
                //interstitial.Destroy();
                banner_kontrol_denemeler = false;
                SceneManager.LoadScene(2);
            }
            else if (deneme == 8)
            {               
                //interstitial.Destroy();
                banner_kontrol_denemeler = false;
                SceneManager.LoadScene(2);
            }
        }
       
    }

    public void Anasayfa()
    {
        SceneManager.LoadScene(0);
    }
    public void Sahne_Degis(int sahne)
    {
        SceneManager.LoadScene(sahne);
    }
    public void deneme_1_secili()
    {
        //bannerView.Destroy();
        //yukleniyor_paneli.SetActive(true);
        banner_kontrol_denemeler = true;
        //anasayfa.dongu_son = 1;
        gecis_reklami();
        PlayerPrefs.SetInt("soru_numarasi_yeni", 1);
        PlayerPrefs.SetInt("deneme", 1);
        deneme = 1;
        anasayfa.banner_kontrol(2);
    }
    public void deneme_2_secili()
    {
        //bannerView.Destroy();
        //yukleniyor_paneli.SetActive(true);
        banner_kontrol_denemeler = true;
        //anasayfa.dongu_son = 1;
        gecis_reklami();
        PlayerPrefs.SetInt("soru_numarasi_yeni", 1);
        PlayerPrefs.SetInt("deneme", 2);
        deneme = 2;
        anasayfa.banner_kontrol(2);
    }
    public void deneme_3_secili()
    {
        //bannerView.Destroy();
        //yukleniyor_paneli.SetActive(true);
        banner_kontrol_denemeler = true;
        gecis_reklami();
        PlayerPrefs.SetInt("soru_numarasi_yeni", 1);
        PlayerPrefs.SetInt("deneme", 3);
        deneme = 3;
        anasayfa.banner_kontrol(2);
    }
    public void deneme_4_secili()
    {
        //bannerView.Destroy();
        //yukleniyor_paneli.SetActive(true);
        banner_kontrol_denemeler = true;
        gecis_reklami();
        PlayerPrefs.SetInt("soru_numarasi_yeni", 1);

        PlayerPrefs.SetInt("deneme", 4);
        deneme = 4;
        anasayfa.banner_kontrol(2);
    }
    public void deneme_5_secili()
    {
        //bannerView.Destroy();
        //yukleniyor_paneli.SetActive(true);
        banner_kontrol_denemeler = true;
        gecis_reklami();
        PlayerPrefs.SetInt("soru_numarasi_yeni", 1);

        PlayerPrefs.SetInt("deneme", 5);
        deneme = 5;
        anasayfa.banner_kontrol(2);
    }
    public void deneme_6_secili()
    {
        //bannerView.Destroy();
        //yukleniyor_paneli.SetActive(true);
        banner_kontrol_denemeler = true;
        gecis_reklami();
        PlayerPrefs.SetInt("soru_numarasi_yeni", 1);
        PlayerPrefs.SetInt("deneme", 6);
        deneme = 6;
        anasayfa.banner_kontrol(2);
    }
    public void deneme_7_secili()
    {
        //bannerView.Destroy();
        //yukleniyor_paneli.SetActive(true);
        banner_kontrol_denemeler = true;
        gecis_reklami();
        PlayerPrefs.SetInt("soru_numarasi_yeni", 1);
        PlayerPrefs.SetInt("deneme", 7);
        deneme = 7;
        anasayfa.banner_kontrol(2);
    }
    public void deneme_8_secili()
    {
        //bannerView.Destroy();
        //yukleniyor_paneli.SetActive(true);
        banner_kontrol_denemeler = true;
        gecis_reklami();
        PlayerPrefs.SetInt("soru_numarasi_yeni", 1);
        PlayerPrefs.SetInt("deneme", 8);
        deneme = 8;
        anasayfa.banner_kontrol(2);
    
    }

}
