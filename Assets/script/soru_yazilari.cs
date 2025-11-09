using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class soru_yazilari : MonoBehaviour
{
    public static Text soru_yazisi;
    public static Text a_sikki;
    public static Text b_sikki;
    public static Text c_sikki;
    public static Text d_sikki;
    public static Text e_sikki;
    
    public static string soru_yazisi_1_1 = "Eylül 2021' de 50 yýl sonra faaliyete geçen La Palma Adasý' da bulunan Cumbre Vieja Yanardaðý hangi ülkededir ?";
    public static string a_sikki_1_1 = "Endonezya";
    public static string b_sikki_1_1 = "Ýzlanda";
    public static string c_sikki_1_1 = "Ýspanya";
    public static string d_sikki_1_1 = "Norveç";
    public static string e_sikki_1_1 = "Meksika";

    public static string soru_yazisi_1_2 = "Simyacý kitabýyla tanýnan Paulo Coelho' nun 2020 Tokyo Olimpiyatlarýnda altýn madalya kazanan Milli Okçumuz Mete Gazoz' a adadýðý, eylül 2021' de çýkan yeni kitabýnýn adý nedir ?";
    public static string a_sikki_1_2 = "Okçuluðun Ýlkeleri";
    public static string b_sikki_1_2 = "Okçuluk Sanatý";
    public static string c_sikki_1_2 = "Okçuluða Dair";
    public static string d_sikki_1_2 = "Okçu' nun El Kitabý";
    public static string e_sikki_1_2 = "Okçu' nun Yolu";


    public static string soru_yazisi_1_3 = "Eylül 2021' de Kripto Para birimi BitCoin' i resmi para birimi olarak kabul eden ilk ülke hangisidir ?";
    public static string a_sikki_1_3 = "Haiti";
    public static string b_sikki_1_3 = "Honduras";
    public static string c_sikki_1_3 = "Belarus";
    public static string d_sikki_1_3 = "El Salvador";
    public static string e_sikki_1_3 = "Barbados";


    public static string soru_yazisi_1_4 = "1945 yýlýnda ABD tarafýndan Nagasaki ve Hirosima' ya atýlan atom bombalarýnýn sýrasýyla isimleri hangileridir ?";
    public static string a_sikki_1_4 = "FIRST DAY, BIG BANG";
    public static string b_sikki_1_4 = "YOUNG DAY, VERY GOOD";
    public static string c_sikki_1_4 = "ACTION TIME, LITTLE DARK";
    public static string d_sikki_1_4 = "FAT MAN, LITTLE BOY";
    public static string e_sikki_1_4 = "OLD MAN, MUCH BOY";

    public static string soru_yazisi_1_5 = "Türkiye' nin ilk kadýn öðretmeni kimdir ?";
    public static string a_sikki_1_5 = "FATMA REFET ANGIN";
    public static string b_sikki_1_5 = "SABÝHA BENGÜTAÞ";
    public static string c_sikki_1_5 = "SELMA FERACELÝ";
    public static string d_sikki_1_5 = "TÜRKKAN AKYOL";
    public static string e_sikki_1_5 = "GÜL ESÝN";


    public static string soru_yazisi_1_6 = "Ejder meyvesi olarakta bilinen, Türkiye' nin tescillenen ilk tropikal meyvesi hangisidir ?";
    public static string a_sikki_1_6 = "KETEMBÝLLA";
    public static string b_sikki_1_6 = "MANGO";
    public static string c_sikki_1_6 = "PÝTAYA";
    public static string d_sikki_1_6 = "ANANAS";
    public static string e_sikki_1_6 = "RAMBUTAN";


    public static string soru_yazisi_2_1 = "Birleþmiþ Milletler Genel Kurulu' nda 2022 yýlý ne yýlý ilan edilmiþtir ?";
    public static string a_sikki_2_1 = "Balýkçýlýk ve Su Ürünleri Yýlý";
    public static string b_sikki_2_1 = "Periyodik Tablo Yýlý";
    public static string c_sikki_2_1 = "Uluslararasý Salgýnla Mücadele Yýlý";
    public static string d_sikki_2_1 = "Okyanus Bilimleri Yýlý";
    public static string e_sikki_2_1 = "Meyve ve Sebze Yýlý";


    public static string soru_yazisi_2_2 = "Eylül 2021' de Þanghay Ýþbirliði Örgütü' ne üye olan ülke hangisidir ?";
    public static string a_sikki_2_2 = "Hindistan";
    public static string b_sikki_2_2 = "Pakistan";
    public static string c_sikki_2_2 = "Irak";
    public static string d_sikki_2_2 = "Ýran";
    public static string e_sikki_2_2 = "Türkiye";

    public static string soru_yazisi_2_3 = "Kasým 2021' de Oxford ingilizce sözlüðü tarafýndan 2021 yýlýnýn kelimesi seçilen kelime hangisidir ?";
    public static string a_sikki_2_3 = "Salgýn";
    public static string b_sikki_2_3 = "Pandemi";
    public static string c_sikki_2_3 = "Epidemi";
    public static string d_sikki_2_3 = "Virüs";
    public static string e_sikki_2_3 = "Aþý";

    public static string soru_yazisi_2_4 = "Dünyada toplu taþýma araçlarinin ücretsiz olduðu tek ülke hangisidir?";
    public static string a_sikki_2_4 = "Malta";
    public static string b_sikki_2_4 = "Lüksemburg";
    public static string c_sikki_2_4 = "Andorra";
    public static string d_sikki_2_4 = "Yeni Zelanda";
    public static string e_sikki_2_4 = "San Marino";

    public static string soru_yazisi_2_5 = "Ýlk dünya haritasýný çizen, Kitab-i Bahriye isimli eseriyle bilinen Türk Denizci kimdir?";
    public static string a_sikki_2_5 = "Turgut Reis";
    public static string b_sikki_2_5 = "Salih Reis";
    public static string c_sikki_2_5 = "Piri Reis";
    public static string d_sikki_2_5 = "Murat Reis";
    public static string e_sikki_2_5 = "Kýlýç Ali Reis";

    public static string soru_yazisi_2_6 = "Türk Lirasý'ndan altý sýfýr hangi yýl atýlmýþtýr?";
    public static string a_sikki_2_6 = "2004";
    public static string b_sikki_2_6 = "2005";
    public static string c_sikki_2_6 = "2006";
    public static string d_sikki_2_6 = "2007";
    public static string e_sikki_2_6 = "2008";


    public static string soru_yazisi_3_1 = "Ekim 2021' de E-Devlet' te hizmete sunulan yeni uuygulamanýn adý nedir ?";
    public static string a_sikki_3_1 = "Vergi Borcu Sorgulama";
    public static string b_sikki_3_1 = "Genel Saðlýk Sigortasý";
    public static string c_sikki_3_1 = "Ýþsizlik Ödeneði";
    public static string d_sikki_3_1 = "Çalýþma Hayatým";
    public static string e_sikki_3_1 = "Alt-Üst Soy Aðacý";

    public static string soru_yazisi_3_2 = "Ankara' nýn Nallýhan ilçesinde bulunan ve 2021' de milli park ilan edilen yer neresidir ?";
    public static string a_sikki_3_2 = "Sarýçalý Daðý Milli Parký";
    public static string b_sikki_3_2 = "Spil Daðý Milli Parký";
    public static string c_sikki_3_2 = "Kýzýldaðý Milli Parký";
    public static string d_sikki_3_2 = "Soðuksu Milli Parký";
    public static string e_sikki_3_2 = "Kovada Gölü Milli Parký";

    public static string soru_yazisi_3_3 = "Azerbaycan' ýn iþgalden kurtardýðý topraklarda inþa ettiði ilk havalimaný olan ve ekim 2021' de açýlýþý yapýlan havalimanýnýn adý nedir ?";
    public static string a_sikki_3_3 = "Gazali";
    public static string b_sikki_3_3 = "Fuzuli";
    public static string c_sikki_3_3 = "Baki";
    public static string d_sikki_3_3 = "Firdevsi";
    public static string e_sikki_3_3 = "Farabi";

    public static string soru_yazisi_3_4 = "\"ÇIÐLIK\" ve \"KAYGI\" tablolarýnýn sahibi ressam kimdir ?";
    public static string a_sikki_3_4 = "Leonardo Da Vinci";
    public static string b_sikki_3_4 = "Salvador Dali";
    public static string c_sikki_3_4 = "Pablo Picasso";
    public static string d_sikki_3_4 = "Vincent Van Gogh";
    public static string e_sikki_3_4 = "Edvard Munch";

    public static string soru_yazisi_3_5 = "Türkiye'nin ilk metro ihracat hangi ülkeye yapýlmýþtýr?";
    public static string a_sikki_3_5 = "Hindistan";
    public static string b_sikki_3_5 = "Çin";
    public static string c_sikki_3_5 = "Pakistan";
    public static string d_sikki_3_5 = "Tayland";
    public static string e_sikki_3_5 = "Katar";

    public static string soru_yazisi_3_6 = "Dünyanýn en fazla sýnýr komþusu olan ülkesi hangisidir?";
    public static string a_sikki_3_6 = "Rusya";
    public static string b_sikki_3_6 = "Çin";
    public static string c_sikki_3_6 = "Abd";
    public static string d_sikki_3_6 = "Ýran";
    public static string e_sikki_3_6 = "Brezilya";

    public static string soru_yazisi_4_1 = "2022 Ampute Futbol Dünya Þampiyonasý hangi ükede düzenlenecektir ?";
    public static string a_sikki_4_1 = "Fransa";
    public static string b_sikki_4_1 = "Almanya";
    public static string c_sikki_4_1 = "Katar";
    public static string d_sikki_4_1 = "Arjantin";
    public static string e_sikki_4_1 = "Türkiye";

    public static string soru_yazisi_4_2 = "Ýslami Eðitim, Bilim ve Kültür Organizasyonunun (ISESCO) 2022 Ýslam Dünyasý kültür baþkenti ilan ettiði þehir hangisidir ?";
    public static string a_sikki_4_2 = "Kahire";
    public static string b_sikki_4_2 = "Buhara";
    public static string c_sikki_4_2 = "Semerkant";
    public static string d_sikki_4_2 = "Rabat";
    public static string e_sikki_4_2 = "Cakarta";

    public static string soru_yazisi_4_3 = "Ekim 2021' de ABD' nin kuruluþ sembollerinin yer aldýðý rozet bulunan Zerzevan Kalesi hangi ilimizdedir ?";
    public static string a_sikki_4_3 = "Bitlis";
    public static string b_sikki_4_3 = "Diyarbakýr";
    public static string c_sikki_4_3 = "Mardin";
    public static string d_sikki_4_3 = "Siirt";
    public static string e_sikki_4_3 = "Batman";

    public static string soru_yazisi_4_4 = "Cebir'in kurucusu sayýlan,\"X\" bilinmeyenini ve \"O\"rakamýný kullanan ilk bilim insaný kimdir ?";
    public static string a_sikki_4_4 = "Farabi";
    public static string b_sikki_4_4 = "Ýbni Sina";
    public static string c_sikki_4_4 = "El-Cezeri";
    public static string d_sikki_4_4 = "Harezmi";
    public static string e_sikki_4_4 = "Ali Kuþçu";

    public static string soru_yazisi_4_5 = "Türkiye'nin ilk safari parký hangi ilimizdedir ?";
    public static string a_sikki_4_5 = "Ýstanbul";
    public static string b_sikki_4_5 = "Ankara";
    public static string c_sikki_4_5 = "Gaziantep";
    public static string d_sikki_4_5 = "Hatay";
    public static string e_sikki_4_5 = "Ýzmir";

    public static string soru_yazisi_4_6 = "Dünyanin ilk yapay zekalý spikeri hangi ülkede haber bültenini sunmuþtur ?";
    public static string a_sikki_4_6 = "Güney Kore";
    public static string b_sikki_4_6 = "Çin";
    public static string c_sikki_4_6 = "Rusya";
    public static string d_sikki_4_6 = "Japonya";
    public static string e_sikki_4_6 = "ABD";


    public static string soru_yazisi_5_1 = "Ekim 2021' de dünyanýn en prestijli fotoðraf yarýþmalarýndan biri olan Sienna Photo Awards'ta \"HAYATIN ZORLUÐU\"adlý fotoðrafýyla \"2021 Yýlýn Fotoðrafý\" ödülünü kazanan kiþi kimdir?";
    public static string a_sikki_5_1 = "Ýzzet Keribar";
    public static string b_sikki_5_1 = "Fikret Otyam";
    public static string c_sikki_5_1 = "Ebru Ceylan";
    public static string d_sikki_5_1 = "Mehmet Aslan";
    public static string e_sikki_5_1 = "Coþkun Aral";

    public static string soru_yazisi_5_2 = "Ekim 2021 'de Formula 1 Türkiye Grand Prix'ini kazanan Mercedes pilotu kimdir?";
    public static string a_sikki_5_2 = "Sebastian Vettel";
    public static string b_sikki_5_2 = "Lewis Hamilton";
    public static string c_sikki_5_2 = "Valtteri Bottas ";
    public static string d_sikki_5_2 = "Ayrton Senna";
    public static string e_sikki_5_2 = "Kimi Raikkonen";

    public static string soru_yazisi_5_3 = "Prenses Lady Diana'yý konu edinen, Kasým 2021 'de Türkiye'de vizyona giren filmin adý nedir?";
    public static string a_sikki_5_3 = "Great princess";
    public static string b_sikki_5_3 = "Blonde Leader";
    public static string c_sikki_5_3 = "Queen";
    public static string d_sikki_5_3 = "My Life";
    public static string e_sikki_5_3 = "Spencer";

    public static string soru_yazisi_5_4 = "Ýlk Türkçe Deneysel Týp Eseri olan \"Mücerrebname\" kitabý kime aittir?";
    public static string a_sikki_5_4 = "Þeyh Hamdullah";
    public static string b_sikki_5_4 = "Sabuncuoðlu Þerefettin";
    public static string c_sikki_5_4 = "Ýbni Sina";
    public static string d_sikki_5_4 = "Kýrýmlý Aziz Bey";
    public static string e_sikki_5_4 = "Gazi Yaþargil";

    public static string soru_yazisi_5_5 = "Ara Güler tarafindan bulunan, 1987 yýlýnda UNESCO Dünya Kültür Mirasý Listesine alýnan \"Afrodisias Antik Kenti\"hangi ilimizdedir?";
    public static string a_sikki_5_5 = "Manisa";
    public static string b_sikki_5_5 = "Antalya";
    public static string c_sikki_5_5 = "Ýzmir";
    public static string d_sikki_5_5 = "Burdur";
    public static string e_sikki_5_5 = "Aydýn";

    public static string soru_yazisi_5_6 = "KapaIý yer korkusu olarak bilinen fobinin adý nedir?";
    public static string a_sikki_5_6 = "Akrofobi";
    public static string b_sikki_5_6 = "Klostrofobi";
    public static string c_sikki_5_6 = "Hidrofobi";
    public static string d_sikki_5_6 = "Endofobi";
    public static string e_sikki_5_6 = "Agorafobi";

    public static string soru_yazisi_6_1 = "2021 NOBEL Edebiyat ödülünü kazanan yazar hangisidir?";
    public static string a_sikki_6_1 = "Louise Glück";
    public static string b_sikki_6_1 = "Peter Handke";
    public static string c_sikki_6_1 = "Abdulrazak Gurnah";
    public static string d_sikki_6_1 = "Maria Ressa";
    public static string e_sikki_6_1 = "Giorgio Parisi";

    public static string soru_yazisi_6_2 = "2021’de Gastronomi alanýnda UNESCO Yaratýcý Þehirler Ulusal Listesine giren ilimiz hangisidir?";
    public static string a_sikki_6_2 = "Gaziantep";
    public static string b_sikki_6_2 = "Hatay";
    public static string c_sikki_6_2 = "Þanlýurfa";
    public static string d_sikki_6_2 = "Konya";
    public static string e_sikki_6_2 = "Kayseri";

    public static string soru_yazisi_6_3 = "TÜRKSOY tarafýndan 2022 Türk Dünyasý Kültür Baþkenti seçilen ilimiz hangisidir?";
    public static string a_sikki_6_3 = "Ankara";
    public static string b_sikki_6_3 = "Ýstanbul";
    public static string c_sikki_6_3 = "Konya";
    public static string d_sikki_6_3 = "Ýzmir";
    public static string e_sikki_6_3 = "Bursa";

    public static string soru_yazisi_6_4 = "Dünyanýn yeni yedi harikasýndan biri olan “Kurtarýcý Ýsa Heykeli “ hangi ülkededir?";
    public static string a_sikki_6_4 = "Arjantin";
    public static string b_sikki_6_4 = "Brezilya";
    public static string c_sikki_6_4 = "Þili";
    public static string d_sikki_6_4 = "Meksika";
    public static string e_sikki_6_4 = "ABD";

    public static string soru_yazisi_6_5 = "Yörüngesinde keþfedilen 20 yeni uydu ile en çok uydusu bulunan gezegen hangisi olmuþtur?";
    public static string a_sikki_6_5 = "Satürn";
    public static string b_sikki_6_5 = "Uranüs";
    public static string c_sikki_6_5 = "Jüpiter";
    public static string d_sikki_6_5 = "Neptün";
    public static string e_sikki_6_5 = "Mars";

    public static string soru_yazisi_6_6 = "Türkiye’nin ilk ve tek jeopark alaný hangi ilimizdedir?";
    public static string a_sikki_6_6 = "Afyon";
    public static string b_sikki_6_6 = "Aydýn";
    public static string c_sikki_6_6 = "Isparta";
    public static string d_sikki_6_6 = "Burdur";
    public static string e_sikki_6_6 = "Manisa";

    public static string soru_yazisi_7_1 = "2021 CEV Avrupa Þampiyonasý’nda ‘En Ýyi Orta Oyuncu’ olarak rüya takýmýna seçilen Milli sporcumuz kimdir?";
    public static string a_sikki_7_1 = "Hande Baladýn";
    public static string b_sikki_7_1 = "Eda Erdem Dündar";
    public static string c_sikki_7_1 = "Ebrar Karakurt";
    public static string d_sikki_7_1 = "Cansu Özbay";
    public static string e_sikki_7_1 = "Yasemin Adar";

    public static string soru_yazisi_7_2 = "2022 Avrupa Birliði Dönem Baþkanlýðý’ný yürütecek ülkeler hangileridir?";
    public static string a_sikki_7_2 = "Fransa/Çekya";
    public static string b_sikki_7_2 = "Ýsveç/Ýspanya";
    public static string c_sikki_7_2 = "Ýtalya /Almanya";
    public static string d_sikki_7_2 = "Polonya/Danimarka";
    public static string e_sikki_7_2 = "Belçika/Macaristan";

    public static string soru_yazisi_7_3 = "2021’de ‘Yeni Türkevi Binasý’ açýlan ABD þehri hangisidir?";
    public static string a_sikki_7_3 = "Newyork";
    public static string b_sikki_7_3 = "Washington";
    public static string c_sikki_7_3 = "Los Angeles";
    public static string d_sikki_7_3 = "Boston";
    public static string e_sikki_7_3 = "Atlanta";

    public static string soru_yazisi_7_4 = "Osmancýk, Küçük Aða, Gençliðim Eyvah eserlerinin sahibi yazar kimdir?";
    public static string a_sikki_7_4 = "Turgut Özakman";
    public static string b_sikki_7_4 = "Oðuz Atay";
    public static string c_sikki_7_4 = "Kemal Tahir";
    public static string d_sikki_7_4 = "Tarýk Buðra";
    public static string e_sikki_7_4 = "Cengiz Aytmatov";

    public static string soru_yazisi_7_5 = "Dede Korkut Þenlikleri hangi ilimizde yapýlmaktadýr?";
    public static string a_sikki_7_5 = "Artvin";
    public static string b_sikki_7_5 = "Bayburt";
    public static string c_sikki_7_5 = "Gümüþhane";
    public static string d_sikki_7_5 = "Konya";
    public static string e_sikki_7_5 = "Erzurum";

    public static string soru_yazisi_7_6 = "Süt Döken Kadýn, Ýnci Küpeli Kýz tablolarýnýn sahibi kimdir?";
    public static string a_sikki_7_6 = "Pablo Picasso";
    public static string b_sikki_7_6 = "Vincent Van Gogh";
    public static string c_sikki_7_6 = "Salvador Dali";
    public static string d_sikki_7_6 = "Leonardo Da Vinci";
    public static string e_sikki_7_6 = "Johannes Vermeer";

    public static string soru_yazisi_8_1 = "Kasým 2021’de Türkiye’nin UNESCO Daimi Temsilciliði’ne atanan kiþi kimdir?";
    public static string a_sikki_8_1 = "Keziban Kodaz";
    public static string b_sikki_8_1 = "Betül Kaçar";
    public static string c_sikki_8_1 = "Saadet Yüksel";
    public static string d_sikki_8_1 = "Gülnur Aybet";
    public static string e_sikki_8_1 = "Derya Karadeniz";

    public static string soru_yazisi_8_2 = "2021’de NASA tarafýndan Jüpiter’e yollanan Lucy uzay aracýnda,Orhan Pamuk’un hangi kitabýndan alýntýlar yer almaktadýr?";
    public static string a_sikki_8_2 = "Benim Adým Kýrmýzý";
    public static string b_sikki_8_2 = "Kara Kitap";
    public static string c_sikki_8_2 = "Masumiyet Müzesi";
    public static string d_sikki_8_2 = "Veba Geceleri";
    public static string e_sikki_8_2 = "Kýrmýzý Saçlý Kadýn";

    public static string soru_yazisi_8_3 = "Dünyada ilk olma özelliði taþýyan “Savaþ Atlarý Müzesi” 2021 yýlýnda hangi ilimizde açýlmýþtýr?";
    public static string a_sikki_8_3 = "Bursa";
    public static string b_sikki_8_3 = "Ankara";
    public static string c_sikki_8_3 = "Yozgat";
    public static string d_sikki_8_3 = "Konya";
    public static string e_sikki_8_3 = "Sivas";

    public static string soru_yazisi_8_4 = "Dünyanýn yeni yedi harikasýndan biri olan Machu Picchu Antik Kenti hangi ülkededir?";
    public static string a_sikki_8_4 = "Bolivya";
    public static string b_sikki_8_4 = "Meksika";
    public static string c_sikki_8_4 = "Þili";
    public static string d_sikki_8_4 = "Brezilya";
    public static string e_sikki_8_4 = "Peru";

    public static string soru_yazisi_8_5 = "Milli Mücadeleyi anlatan “Zeybekler Tablosu” ve “Türk Topçularý Tablosu” kimin eseridir?";
    public static string a_sikki_8_5 = "Hikmet Onat";
    public static string b_sikki_8_5 = "Ýbrahim Çallý";
    public static string c_sikki_8_5 = "Ali Sami Boyar";
    public static string d_sikki_8_5 = "Sami Yetik";
    public static string e_sikki_8_5 = "Halil Dikmen";

    public static string soru_yazisi_8_6 = "Bir ulusal paranýn deðerinin düþürülerek,diðer ülkelerin ulusal paralarý karþýsýnda deðerinin kaybettirilmesine ne denir?";
    public static string a_sikki_8_6 = "Devalüasyon";
    public static string b_sikki_8_6 = "Deflasyon";
    public static string c_sikki_8_6 = "Arbitraj";
    public static string d_sikki_8_6 = "Enflasyon";
    public static string e_sikki_8_6 = "Revalüasyon";

    public static void yazdir()
    {
        if (PlayerPrefs.GetInt("deneme")==1)
        {
            if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
            {
                soru_yazisi.text = soru_yazisi_1_1;
                a_sikki.text = a_sikki_1_1;
                b_sikki.text = b_sikki_1_1;
                c_sikki.text = c_sikki_1_1;
                d_sikki.text = d_sikki_1_1;
                e_sikki.text = e_sikki_1_1;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
            {
                soru_yazisi.text = soru_yazisi_1_2;
                a_sikki.text = a_sikki_1_2;
                b_sikki.text = b_sikki_1_2;
                c_sikki.text = c_sikki_1_2;
                d_sikki.text = d_sikki_1_2;
                e_sikki.text = e_sikki_1_2;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
            {
                soru_yazisi.text = soru_yazisi_1_3;
                a_sikki.text = a_sikki_1_3;
                b_sikki.text = b_sikki_1_3;
                c_sikki.text = c_sikki_1_3;
                d_sikki.text = d_sikki_1_3;
                e_sikki.text = e_sikki_1_3;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
            {
                soru_yazisi.text = soru_yazisi_1_4;
                a_sikki.text = a_sikki_1_4;
                b_sikki.text = b_sikki_1_4;
                c_sikki.text = c_sikki_1_4;
                d_sikki.text = d_sikki_1_4;
                e_sikki.text = e_sikki_1_4;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
            {
                soru_yazisi.text = soru_yazisi_1_5;
                a_sikki.text = a_sikki_1_5;
                b_sikki.text = b_sikki_1_5;
                c_sikki.text = c_sikki_1_5;
                d_sikki.text = d_sikki_1_5;
                e_sikki.text = e_sikki_1_5;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
            {
                soru_yazisi.text = soru_yazisi_1_6;
                a_sikki.text = a_sikki_1_6;
                b_sikki.text = b_sikki_1_6;
                c_sikki.text = c_sikki_1_6;
                d_sikki.text = d_sikki_1_6;
                e_sikki.text = e_sikki_1_6;
            }
        }
        else if ( PlayerPrefs.GetInt("deneme") == 2)
        {
            if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
            {
                soru_yazisi.text = soru_yazisi_2_1;
                a_sikki.text = a_sikki_2_1;
                b_sikki.text = b_sikki_2_1;
                c_sikki.text = c_sikki_2_1;
                d_sikki.text = d_sikki_2_1;
                e_sikki.text = e_sikki_2_1;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
            {
                soru_yazisi.text = soru_yazisi_2_2;
                a_sikki.text = a_sikki_2_2;
                b_sikki.text = b_sikki_2_2;
                c_sikki.text = c_sikki_2_2;
                d_sikki.text = d_sikki_2_2;
                e_sikki.text = e_sikki_2_2;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
            {
                soru_yazisi.text = soru_yazisi_2_3;
                a_sikki.text = a_sikki_2_3;
                b_sikki.text = b_sikki_2_3;
                c_sikki.text = c_sikki_2_3;
                d_sikki.text = d_sikki_2_3;
                e_sikki.text = e_sikki_2_3;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
            {
                soru_yazisi.text = soru_yazisi_2_4;
                a_sikki.text = a_sikki_2_4;
                b_sikki.text = b_sikki_2_4;
                c_sikki.text = c_sikki_2_4;
                d_sikki.text = d_sikki_2_4;
                e_sikki.text = e_sikki_2_4;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
            {
                soru_yazisi.text = soru_yazisi_2_5;
                a_sikki.text = a_sikki_2_5;
                b_sikki.text = b_sikki_2_5;
                c_sikki.text = c_sikki_2_5;
                d_sikki.text = d_sikki_2_5;
                e_sikki.text = e_sikki_2_5;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
            {
                soru_yazisi.text = soru_yazisi_2_6;
                a_sikki.text = a_sikki_2_6;
                b_sikki.text = b_sikki_2_6;
                c_sikki.text = c_sikki_2_6;
                d_sikki.text = d_sikki_2_6;
                e_sikki.text = e_sikki_2_6;
            }
        }
        else if ( PlayerPrefs.GetInt("deneme") == 3)
        {
            if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
            {
                soru_yazisi.text = soru_yazisi_3_1;
                a_sikki.text = a_sikki_3_1;
                b_sikki.text = b_sikki_3_1;
                c_sikki.text = c_sikki_3_1;
                d_sikki.text = d_sikki_3_1;
                e_sikki.text = e_sikki_3_1;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
            {
                soru_yazisi.text = soru_yazisi_3_2;
                a_sikki.text = a_sikki_3_2;
                b_sikki.text = b_sikki_3_2;
                c_sikki.text = c_sikki_3_2;
                d_sikki.text = d_sikki_3_2;
                e_sikki.text = e_sikki_3_2;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
            {
                soru_yazisi.text = soru_yazisi_3_3;
                a_sikki.text = a_sikki_3_3;
                b_sikki.text = b_sikki_3_3;
                c_sikki.text = c_sikki_3_3;
                d_sikki.text = d_sikki_3_3;
                e_sikki.text = e_sikki_3_3;
                Debug.Log("Tarkan");
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
            {
                soru_yazisi.text = soru_yazisi_3_4;
                a_sikki.text = a_sikki_3_4;
                b_sikki.text = b_sikki_3_4;
                c_sikki.text = c_sikki_3_4;
                d_sikki.text = d_sikki_3_4;
                e_sikki.text = e_sikki_3_4;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
            {
                soru_yazisi.text = soru_yazisi_3_5;
                a_sikki.text = a_sikki_3_5;
                b_sikki.text = b_sikki_3_5;
                c_sikki.text = c_sikki_3_5;
                d_sikki.text = d_sikki_3_5;
                e_sikki.text = e_sikki_3_5;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
            {
                soru_yazisi.text = soru_yazisi_3_6;
                a_sikki.text = a_sikki_3_6;
                b_sikki.text = b_sikki_3_6;
                c_sikki.text = c_sikki_3_6;
                d_sikki.text = d_sikki_3_6;
                e_sikki.text = e_sikki_3_6;
            }
        }
        else if ( PlayerPrefs.GetInt("deneme") == 4)
        {
            if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
            {
                soru_yazisi.text = soru_yazisi_4_1;
                a_sikki.text = a_sikki_4_1;
                b_sikki.text = b_sikki_4_1;
                c_sikki.text = c_sikki_4_1;
                d_sikki.text = d_sikki_4_1;
                e_sikki.text = e_sikki_4_1;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
            {
                soru_yazisi.text = soru_yazisi_4_2;
                a_sikki.text = a_sikki_4_2;
                b_sikki.text = b_sikki_4_2;
                c_sikki.text = c_sikki_4_2;
                d_sikki.text = d_sikki_4_2;
                e_sikki.text = e_sikki_4_2;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
            {
                soru_yazisi.text = soru_yazisi_4_3;
                a_sikki.text = a_sikki_4_3;
                b_sikki.text = b_sikki_4_3;
                c_sikki.text = c_sikki_4_3;
                d_sikki.text = d_sikki_4_3;
                e_sikki.text = e_sikki_4_3;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
            {
                soru_yazisi.text = soru_yazisi_4_4;
                a_sikki.text = a_sikki_4_4;
                b_sikki.text = b_sikki_4_4;
                c_sikki.text = c_sikki_4_4;
                d_sikki.text = d_sikki_4_4;
                e_sikki.text = e_sikki_4_4;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
            {
                soru_yazisi.text = soru_yazisi_4_5;
                a_sikki.text = a_sikki_4_5;
                b_sikki.text = b_sikki_4_5;
                c_sikki.text = c_sikki_4_5;
                d_sikki.text = d_sikki_4_5;
                e_sikki.text = e_sikki_4_5;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
            {
                soru_yazisi.text = soru_yazisi_4_6;
                a_sikki.text = a_sikki_4_6;
                b_sikki.text = b_sikki_4_6;
                c_sikki.text = c_sikki_4_6;
                d_sikki.text = d_sikki_4_6;
                e_sikki.text = e_sikki_4_6;
            }
        }
        else if ( PlayerPrefs.GetInt("deneme") == 5)
        {
            if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
            {
                soru_yazisi.text = soru_yazisi_5_1;
                a_sikki.text = a_sikki_5_1;
                b_sikki.text = b_sikki_5_1;
                c_sikki.text = c_sikki_5_1;
                d_sikki.text = d_sikki_5_1;
                e_sikki.text = e_sikki_5_1;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
            {
                soru_yazisi.text = soru_yazisi_5_2;
                a_sikki.text = a_sikki_5_2;
                b_sikki.text = b_sikki_5_2;
                c_sikki.text = c_sikki_5_2;
                d_sikki.text = d_sikki_5_2;
                e_sikki.text = e_sikki_5_2;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
            {
                soru_yazisi.text = soru_yazisi_5_3;
                a_sikki.text = a_sikki_5_3;
                b_sikki.text = b_sikki_5_3;
                c_sikki.text = c_sikki_5_3;
                d_sikki.text = d_sikki_5_3;
                e_sikki.text = e_sikki_5_3;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
            {
                soru_yazisi.text = soru_yazisi_5_4;
                a_sikki.text = a_sikki_5_4;
                b_sikki.text = b_sikki_5_4;
                c_sikki.text = c_sikki_5_4;
                d_sikki.text = d_sikki_5_4;
                e_sikki.text = e_sikki_5_4;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
            {
                soru_yazisi.text = soru_yazisi_5_5;
                a_sikki.text = a_sikki_5_5;
                b_sikki.text = b_sikki_5_5;
                c_sikki.text = c_sikki_5_5;
                d_sikki.text = d_sikki_5_5;
                e_sikki.text = e_sikki_5_5;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
            {
                soru_yazisi.text = soru_yazisi_5_6;
                a_sikki.text = a_sikki_5_6;
                b_sikki.text = b_sikki_5_6;
                c_sikki.text = c_sikki_5_6;
                d_sikki.text = d_sikki_5_6;
                e_sikki.text = e_sikki_5_6;
            }
        }
        else if ( PlayerPrefs.GetInt("deneme") == 6)
        {
            if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
            {
                soru_yazisi.text = soru_yazisi_6_1;
                a_sikki.text = a_sikki_6_1;
                b_sikki.text = b_sikki_6_1;
                c_sikki.text = c_sikki_6_1;
                d_sikki.text = d_sikki_6_1;
                e_sikki.text = e_sikki_6_1;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
            {
                soru_yazisi.text = soru_yazisi_6_2;
                a_sikki.text = a_sikki_6_2;
                b_sikki.text = b_sikki_6_2;
                c_sikki.text = c_sikki_6_2;
                d_sikki.text = d_sikki_6_2;
                e_sikki.text = e_sikki_6_2;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
            {
                soru_yazisi.text = soru_yazisi_6_3;
                a_sikki.text = a_sikki_6_3;
                b_sikki.text = b_sikki_6_3;
                c_sikki.text = c_sikki_6_3;
                d_sikki.text = d_sikki_6_3;
                e_sikki.text = e_sikki_6_3;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
            {
                soru_yazisi.text = soru_yazisi_6_4;
                a_sikki.text = a_sikki_6_4;
                b_sikki.text = b_sikki_6_4;
                c_sikki.text = c_sikki_6_4;
                d_sikki.text = d_sikki_6_4;
                e_sikki.text = e_sikki_6_4;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
            {
                soru_yazisi.text = soru_yazisi_6_5;
                a_sikki.text = a_sikki_6_5;
                b_sikki.text = b_sikki_6_5;
                c_sikki.text = c_sikki_6_5;
                d_sikki.text = d_sikki_6_5;
                e_sikki.text = e_sikki_6_5;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
            {
                soru_yazisi.text = soru_yazisi_6_6;
                a_sikki.text = a_sikki_6_6;
                b_sikki.text = b_sikki_6_6;
                c_sikki.text = c_sikki_6_6;
                d_sikki.text = d_sikki_6_6;
                e_sikki.text = e_sikki_6_6;
            }
        }
        else if (PlayerPrefs.GetInt("deneme") == 7)
        {
            if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
            {
                soru_yazisi.text = soru_yazisi_7_1;
                a_sikki.text = a_sikki_7_1;
                b_sikki.text = b_sikki_7_1;
                c_sikki.text = c_sikki_7_1;
                d_sikki.text = d_sikki_7_1;
                e_sikki.text = e_sikki_7_1;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
            {
                soru_yazisi.text = soru_yazisi_7_2;
                a_sikki.text = a_sikki_7_2;
                b_sikki.text = b_sikki_7_2;
                c_sikki.text = c_sikki_7_2;
                d_sikki.text = d_sikki_7_2;
                e_sikki.text = e_sikki_7_2;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
            {
                soru_yazisi.text = soru_yazisi_7_3;
                a_sikki.text = a_sikki_7_3;
                b_sikki.text = b_sikki_7_3;
                c_sikki.text = c_sikki_7_3;
                d_sikki.text = d_sikki_7_3;
                e_sikki.text = e_sikki_7_3;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
            {
                soru_yazisi.text = soru_yazisi_7_4;
                a_sikki.text = a_sikki_7_4;
                b_sikki.text = b_sikki_7_4;
                c_sikki.text = c_sikki_7_4;
                d_sikki.text = d_sikki_7_4;
                e_sikki.text = e_sikki_7_4;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
            {
                soru_yazisi.text = soru_yazisi_7_5;
                a_sikki.text = a_sikki_7_5;
                b_sikki.text = b_sikki_7_5;
                c_sikki.text = c_sikki_7_5;
                d_sikki.text = d_sikki_7_5;
                e_sikki.text = e_sikki_7_5;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
            {
                soru_yazisi.text = soru_yazisi_7_6;
                a_sikki.text = a_sikki_7_6;
                b_sikki.text = b_sikki_7_6;
                c_sikki.text = c_sikki_7_6;
                d_sikki.text = d_sikki_7_6;
                e_sikki.text = e_sikki_7_6;
            }
        }
        else if (PlayerPrefs.GetInt("deneme") == 8)
        {
            if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 1)
            {
                soru_yazisi.text = soru_yazisi_8_1;
                a_sikki.text = a_sikki_8_1;
                b_sikki.text = b_sikki_8_1;
                c_sikki.text = c_sikki_8_1;
                d_sikki.text = d_sikki_8_1;
                e_sikki.text = e_sikki_8_1;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 2)
            {
                soru_yazisi.text = soru_yazisi_8_2;
                a_sikki.text = a_sikki_8_2;
                b_sikki.text = b_sikki_8_2;
                c_sikki.text = c_sikki_8_2;
                d_sikki.text = d_sikki_8_2;
                e_sikki.text = e_sikki_8_2;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 3)
            {
                soru_yazisi.text = soru_yazisi_8_3;
                a_sikki.text = a_sikki_8_3;
                b_sikki.text = b_sikki_8_3;
                c_sikki.text = c_sikki_8_3;
                d_sikki.text = d_sikki_8_3;
                e_sikki.text = e_sikki_8_3;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 4)
            {
                soru_yazisi.text = soru_yazisi_8_4;
                a_sikki.text = a_sikki_8_4;
                b_sikki.text = b_sikki_8_4;
                c_sikki.text = c_sikki_8_4;
                d_sikki.text = d_sikki_8_4;
                e_sikki.text = e_sikki_8_4;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 5)
            {
                soru_yazisi.text = soru_yazisi_8_5;
                a_sikki.text = a_sikki_8_5;
                b_sikki.text = b_sikki_8_5;
                c_sikki.text = c_sikki_8_5;
                d_sikki.text = d_sikki_8_5;
                e_sikki.text = e_sikki_8_5;
            }
            else if (PlayerPrefs.GetInt("soru_numarasi_yeni") == 6)
            {
                soru_yazisi.text = soru_yazisi_8_6;
                a_sikki.text = a_sikki_8_6;
                b_sikki.text = b_sikki_8_6;
                c_sikki.text = c_sikki_8_6;
                d_sikki.text = d_sikki_8_6;
                e_sikki.text = e_sikki_8_6;
            }
        }
    }
    

    
    
}
