# Quantum Disaster

**ÇOMÜ Kuantum Teknolojileri Öğrenci Kulübü** tarafından düzenlenen **Q-Jam** oyun geliştirme maratonunda geliştirilen ve **4. sırada** tamamlanan 2D Unity platform oyunu.

## Proje Özeti ve Temel Oynanış Mekanikleri

Quantum Disaster, oyuncunun farklı renklerdeki kuantum gözlükleri arasında geçiş yaparak çevresindeki platformları değiştirdiği 2D bir platform oyunudur:

- **Kuantum Gözlük / Görüş Mekaniği (`VisionManager`, `TilemapPlatform`, `UIBars`):** Oyuncu sol tık ile **Sarı Gözlük**, sağ tık ile **Kırmızı Gözlük** modunu açıp kapatarak ilgili renkteki kuantum platformlarını katı veya geçirgen hale getirir. Her iki görüş modunun sınırlı süresi (`3 sn`) bulunur ve arayüzdeki dolum barlarından takip edilir; kullanılmayan modun süresi yeniden dolar.
- **Zamanlı Mavi Platformlar (`BluePlatform.cs` / `BlueTilemap`):** Rastgele sürelerle (`1–3 sn`) katılaşıp tekrar şeffaf hale geçen (`1.5 sn`), kapanmadan hemen önce yanıp sönerek oyuncuyu uyaran dinamik platformlardır.
- **Portal Girişi, Checkpoint ve Bölüm Akışı:** Bölümler karakterin portaldan bırakıldığı bir giriş sekansıyla (`SpawnPortal`) başlar. Bayrak temaslı kayıt noktaları (`CheckpointFlag`) düşüş anında oyuncuyu son ulaşılan checkpoint konumuna döndürür (`PlayerMovement`). Giriş hikaye sahnesi (`GirisHikayeKontrolx`), kararma efektli bölüm çıkışı (`LevelExit`), `ESC` ile oyun üzerine `Additive` yüklenen duraklatma menüsü (`PauseMenu.cs` / `OyunIciKontrol` ve `PauseMenuKontrol`) ve oyun sonu / after-credits sekansı (`OyunSonuKontrol`) ile akış tamamlanır.

## Kontroller

| Girdi | İşlev |
| :--- | :--- |
| `A` / `D` veya `Sol` / `Sağ Ok` | Yatay hareket |
| `Sol Shift` | Koşma |
| `Space` / `W` / `Yukarı Ok` | Zıplama |
| `Sol Tık` | Sarı Gözlük modunu aç / kapat (sarı platformlar) |
| `Sağ Tık` | Kırmızı Gözlük modunu aç / kapat (kırmızı platformlar) |
| `ESC` | Duraklatma menüsü (Pause) |

## Kullanılan Teknolojiler ve Unity Sürümü

- **Oyun Motoru:** Unity `6000.2.10f1` (Unity 6)
- **Programlama Dili:** C#
- **Paketler (`Packages/manifest.json`):**
  - Universal Render Pipeline (`com.unity.render-pipelines.universal` `17.2.0` — URP 2D)
  - Cinemachine (`com.unity.cinemachine` `3.1.6`)
  - Unity Input System (`com.unity.inputsystem` `1.14.2`)
  - 2D Tilemap & Tilemap Extras (`com.unity.2d.tilemap` `1.0.0`, `com.unity.2d.tilemap.extras` `5.0.1`)
  - 2D Animation (`com.unity.2d.animation` `12.0.2`) & 2D SpriteShape (`com.unity.2d.spriteshape` `12.0.1`)
  - Unity UI / TextMeshPro (`com.unity.ugui` `2.0.0`)

## Sahne Akışı (`Assets/Scenes/`)

1. `MainMenu.unity` — Ana menü (Oyna, Ayarlar: ses, tam ekran, grafik kalitesi, Çıkış ve 60 FPS sabitleme)
2. `FirstScenex.unity` — Giriş hikayesi sahnesi (`Tutorial` sahnesine geçiş)
3. `Tutorial.unity` — Temel hareket kontrolleri ve sarı/kırmızı gözlük öğretici ekranı
4. `firstmap.unity` — Ana oyun bölümü (`SonSahne` sahnesine geçiş)
5. `SonSahne.unity` — Oyun sonu çizgi romanı ve after-credits sekansı (`MainMenu` sahnesine dönüş)
6. `PauseMenuScene.unity` — Oyun sırasında `ESC` tuşu ile `Additive` olarak yüklenen duraklatma menüsü

## C# Script Yapısı (`Assets/Script/`)

| Dosya | Sınıf | Açıklama |
| :--- | :--- | :--- |
| `PlayerMovemnt.cs` | `PlayerMovement` | Yatay hareket, koşma, zıplama, animasyon parametreleri, checkpoint alma ve düşüşte respawn |
| `VisionManager.cs` | `VisionManager` | Sol/sağ tık ile Sarı/Kırmızı görüş modu geçişi, girdi cooldown'ı ve süre yönetimi |
| `TilemapPlatform.cs` | `TilemapPlatform` | Aktif görüş moduna göre sarı ve kırmızı tilemap platformlarının şeffaflık ve collider durumu |
| `BluePlatform.cs` | `BlueTilemap` | Zamanlı/rastgele süreli mavi platform döngüsü ve kapanma öncesi yanıp sönme uyarısı |
| `UIBars.cs` | `UIBars` | Sarı ve kırmızı gözlük süre barlarının (`Image.fillAmount`) güncellenmesi |
| `CheckpointFlag.cs` | `CheckpointFlag` | Oyuncu temas ettiğinde checkpoint bayrağının görsel olarak aktifleşmesi |
| `SpawnPortal.cs` | `SpawnPortal` | Bölüm başında portal sesi, karakterin bırakılması ve portalın sönerek kapanması |
| `LevelExit.cs` | `LevelExit` | Bölüm sonu tetikleyicisi, ekran kararması ve sonraki sahneye geçiş |
| `MainMenuManager.cs` | `MainMenuManager` | Ana menü, panel geçişleri, ses/tam ekran/grafik kalitesi ayarları ve 60 FPS sabitleme |
| `GirisHikayeKontrolx.cs` | `GirisHikayeKontrolx` | Giriş hikaye sahnesinde açılış/kapanış fade efektleri ve müziğin kısılması |
| `OyunSonuKontrol.cs` | `OyunSonuKontrol` | Oyun sonu çizgi romanı, after-credits logo/yazı geçişi ve ana menüye dönüş |
| `PauseMenu.cs` | `OyunIciKontrol` | `ESC` tuşuyla zamanı durdurma/devam ettirme ve `PauseMenuScene` sahnesini `Additive` yükleme/kaldırma |
| `PauseMenuKontrol.cs` | `PauseMenuKontrol` | Duraklatma menüsündeki devam et, yeniden başlat, ana menü ve ayar butonları |

## Klasör Yapısı

```text
quantum-disaster/
├── Assets/
│   ├── Animations/                  # Karakter, portal ve kuantum engel animasyonları
│   ├── CharacterAnimation/          # Karakter sprite/animasyon varlıkları
│   ├── GameInputControllerIconsFree/# Kontrolcü / girdi simgeleri
│   ├── Glasses/                     # Sarı ve kırmızı gözlük görselleri
│   ├── Scenes/                      # Oyun sahneleri (MainMenu, FirstScenex, Tutorial, firstmap, SonSahne, PauseMenuScene)
│   ├── Sci-Fi UI/                   # Arayüz tema ve atlas varlıkları
│   ├── Script/                      # Oyunun tüm C# kaynak kodları (13 script)
│   ├── Settings/                    # URP 2D ve sahne şablon ayarları
│   ├── SonSahne/                    # Oyun sonu sahnesi görselleri
│   ├── Sounds/                      # Zıplama, koşma ve yürüme ses efektleri
│   ├── TextMesh Pro/                # TextMeshPro kaynakları
│   └── tiles/                       # Tilemap görselleri ve tile varlıkları
├── Packages/                        # Unity paket bağımlılıkları (manifest.json, packages-lock.json)
└── ProjectSettings/                 # Unity proje, katman, girdi ve derleme ayarları
```

## Kurulum ve Çalıştırma

1. Projeyi **Unity Hub** üzerinden açın ve Unity **6000.2.10f1** (Unity 6) sürümünü seçin.
2. `Assets/Scenes/MainMenu.unity` sahnesini açın (veya **File > Build Settings** altındaki sahne sırasını kullanın).
3. Unity Editor'da **Play** tuşu ile oyunu çalıştırın veya **File > Build Settings** üzerinden hedef platform için derleyin.
4. Oynanabilir son kullanıcı build'lerini (`.zip`) repo geçmişi yerine **GitHub Releases** üzerinden paylaşmanız önerilir.
