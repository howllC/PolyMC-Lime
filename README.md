<p align="center">
  <img src="preview/cover.png" width="100%" alt="PolyMC Lime · Windows x64">
</p>

<p align="center">
  <a href="https://github.com/howllC/PolyMC-Lime/releases/latest/download/PolyMC-Lime-Windows-x64.zip"><img src="preview/download.svg" width="290" alt="Download for Windows x64"></a>
</p>
<p align="center">
  <a href="https://polymc-lime.hamit-adl-ku-3101.chatgpt.site/en/">PolyMC Lime website</a> ·
  <a href="https://github.com/howllC/PolyMC-Lime/releases/latest">Release notes</a> ·
  <a href="https://github.com/howllC/PolyMC-Lime/releases/latest/download/PolyMC-Lime-Source.zip">Full source</a> ·
  <a href="https://github.com/howllC/PolyMC-Lime/issues">Report an issue</a> ·
  <a href="README.tr.md"><b>Türkçe</b></a>
</p>

**PolyMC Lime** is an unofficial Windows interface for [PolyMC](https://github.com/PolyMC/PolyMC). Pick a Minecraft instance on the left and its launch button, files and play history appear on the right.

![Instance grid and launch controls](preview/home.png)

## First launch

1. Extract the **[portable ZIP](https://github.com/howllC/PolyMC-Lime/releases/latest/download/PolyMC-Lime-Windows-x64.zip)** to a writable folder. Keep its files together and open **polymc.exe**.
2. The interface starts in Turkish. To change it, open **Ayarlar → Dil** and select your language.
3. Use the green **+** to choose a Minecraft version and mod loader. Select your account, then press **Play**.

**Java is automatic by default.** If a profile specifies compatible versions, PolyMC uses a matching runtime or downloads one when needed. The first download requires internet. A custom Java path for an instance takes priority.

## Profiles and accounts

| Create an instance | Add an offline account |
| --- | --- |
| [![Version picker](preview/profile.png)](preview/profile.png) | [![Account entry](preview/account.png)](preview/account.png) |
| Filter releases, search by version and pick a loader such as Fabric or NeoForge. | <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>A</kbd> opens the name field. Press Enter to add and select the account or Esc to cancel. |

PolyMC handles sign-in, account eligibility, mod loaders and Minecraft downloads. The screenshots show sample data.

## Updates

Open **? → Check for Lime updates** to check manually or switch off daily checks. Close Minecraft before approving an update. Lime verifies the download, replaces the program files and reopens the launcher.

> [!IMPORTANT]
> Your portable folder holds your accounts, settings and worlds. Keep separate backups of worlds and share only the clean release ZIP.

<details>
<summary>How updates work and how to roll back</summary>

Lime checks GitHub Releases at startup once per day after a successful check. The HTTPS request includes no account or instance data. The Windows updater compares the ZIP with the SHA-256 digest from GitHub. To roll back, close PolyMC and copy the contents of the latest `.lime-backup-…` directory back over the program files.

The original build uses [PolyMC 9.0-develop · 14427fc](https://github.com/PolyMC/PolyMC/commit/14427fcfaf653b6eb47e19bed75dd53eeabb44f2). [GitHub Actions](https://github.com/howllC/PolyMC-Lime/actions/workflows/upstream.yml) checks for newer stable releases daily. Compatible versions receive the UI patch, a Windows build and a startup test before publication. Divergent branches, conflicts or failed builds need manual review.

</details>

## Build and credits

This repository contains the [UI patch](PolyMC-Lime.patch) and Windows packaging tools. To build a release, use **PolyMC-Lime-Source.zip** with all submodules and follow the [build guide](BUILD.md). GitHub’s generated archives contain the patch repository only.

Built on the work of PolyMC, MultiMC, Prism Launcher and their contributors. Lime is an independent project. [GPL-3.0-only](LICENSE) · [Third-party notices](COPYING.md)
