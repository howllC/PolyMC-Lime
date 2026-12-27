# PolyMC Lime

**An unofficial Windows interface for [PolyMC](https://github.com/PolyMC/PolyMC).** Lime gives the launcher a dark desktop layout with an integrated title bar, a profile grid and a quick way to add a local account. PolyMC still handles Minecraft versions, mod loaders, account authentication and Java runtimes.

[**Download for Windows x64**](https://github.com/howllC/PolyMC-Lime/releases/latest/download/PolyMC-Lime-Windows-x64.zip) · [Release notes and full source](https://github.com/howllC/PolyMC-Lime/releases/latest) · [Türkçe](#türkçe)

![PolyMC Lime desktop with a selected installation and launch controls](preview/home.png)

## Get started

Extract the entire ZIP into a writable folder and run **polymc.exe**. Keep the included files together. The portable folder stores your accounts, settings and game files. Share the clean release ZIP and keep your own folder private.

- Use the green **+** to choose Minecraft and a mod loader. Search versions and narrow the list with the release filter.
- Use **Ctrl + Shift + A** to open the centered offline account field. Type a name and press Enter to add and select it, or Esc to cancel. PolyMC's normal account rules apply.
- Automatic Java is enabled by default. When a profile specifies compatible Java versions, PolyMC reuses a matching runtime or downloads one on launch. A per-profile Java path takes precedence. The first download needs an internet connection.

The portable distribution starts in Turkish. Change the language under **Ayarlar → Dil**. Some custom labels have Turkish and English text only.

<details>
<summary>Profile creation and quick account entry</summary>

![Version picker and loader options](preview/profile.png)
![Offline account entry in the center of the launcher](preview/account.png)

</details>

## Updates

Lime checks this repository's GitHub Releases feed when you open the launcher, once per day after a successful check. Use the **?** menu to check manually or turn daily checks off. The check sends a standard HTTPS request to GitHub without account or instance data.

Close Minecraft before approving an update. The launcher closes, the Windows helper checks the ZIP against the SHA-256 digest from GitHub, backs up the program files it replaces and reopens PolyMC. Your accounts, settings, instances and worlds stay in place. Keep separate backups of important worlds. If you need to roll back, close the launcher and copy the files from the most recent `.lime-backup-…` directory back over the program files.

The first Lime build uses [PolyMC 9.0-develop at 14427fc](https://github.com/PolyMC/PolyMC/commit/14427fcfaf653b6eb47e19bed75dd53eeabb44f2). [GitHub Actions](../../actions/workflows/upstream.yml) checks for later **stable PolyMC releases** daily. When a release includes this baseline, the workflow reapplies the UI patch, builds a Windows package and checks that the launcher opens before publishing. A divergent branch, patch conflict or failed build requires maintainer review. There is no direct installation of upstream binaries over Lime.

## Türkçe

**PolyMC Lime**, PolyMC için geliştirilen bağımsız bir Windows arayüzüdür. Profil oluşturma, ayarlar ve kurulum yönetimi yenilendi. Minecraft sürümlerini, mod yükleyicileri, hesap doğrulamasını ve Java'yı PolyMC yönetir.

[Windows x64 paketini indir](https://github.com/howllC/PolyMC-Lime/releases/latest/download/PolyMC-Lime-Windows-x64.zip), tüm klasörü çıkar ve **polymc.exe** dosyasını aç. Gerekli Java sürümü varsayılan olarak oyun açılırken indirilir. **Ctrl + Shift + A** ile çevrimdışı hesap ekleyebilirsin.

**? → Lime güncellemelerini denetle** ile yeni sürümleri kontrol edebilirsin. Günlük denetimi aynı menüden kapatabilirsin. Güncellemeden önce oyunu kapat. Yeni sürüm yalnızca onay verdiğinde kurulur. Arayüzün korunması için Lime paketlerini kullan.

## Source and credits

This repository contains the [UI patch](PolyMC-Lime.patch), packaging tools and the Windows updater. Each release includes the complete patched source, submodules and packaging code in **PolyMC-Lime-Source.zip**. See [BUILD.md](BUILD.md) to build locally. GitHub's automatically generated source archives contain the patch repository only.

Based on the work of PolyMC, MultiMC, Prism Launcher and their contributors. This distribution is independent of those projects. Report Lime UI and updater issues [here](../../issues). Screenshots show sample data.

[GPL-3.0-only](LICENSE) · [Attribution and third-party notices](COPYING.md) · Additional dependency licenses ship with the Windows package.
