<p align="center">
  <img src="preview/cover.png" width="100%" alt="PolyMC Lime · Windows x64">
</p>

<p align="center">
  <a href="https://github.com/howllC/PolyMC-Lime/releases/latest/download/PolyMC-Lime-Windows-x64.zip"><img src="preview/download-tr.svg" width="290" alt="Windows x64 için indir"></a>
</p>
<p align="center">
  <a href="https://polymc-lime.hamit-adl-ku-3101.chatgpt.site/">PolyMC Lime sitesi</a> ·
  <a href="https://github.com/howllC/PolyMC-Lime/releases/latest">Sürüm notları</a> ·
  <a href="https://github.com/howllC/PolyMC-Lime/releases/latest/download/PolyMC-Lime-Source.zip">Tam kaynak kodu</a> ·
  <a href="https://github.com/howllC/PolyMC-Lime/issues">Sorun bildir</a> ·
  <a href="README.md"><b>English</b></a>
</p>

**PolyMC Lime**, [PolyMC](https://github.com/PolyMC/PolyMC) için bağımsız bir Windows arayüzüdür. Soldan bir Minecraft kurulumu seçtiğinde oynat düğmesi, dosya seçenekleri ve oyun süresi sağda görünür.

![Kurulumlar ve oyun başlatma paneli](preview/home.png)

## İlk açılış

1. **[Taşınabilir ZIP paketini](https://github.com/howllC/PolyMC-Lime/releases/latest/download/PolyMC-Lime-Windows-x64.zip)** yazılabilir bir klasöre çıkar. Tüm dosyaları bir arada tut ve **polymc.exe** dosyasını aç.
2. Yeşil **+** düğmesiyle Minecraft sürümünü ve mod yükleyiciyi seç.
3. **Profiller** menüsünden hesabını seçip yeşil oynat düğmesine bas.

**Java varsayılan olarak otomatik yönetilir.** Profil uyumlu sürümleri belirtiyorsa PolyMC uygun Java sürümünü bulur veya indirir. İlk indirmede internet gerekir. Kuruluma özel Java yolu önceliklidir.

## Profil ve hesap yönetimi

| Kurulum oluştur | Çevrimdışı hesap ekle |
| --- | --- |
| [![Sürüm seçimi](preview/profile.png)](preview/profile.png) | [![Hesap girişi](preview/account.png)](preview/account.png) |
| Sürümleri filtrele, numarayla ara ve Fabric veya NeoForge gibi bir yükleyici seç. | <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>A</kbd> ile ad alanını aç. Enter ile hesabı ekleyip seç veya Esc ile vazgeç. |

Oturum açma, hesap kuralları, mod yükleyiciler ve Minecraft indirmelerini PolyMC yönetir. Ekran görüntülerinde örnek veriler kullanıldı.

## Güncellemeler

**? → Lime güncellemelerini denetle** ile elle kontrol edebilir, aynı menüden günlük denetimi kapatabilirsin. Güncellemeyi onaylamadan önce Minecraft’ı kapat. Lime indirmeyi doğrular, program dosyalarını yeniler ve başlatıcıyı tekrar açar.

> [!IMPORTANT]
> Taşınabilir klasörde hesapların, ayarların ve dünyaların bulunur. Dünyalarını ayrıca yedekle ve yalnızca temiz dağıtım paketini paylaş.

<details>
<summary>Sürüm takibi ve önceki sürüme dönüş</summary>

Lime açılışta GitHub Releases üzerinden günde bir başarılı kontrol yapar. Hesap ve kurulum bilgileri gönderilmez. Güncelleyici ZIP dosyasını GitHub’ın SHA-256 değeriyle karşılaştırır. Geri dönmek için PolyMC’yi kapatıp en son `.lime-backup-…` klasörünün içeriğini program dosyalarının üzerine kopyala.

İlk sürümün temeli [PolyMC 9.0-develop · 14427fc](https://github.com/PolyMC/PolyMC/commit/14427fcfaf653b6eb47e19bed75dd53eeabb44f2). [GitHub Actions](https://github.com/howllC/PolyMC-Lime/actions/workflows/upstream.yml) yeni kararlı sürümleri günlük kontrol eder. Uyumlu sürümlere arayüz yaması uygulanır. Windows derlemesi ve açılış testi başarılı olursa sürüm yayımlanır. Dal farkı, çakışma veya derleme hatası elle incelenir.

</details>

## Kaynak kod ve katkılar

Depoda [arayüz yaması](PolyMC-Lime.patch) ve Windows paketleme araçları bulunur. Derlemek için alt modülleri içeren **PolyMC-Lime-Source.zip** dosyasını ve [derleme kılavuzunu](BUILD.md) kullan. GitHub’ın otomatik arşivleri yalnızca yama deposunu içerir.

PolyMC, MultiMC ve Prism Launcher’a katkı verenlerin çalışmalarını temel alan bağımsız bir projedir. [GPL-3.0-only](LICENSE) · [Lisans bilgileri](COPYING.md)
