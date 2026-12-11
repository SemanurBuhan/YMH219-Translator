# Sözlük ve Çeviri 🌍

Nesne Tabanlı Programlama dersi için yaptığım, internetteki bir çeviri servisine (API) bağlanarak yazılan metni başka bir dile çeviren Windows Forms uygulaması. Çeviri **HttpClient** ile servise istek atılarak yapılıyor, istek **async/await** ile gönderildiği için çeviri sürerken pencere donmuyor. Servisten gelen **JSON** cevabı `System.Text.Json` ile okunuyor.

Çevirinin yanında İngilizce kelimeler için bir **sözlük** sayfası, yapılan çevirilerin tutulduğu bir **geçmiş** sayfası ve metinleri **sesli okuma** özelliği de var.

## Ekran Görüntüleri

**Çeviri:** Solda yazılan metin, sağda çevirisi ve servisin verdiği eşleşme oranı. Servis aynı cümle için başka çeviriler de bulursa altta öneri olarak gösteriliyor, birine tıklanınca çeviri o oluyor.

<img src="screenshots/01-ceviri.png" width="700">

**Sözlük:** İngilizce bir kelimenin okunuşu, kelime türlerine göre anlamları, örnek cümleleri, eş anlamlıları ve seçilen dildeki çevirisi.

<img src="screenshots/02-sozluk.png" width="700">

**Geçmiş:** Yapılan çeviriler listeleniyor. Aranabiliyor, favorilere eklenebiliyor ve dosyaya kaydedilebiliyor.

<img src="screenshots/03-gecmis.png" width="700">

**İnternet yokken:** Bağlantıyı kapatıp çeviri yapmayı denedim. Uygulama kapanmıyor, ne olduğunu anlatan bir mesaj çıkıyor ve sol altta "Çevrimdışı" yazıyor.

<img src="screenshots/04-baglanti-yok.png" width="700">

## Kullanılan Teknolojiler

- C# ve .NET 10
- Windows Forms
- Visual Studio 2026
- `HttpClient` (web servisine istek atmak için)
- `System.Text.Json` (servisten gelen JSON cevabını okumak için, .NET'in içinde geliyor)
- NuGet paketi:
  - **System.Speech** (10.0.10): metinleri sesli okumak için (`SpeechSynthesizer`)

## Kullanılan API'ler

- **Çeviri: [MyMemory](https://mymemory.translated.net/doc/spec.php)**
  - Ücretsiz ve **anahtarsız** bir servis, o yüzden kodda ya da repoda hiçbir API anahtarı yok.
  - İstek şöyle gidiyor: `https://api.mymemory.translated.net/get?q=Hello&langpair=en|tr`
  - Cevaptaki `responseData.translatedText` çeviri, `matches` listesi de diğer çeviri önerileri.
  - Bu servisi seçtim çünkü kayıt ya da kart bilgisi istemiyor ve 20 dilin hepsini destekliyor.
- **Sözlük: [Free Dictionary API](https://dictionaryapi.dev/)**
  - O da ücretsiz ve anahtarsız. Sadece İngilizce kelimeleri destekliyor.
  - İstek şöyle gidiyor: `https://api.dictionaryapi.dev/api/v2/entries/en/light`

## Nasıl Çalıştırılır?

1. Projeyi klonlayın:
   ```
   git clone https://github.com/SemanurBuhan/YMH219-Translator.git
   ```
2. `CeviriUygulamasi.sln` dosyasını Visual Studio ile açıp **F5** ile çalıştırın. System.Speech paketi ilk derlemede otomatik iner.
3. Çeviri ve sözlük için **internet bağlantısı** gerekiyor. API anahtarı ya da ayar yapmaya gerek yok.
4. Sesli okuma için Windows'ta o dilin konuşma sesinin yüklü olması gerekiyor. Yüklü değilse uygulama nereden ekleneceğini söylüyor (Ayarlar > Zaman ve dil > Konuşma).

Ayarlar, geçmiş ve günlük kullanım bilgisi `%LocalAppData%\CeviriUygulamasi` klasöründe tutuluyor, repoya girmiyor.

## Özellikler

**Çeviri**
- Kaynak ve hedef dil, Windows 11 tarzı bir **dil menüsünden** seçiliyor. Sık kullanılan 6 dil üstte, diğer 14 dil "Diğer diller" altında (toplam 20 dil).
- Altta Türkçe, İngilizce, Almanca gibi diller için **hızlı seçim** butonları var.
- **Çevir** butonu ya da **Ctrl + Enter** ile çeviri yapılıyor. **Yazarken çevir** açıksa yazmayı bırakınca kendiliğinden çeviriyor.
- Çeviri sürerken ince bir ilerleme çubuğu dönüyor, arayüz donmuyor. Yeni bir çeviri başlarsa öncekisi iptal ediliyor.
- En fazla 500 karakter yazılabiliyor, kaç karakter yazıldığı yuvarlak bir göstergede görünüyor.
- Servis bir istekte en fazla 500 bayt kabul ettiği için uzun metinler cümlelerden bölünüp parça parça çevriliyor, sonra birleştiriliyor.
- Servisin bulduğu **diğer çeviri önerileri** eşleşme oranlarıyla gösteriliyor, birine tıklanınca çeviri o oluyor.
- Dilleri **yer değiştirme**, panodan **yapıştırma**, çeviriyi **kopyalama**, **temizleme** ve çeviriyi **favorilere ekleme** butonları var.
- Seçilen diller kaydediliyor, uygulama tekrar açılınca aynı dillerle başlıyor.

**Sözlük**
- İngilizce bir kelime yazıp **Ara**'ya ya da Enter'a basınca kelimenin **okunuşu**, **kelime türüne göre anlamları** (isim, fiil, sıfat...) ve **örnek cümleleri** gösteriliyor.
- Kelimenin seçilen dildeki çevirisi de yanında çıkıyor. Dil bir **ComboBox**'tan seçiliyor.
- **Eş anlamlı** kelimeler buton olarak gösteriliyor, birine tıklanınca o kelime aranıyor.
- Kelime **Dinle** butonuyla sesli okunabiliyor.

**Geçmiş**
- Yapılan her çeviri dili ve saatiyle birlikte geçmişe kaydediliyor. Yazarken çeviride her harf ayrı kayıt olmasın diye aynı metnin devamı tek kayıt olarak tutuluyor.
- Geçmişte **arama** yapılabiliyor, sadece **favoriler** gösterilebiliyor.
- Seçilen kaydın detayı sağda görünüyor. Kayıt çeviri sayfasında açılabiliyor (Enter), sesli okunabiliyor, favorilere eklenebiliyor ya da silinebiliyor (Delete).
- Geçmiş **TXT, CSV ya da JSON** olarak istenen yere kaydedilebiliyor. CSV dosyası Excel'de açılıyor.
- Geçmiş uygulama kapanınca kaybolmuyor, `gecmis.json` dosyasında saklanıyor. En fazla 500 kayıt tutuluyor, dolunca önce favori olmayan en eski kayıt siliniyor.

**Sesli okuma**
- Yazılan metin, çeviri, sözlükteki kelime ve geçmişteki kayıt sesli okunabiliyor.
- Metnin diline uygun Windows sesi kendiliğinden seçiliyor. Okurken buton "durdur"a dönüyor, tekrar basınca okuma duruyor.

**Arayüz**
- Windows 11'e uygun tasarım: sol tarafta simgeli menü, yuvarlak köşeli kartlar, dil kodlu dil butonları, yuvarlak ikon butonları ve açma/kapama anahtarı.
- Pencerenin köşeleri ve başlık çubuğu Windows 11'deki gibi.
- Sol altta internet bağlantısının durumu (Çevrimiçi / Çevrimdışı) ve o gün kaç karakter çevrildiği yazıyor. En altta yapılan işin durumu görünüyor.

**Hata kontrolleri**
- İnternet yoksa, servis 15 saniye içinde cevap vermezse, günlük sınır dolarsa ya da servis hata verirse anlaşılır bir mesaj gösteriliyor ve uygulama kapanmıyor.
- Bağlantı gidip gelince sol alttaki durum kendiliğinden değişiyor.
- Kaynak ve hedef dil aynı seçilemiyor, boş metin çevrilmiyor.
- Sözlükte bulunamayan kelimede "bulunamadı" yazıyor. İngilizce harf dışında bir şey yazılırsa uyarı veriliyor.
- Geçmiş dosyası bozulursa yedeği alınıp boş bir geçmişle devam ediliyor.
- Bilgisayarda o dilin sesi yoksa sesli okuma için nasıl ekleneceği söyleniyor.

## Kodun Yapısı

- **Servisler/**
  - `CeviriServisi`: MyMemory'ye `HttpClient` ile istek atıp çeviriyi getiren sınıf. Uzun metni parçalıyor, zaman aşımını ve hataları burada yakalıyor.
  - `MyMemoryCozucu`: servisten gelen JSON cevabını `JsonDocument` ile okuyup çeviriyi ve önerileri çıkarıyor.
  - `SozlukServisi`, `SozlukCozucu`: sözlük servisine istek atıp gelen JSON'dan anlamları, örnekleri ve eş anlamlıları çıkarıyor.
  - `SesliOkuyucu`: `SpeechSynthesizer` ile metni seçilen dilin sesiyle okuyor.
  - `GecmisDeposu`, `GecmisDosyasi`, `GecmisDisaAktarici`: geçmişi tutuyor, JSON dosyasına kaydediyor ve TXT/CSV/JSON olarak dışa aktarıyor.
  - `DilListesi`: uygulamadaki 20 dil.
  - `MetinParcalayici`: uzun metni 500 baytlık parçalara bölüyor.
  - `KullanimSayaci`, `AyarDeposu`: günlük kullanılan karakteri ve son seçilen dilleri hatırlıyor.
- **Modeller/**
  - `Dil`, `GecmisKaydi`, `CeviriSonucu`, `CeviriOnerisi`, `MetinParcasi`
  - `SozlukSonucu`, `KelimeAnlami`, `KelimeTanimi`
  - `CeviriHatasi`: hatanın türünü (bağlantı yok, zaman aşımı, sınır aşıldı...) taşıyan kendi hata sınıfım.
- **Kontroller/:** Kendi çizdiğim kontroller: `KartPanel`, `ModernButon`, `NavButon`, `IkonButon`, `DilButonu`, `CipButon`, `KarakterHalkasi`, `AramaKutusu`, `GecmisListesi`, `ModernIlerlemeCubugu`, `AnahtarDugmesi`, `IcerikPaneli`.
- **Arayuz/:** `Tema` (renkler ve yazı tipleri), `PencereStili` (Windows 11 başlık çubuğu ve köşeler), `MenuCizici` (dil menüsünün görünüşü).
- **AnaForm:** Sayfalar ve butonların yaptığı işler.

Derste gördüğümüz sınıflar, kapsülleme, kalıtım (kontrolleri `Control`, `Panel`, `Button` ve `ListBox` sınıflarından, hata sınıfını `Exception`'dan türettim), enum, olaylar (event), `IDisposable`, async/await, `CancellationToken` ile iptal ve hata yakalama (try-catch) konularını bu projede kullandım.

## Bilinen Sınırlamalar

- MyMemory anahtarsız kullanımda **günde 5.000 karakter** çeviriyor. Sınır dolunca uygulama bunu söylüyor, ertesi gün tekrar açılıyor. Sol alttaki sayaç bu bilgisayardan yapılan çevirileri sayıyor, servisin kendi sayacıyla birebir aynı olmayabilir.
- MyMemory bir çeviri hafızası olduğu için bazı cümlelerde çeviri birebir doğru çıkmayabiliyor. O yüzden diğer önerileri de gösterdim. Bazen çeviri yerine sadece nokta gibi anlamsız bir şey dönebiliyor. Bu durumda aynı cümle için servisin bulduğu diğer çeviri kullanılıyor.
- Sözlük sadece İngilizce kelimeleri destekliyor. Anlamlar İngilizce geliyor, kelimenin kendisi seçilen dile çevriliyor.
- Sesli okuma için Windows'ta o dilin sesi yüklü olmalı. Çoğu bilgisayarda Türkçe ve İngilizce ses var, diğer diller ayrıca eklenmeli.
- İnternet olmadan çeviri ve sözlük çalışmıyor. Geçmiş ve sesli okuma internetsiz de çalışıyor.
- Sadece Windows'ta çalışıyor.

**Geliştirme fikirleri:** konuşarak metin girme, karanlık tema, bir dosyanın tamamını çevirme, dili kendiliğinden algılama.

## Hazırlayan

- **Ad Soyad:** Semanur Buhan
- **Öğrenci No:** 250541007
- **Ders:** YMH219 Nesne Tabanlı Programlama
