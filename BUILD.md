# Build PolyMC Lime for Windows x64

Start with a clean directory. Install Git, JDK 25, MSYS2 UCRT64, the .NET Framework 4.x compiler and PowerShell 7. In UCRT64 install the toolchain, CMake, Ninja, qt6-base, qt6-svg, qt6-imageformats and libarchive. Check [the Windows build job](.github/workflows/upstream.yml) for the automated steps.

## Reproduce a specific release

Extract **PolyMC-Lime-Source.zip** from that release. The root already includes the patched launcher and its submodules. Open PowerShell there and build with the following commands, adjusting the MSYS2 location as needed.

```powershell
$ucrt = "C:\msys64\ucrt64"
$env:Path = "$ucrt\bin;$env:Path"
cmake -S . -B ../build -G Ninja -DCMAKE_BUILD_TYPE=Release -DENABLE_LTO=OFF -DENABLE_UNITY_BUILD=ON -DBUILD_TESTING=OFF "-DCMAKE_CXX_FLAGS_RELEASE=-O1 -DNDEBUG" "-DCMAKE_INSTALL_PREFIX=$pwd/../pkg/PolyMC"
cmake --build ../build -j 3
cmake --install ../build --strip
./packaging/Package.ps1 -Source . -Install ../pkg/PolyMC -OutDir ../assets -LicenseDir "$ucrt/share/licenses"
```

Package only a fresh install. The packaging script creates the Windows executable for the update helper, adds the portable defaults and prepares the ZIPs. Never package a directory that has been used to play Minecraft.

## Work on the patch

From a checkout of this repository, use the pinned baseline to reproduce the initial V3 interface.

```powershell
git clone --no-checkout https://github.com/PolyMC/PolyMC.git upstream
git -C upstream config core.autocrlf false
git -C upstream checkout --detach 14427fcfaf653b6eb47e19bed75dd53eeabb44f2
git -C upstream submodule update --init --recursive
git -C upstream apply --3way ../PolyMC-Lime.patch
```

Build from inside upstream as above, using ../packaging/Package.ps1. To check compatibility with another stable release, check out its commit in a fresh tree before applying the patch. Resolve conflicts and review the changes before refreshing the patch with `git diff --cached --binary --full-index HEAD -- launcher`. For a build-only test on GitHub, select **Follow PolyMC releases → Run workflow → Build the pinned baseline without publishing**.

Lime checks the howllC/PolyMC-Lime release channel. If distributing a separate fork, change both the release API in the patch and the download origin in packaging/LimeUpdate.cs before shipping.
