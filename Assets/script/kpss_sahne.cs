using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using GoogleMobileAds.Api;
using UnityEngine.UI;

public class kpss_sahne : MonoBehaviour
{
    public static bool banner_kontrol_kpss=false;
    public GameObject yukleniyor_paneli;
    private InterstitialAd interstitial;   
    private int reklamgosterildi;
    float reklam_gecikme_beklemesi = 1;
    //float reklam_gecikme_beklemesi = 10;
    public int sahne_gecis;
    private int kontrol=0;
    bool yuklenmedi=false;
    //public static int deneme = 0;
    //deneme 1 için kontrol deneme = 0 yapýnca 2.soruda duruyor. bu yüzden baþak bir deðer daha tanýmlayalým.
    //public static int deneme1 = 0;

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
    }
    */

    public int hangi_sinav;
    public static int secili;


    // Start is called before the first frame update
    
    void Start()
    {
        //yukleniyor_paneli.SetActive(false);
        MobileAds.Initialize(initStatus => { });
        this.RequestInterstitial();
         //hangi_sinav=0;
         //secili=0;
    //banner için
    //MobileAds.Initialize(initStatus => { });
    //this.RequestBanner();
    //banner içim
    /*
    string adUnitId;
#if UNITY_ANDROID
    adUnitId = "ca-app-pub-9008778366057696/2029226998";
#elif UNITY_IPHONE
        adUnitId = "ca-app-pub-3940256099942544/1712485313";
#else
        adUnitId = "unexpected_platform";
#endif
    //Odullu
    this.rewardedAd = new RewardedAd(adUnitId);

    // Called when an ad request has successfully loaded.
    this.rewardedAd.OnAdLoaded += HandleRewardedAdLoaded;
    // Called when an ad request failed to load.
    this.rewardedAd.OnAdFailedToLoad += HandleRewardedAdFailedToLoad;
    // Called when an ad is shown.
    this.rewardedAd.OnAdOpening += HandleRewardedAdOpening;
    // Called when an ad request failed to show.
    this.rewardedAd.OnAdFailedToShow += HandleRewardedAdFailedToShow;
    // Called when the user should be rewarded for interacting with the ad.
    this.rewardedAd.OnUserEarnedReward += HandleUserEarnedReward;
    // Called when the ad is closed.
    this.rewardedAd.OnAdClosed += HandleRewardedAdClosed;
    //this.rewardedAd = new RewardedAd(adUnitId);
    // Create an empty ad request.
    AdRequest request = new AdRequest.Builder().Build();
    // Load the rewarded ad with the request.
    this.rewardedAd.LoadAd(request);
    */
}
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
        //yukleniyor_paneli.SetActive(false);
        yuklenmedi = false;
    }

    public void HandleOnAdFailedToLoad(object sender, AdFailedToLoadEventArgs args)
    {
        //yukleniyor_paneli.SetActive(true);
        // yuklenmedi = true;
        //gecis_reklami();
        kontrol = 1;
        yuklenmedi = false;
    }

    public void HandleOnAdOpened(object sender, EventArgs args)
    {
        yukleniyor_paneli.SetActive(false);
        //anasayfa.dongu_son = 1;
        yuklenmedi = false;
        gecis_reklami();

    }

    public void HandleOnAdClosed(object sender, EventArgs args)
    {
        //anasayfa.dongu_son = 1;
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
            banner_kontrol_kpss = false;
            this.interstitial.Show();
            reklamgosterildi = 1;
        }
    }
    // Update is called once per frame
    void Update()
    {  
        if (kontrol == 1)
        {
            if (secili == 1 && hangi_sinav == 1)
            {
                //interstitial.Destroy();
                //hangi_sinav = 0;
                banner_kontrol_kpss = false;
                SceneManager.LoadScene("lisans");
            }
            else if (secili == 2 && hangi_sinav == 2)
            {
                //interstitial.Destroy();
                //hangi_sinav = 0;
                banner_kontrol_kpss = false;
                SceneManager.LoadScene("onlisans");               
            }
            else if (secili == 3 && hangi_sinav == 3)
            {
                //interstitial.Destroy();
                //hangi_sinav = 0;
                banner_kontrol_kpss = false;
                SceneManager.LoadScene("ortaogretim");
            }
        }
    }

    public void kpss_lisans_secili()
    {
        
        //yukleniyor_paneli.SetActive(true);
        banner_kontrol_kpss = true;
        //anasayfa.dongu_son = 1;
        anasayfa.banner_kontrol(2);
        secili = 1;              
        gecis_reklami();
    }
    public void kpss_onlisans_secili()
    {
        
        //yukleniyor_paneli.SetActive(true);        
        banner_kontrol_kpss = true;
        //anasayfa.dongu_son = 1;
        anasayfa.banner_kontrol(2);
        secili = 2;
        gecis_reklami();
    }
    public void kpss_ortaogretim_secili()
    {
       
        //yukleniyor_paneli.SetActive(true);        
        banner_kontrol_kpss = true;
        //anasayfa.dongu_son = 1;
        anasayfa.banner_kontrol(2);
        secili = 3;
        gecis_reklami();
    }
    public void anasayfaya_don()
    {       
        //bannerView.Destroy();
        SceneManager.LoadScene(0);
    }
}
