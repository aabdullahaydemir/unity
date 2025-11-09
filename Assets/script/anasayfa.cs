using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using GoogleMobileAds.Api;
using UnityEngine.Networking;
//internet baðlantý kontrolü
public class anasayfa : MonoBehaviour
{
    public static int dongu_son = 0;
    private BannerView bannerView;
    public static int banner_reklam_kontrol;
    //private InterstitialAd interstitial;   

    private void RequestBanner()
    {
#if UNITY_ANDROID
        string adUnitId = "ca-app-pub-9008778366057696/1600097563";
#elif UNITY_IPHONE
            string adUnitId = "ca-app-pub-3940256099942544/2934735716";
#else
        string adUnitId = "unexpected_platform";
#endif

        // Create a 320x50 banner at the top of the screen.
        this.bannerView = new BannerView(adUnitId, AdSize.Banner, AdPosition.Bottom);
        // Create an empty ad request.
        AdRequest request = new AdRequest.Builder().Build();

        // Load the banner with the request.
        this.bannerView.LoadAd(request);
    }
    private void Start()
    {        
        if (PlayerPrefs.GetInt("sure") == 0)
        {
            PlayerPrefs.SetInt("sure",60);
            PlayerPrefs.SetInt("ses_ayar", 1);
            ayarlar ayar = new ayarlar();
            ayar.secim.image.color = ayar.yesilrenk;
        }
        MobileAds.Initialize(initStatus => { });
        this.RequestBanner();
    }

    private void Update()
    {        
        if (banner_reklam_kontrol == 1)
        {            
            MobileAds.Initialize(initStatus => { });
            this.RequestBanner();
            banner_reklam_kontrol = 0;
        }
        else if (banner_reklam_kontrol == 2)
        {
            bannerView.Destroy();
        }
    }
    public static void banner_kontrol(int deger)
    {
        banner_reklam_kontrol = deger;
    } 
    public int sahne;
    //private bool isConnected;

    //public static int soru_no = 0;
    public void Anasayfa_Diger_Sahne(){
        bannerView.Destroy();
        kpss_sahne.secili = 0;
        SceneManager.LoadScene(sahne);
    }    
    public void youtube_sayfamiz(){

        Application.OpenURL("https://www.youtube.com/channel/UC_KS38b_ber2XauQVphM4vw");
    }
    public void instagram_sayfamiz()
    {
        Application.OpenURL("https://www.instagram.com/guncel_bilgiler_kanali/?r=nametag");
    }
    public void twitter_sayfamiz()
    {
        Application.OpenURL("");
    }
    public void uygulamayi_guncelle()
    {
        Application.OpenURL("https://play.google.com/store/apps/details?id=com.gamedesigncenter.GuncelDeneme");
    }
   
    public void cikis()
    {
       bannerView.Destroy();
        Application.Quit();
    }
    // Start is called before the first frame update   
}
