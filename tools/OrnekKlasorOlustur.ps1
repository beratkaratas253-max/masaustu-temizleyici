# Deneme ve sunum icin sahte dosyalardan olusan bir klasor hazirlar.
# Klasor zaten varsa hicbir seye dokunmaz.
param([string]$Klasor = 'C:\Ornek\Masaustu')

if (Test-Path $Klasor) { Write-Error "$Klasor zaten var. Once silin veya -Klasor ile baska bir yol verin."; exit 1 }
New-Item -ItemType Directory -Path $Klasor | Out-Null

function Add-Ornek([string]$Ad, [int]$Kilobayt, [int]$GunOnce = 0) {
    $yol = Join-Path $Klasor $Ad
    [IO.File]::WriteAllBytes($yol, (New-Object byte[] ($Kilobayt * 1024)))
    (Get-Item $yol).LastWriteTime = (Get-Date).AddDays(-$GunOnce)
}

Add-Ornek 'tatil.jpg' 2150
Add-Ornek 'KAMPUS.PNG' 840
Add-Ornek 'dogumgunu.mp4' 8600
Add-Ornek 'odev.docx' 48
Add-Ornek 'ders-notu.pdf' 320
Add-Ornek 'eski-kurulum.exe' 6100 45
Add-Ornek 'yeni-kurulum.exe' 5200 3
Add-Ornek 'yarim-indirme.crdownload' 1200
Add-Ornek 'proje.xyz' 10
Add-Ornek 'Tarayici.lnk' 1
Add-Ornek 'gizli.jpg' 5
(Get-Item (Join-Path $Klasor 'gizli.jpg')).Attributes = 'Hidden'
Write-Output "$Klasor hazir."
