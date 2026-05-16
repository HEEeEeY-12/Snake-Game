# Basic Snake Game 2D

Unity ile geliştirdiğim 2D yılan oyununun **kaynak kodları**. Klasik snake mekaniğine ek olarak input buffering, ses mixer'lı ayarlar menüsü, çoklu meyve sistemi ve nesne havuzlama (object pooling) gibi özellikler içerir.

> Bu repo yalnızca **kendi yazdığım C# scriptleri** içerir. Oyunda kullanılan görsel/ses asset'leri lisans nedeniyle paylaşılmamıştır.

---

## Ekran Görüntüleri

<!-- TODO: Ekran görüntülerini buraya ekle -->
![Main Menu](screenshots/main-menu.png)
![Gameplay](screenshots/gameplay.png)
![Game Over](screenshots/game-over.png)

---

## Özellikler

- **Grid tabanlı hareket sistemi** — sabit `tickInterval` ile hücre bazlı ilerleme
- **Wrap-around dünya** — yılan ekranın bir kenarından çıkıp diğerinden girer
- **Input Buffer** — hızlı ardışık tuş girişlerini kaybetmemek için 2 elemanlı kuyruk; aynı yön veya ters yön girişlerini filtreler
- **Çoklu meyve sistemi** — aynı anda ekranda 10 meyveye kadar; zamanlayıcı ile otomatik spawn, boş hücre seçimi
- **Object Pooling** — `SnakeScreenDrawer` tüm gövde parçalarını başta üretip Queue/List yapısı ile aktif/pasif yönetir, runtime'da Instantiate çağrısı yapmaz
- **Renkli gövde** — yılanın gövde parçaları sırayla renk dizisinden boyanır
- **Event tabanlı mimari** — `Action` delegate'leri ile sınıflar arası gevşek bağlılık (`onSnakeMoved`, `onSnakeGrew`, `onGameOver`, `onSnakeEat`, `onFruitSpawned`)
- **Singleton AudioManager** — `DontDestroyOnLoad` ile sahneler arası ses yönetimi, sahne yüklendiğinde Snake referansını otomatik yeniden bağlar
- **AudioMixer entegrasyonu** — Master / SFX / BG için ayrı sliderlar, lineer slider değerini logaritmik dB'ye çevirir, ayarlar `PlayerPrefs` ile kaydedilir
- **Yeni Unity Input System** — Action Asset üzerinden yön tuşları ve ESC
- **Dinamik kamera + cell size** — `verticalGridAmount` ve kamera `orthographicSize` üzerinden cell size otomatik hesaplanır, kamera grid'i tam sığdıracak şekilde konumlanır
- **Sahne yönetimi** — Main Menu → Game → Game Over Screen → Settings akışı

---

## Kullanılan Teknolojiler

- **Unity 2D** (Universal Render Pipeline)
- **C#**
- Unity **Input System** (new)
- Unity **AudioMixer**
- **TextMeshPro**
- **Shader Graph** (outline shader)

---

## Script Mimarisi

| Script | Sorumluluk |
|--------|-----------|
| `GameManager.cs` | Grid boyutu, tick interval, skor, kamera/cell size hesaplama, boş hücre listesi, meyve spawn timer |
| `Snake.cs` | Yılanın pozisyon listesi, hareket, self-collision, meyve yeme kontrolü, yön değiştirme |
| `InputBuffer.cs` | Input System callback'leri, yön kuyruğu, aynı/ters yön filtreleme |
| `FruitManager.cs` | Meyve spawn/destroy, pozisyon dictionary'si |
| `SnakeScreenDrawer.cs` | Gövde parçaları havuzu, görsel güncelleme, renk döngüsü |
| `AudioManager.cs` | Singleton ses yöneticisi, sahne değişiminde re-binding, BG müzik ve SFX |
| `Settings.cs` | Ses sliderları, AudioMixer dB dönüşümü, PlayerPrefs kaydı, ESC ile çıkış |
| `GameOverUI.cs` | Game over ekranı, skor gösterimi, restart / main menu / settings butonları |
| `MainMenuSC.cs` | Main menu Play / Exit butonları |
| `GameOverAnimationSC.cs` | Game over animasyon kontrolü (iskelet) |

---

## Öğrendiklerim

Bu projede pratik yaparak öğrendiğim başlıca konular:

- C# `Action` delegate'leri ile **event-driven** mimari
- **Singleton** pattern ve `DontDestroyOnLoad` ile sahneler arası yaşayan nesneler
- **Object pooling** mantığı — Instantiate maliyetinden kaçınma
- **Input buffering** ile responsive kontrol hissi
- Unity'nin **yeni Input System**'i (Action Asset, generated C# class)
- **AudioMixer** + lineer → logaritmik dB dönüşümü ile profesyonel ses kontrolü
- **PlayerPrefs** ile basit kalıcı veri saklama
- `FixedUpdate` + timer ile **deterministik tick** sistemi
- **Grid → World** koordinat dönüşümü ve dinamik kamera hesabı
- Sahne yönetimi ve `SceneManager.sceneLoaded` callback'i

---

## Kurulum

Bu repo tek başına çalıştırılabilir bir Unity projesi **değildir**; sadece script kaynak kodlarını içerir.

Scriptleri kendi Unity 2D projenize entegre etmek için:

1. Yeni bir Unity 2D (URP) projesi oluşturun
2. `Scripts/` klasöründeki `.cs` dosyalarını projenizin `Assets/Scripts/` altına kopyalayın
3. Unity Input System paketini Package Manager üzerinden ekleyin
4. Input Action Asset oluşturup `SnakeController` adında generate edin (yön tuşları ve ESC action'ları ile)
5. Sahnede `GameManager`, `Snake`, `InputBuffer`, `FruitManager`, `SnakeScreenDrawer`, `AudioManager`, `Settings`, `GameOverUI` GameObject'lerini oluşturup scriptleri atayın
6. Gerekli referansları (prefab, AudioClip, AudioMixer, Slider, TextMeshPro) Inspector'dan bağlayın

---

## Notlar

- Projedeki **görsel asset'ler ve ses dosyaları** internetten edinilmiştir ve lisans nedeniyle repoya dahil edilmemiştir.
- Auto-generated `SnakeController.cs` (Input System tarafından üretilen) repoya dahil edilmemiştir, çünkü kendi yazdığım kod değildir.

---

## İletişim

**GitHub:** [@HEEeEeY-12](https://github.com/HEEeEeY-12)
