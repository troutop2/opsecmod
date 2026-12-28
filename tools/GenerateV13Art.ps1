param([string]$ModRoot = (Join-Path (Get-Location) 'OpsecMod'))
Add-Type -AssemblyName System.Drawing
$ink = '#202334'
$shadow = '#37394d'
$metal = '#777f9d'
$shine = '#c0cbe0'
$purple = '#8058de'
$violet = '#b991ff'
$blue = '#438ce8'
$cyan = '#65e4ed'
$orange = '#ef8438'
$gold = '#f6c65d'
$green = '#54ad78'
function New-PixelBitmap($w,$h) {
    [System.Drawing.Bitmap]::new($w,$h,[System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
}
function Pixel-Color($hex) { [System.Drawing.ColorTranslator]::FromHtml($hex) }
function Pixel-Poly($hex,$coords) {
    $points = @()
    for($i=0;$i -lt $coords.Count;$i+=2) {
        $points += [System.Drawing.Point]::new($coords[$i],$coords[$i+1])
    }
    $brush=[System.Drawing.SolidBrush]::new((Pixel-Color $hex))
    $pen=[System.Drawing.Pen]::new((Pixel-Color $ink),1)
    $g.FillPolygon($brush,[System.Drawing.Point[]]$points)
    $g.DrawPolygon($pen,[System.Drawing.Point[]]$points)
    $brush.Dispose(); $pen.Dispose()
}
function Pixel-Rect($hex,$x,$y,$w,$h) {
    $brush=[System.Drawing.SolidBrush]::new((Pixel-Color $hex))
    $g.FillRectangle($brush,$x,$y,$w,$h); $brush.Dispose()
}
function Pixel-Oval($hex,$x,$y,$w,$h) {
    $brush=[System.Drawing.SolidBrush]::new((Pixel-Color $hex))
    $pen=[System.Drawing.Pen]::new((Pixel-Color $ink),1)
    $g.FillEllipse($brush,$x,$y,$w,$h); $g.DrawEllipse($pen,$x,$y,$w,$h)
    $brush.Dispose(); $pen.Dispose()
}
function Draw-PixelDesign($name,$frame) {
    $bob = @(0,1,0,-1)[$frame % 4]
    switch ($name) {
        'ProtonCore' {
            Pixel-Poly $shadow @(16,1,29,8,28,23,16,31,3,23,2,8)
            Pixel-Poly $purple @(16,4,26,10,24,21,16,27,6,21,5,10)
            Pixel-Poly $cyan @(16,7,22,14,16,23,9,14)
            Pixel-Rect $shine 9 8 4 2
        }
        'ProtonShield' {
            Pixel-Poly $metal @(3,5,16,1,29,5,28,19,23,26,16,31,8,26,4,19)
            Pixel-Poly $purple @(6,7,16,4,26,7,25,18,21,24,16,27,10,24,7,18)
            Pixel-Poly $cyan @(16,8,22,15,16,22,10,15)
            Pixel-Rect $shine 8 8 5 2
        }
        {$_ -in 'ProtonStaff','FedoraStaff'} {
            Pixel-Poly $metal @(2,27,5,30,24,10,21,7)
            Pixel-Poly $gold @(4,25,7,27,13,21,10,19)
            if($name -eq 'ProtonStaff') {
                Pixel-Poly $purple @(23,1,31,5,29,13,22,15,18,8)
                Pixel-Poly $cyan @(24,4,28,7,24,11,21,8)
            } else {
                Pixel-Poly $blue @(17,10,20,4,27,3,29,9,31,11,23,14,16,13)
                Pixel-Rect $shine 20 9 8 2
            }
        }
        {$_ -in 'ProtonWings','ProtonWings_Wings'} {
            $lift=$bob*2
            Pixel-Poly $purple @(15,16,8,10,1,(3+$lift),3,18,9,25,15,22)
            Pixel-Poly $purple @(17,16,24,10,31,(3+$lift),29,18,23,25,17,22)
            Pixel-Poly $cyan @(3,(7+$lift),10,15,13,20,7,17)
            Pixel-Poly $cyan @(29,(7+$lift),22,15,19,20,25,17)
            Pixel-Rect $shine 14 17 4 5
        }
        {$_ -in 'ProtonStaffProjectile','GentooWave','FedoraProjectile','NixOSBolt','TorPortal','CompilerPart','UpdatePopup','ArchArrowSplit'} {
            if($name -eq 'FedoraProjectile') {
                Pixel-Poly $blue @(2,20,6,17,9,8,22,7,27,17,31,20,22,24,5,24)
                Pixel-Rect $shine 8 16 17 2
            } elseif($name -eq 'UpdatePopup') {
                Pixel-Rect $ink 1 3 30 26; Pixel-Rect $shine 3 5 26 22
                Pixel-Rect $blue 3 5 26 6; Pixel-Rect $metal 7 15 17 2
            } else {
                Pixel-Poly $purple @(16,1,29,9,30,21,16,30,3,22,2,10)
                Pixel-Poly $cyan @(16,6,24,13,22,21,16,25,8,18,9,11)
                Pixel-Rect $shine 11 10 6 3
            }
        }
        'GentooGreatsword' {
            Pixel-Poly $metal @(8,23,23,3,30,1,29,9,13,27)
            Pixel-Poly $violet @(12,23,25,5,28,3,25,10,14,25)
            Pixel-Poly $gold @(3,22,6,20,17,27,15,30)
            Pixel-Poly $shadow @(3,27,8,23,11,26,6,31,2,31)
        }
        'KernelBreaker' {
            Pixel-Poly $metal @(2,28,23,7,26,10,5,31)
            Pixel-Poly $shadow @(9,5,19,1,26,4,31,12,28,19,24,10,18,6)
            Pixel-Poly $shine @(11,4,19,2,25,5,28,10,21,6)
        }
        'ArchLinuxBow' {
            Pixel-Poly $blue @(4,2,16,5,25,13,28,23,24,30,22,29,24,21,21,14,13,8)
            Pixel-Rect $shine 5 3 1 27
            Pixel-Poly $cyan @(2,28,25,6,27,6,26,9,4,30)
        }
        'UbuntuBoots' {
            Pixel-Poly $orange @(8,3,20,3,19,19,29,22,30,28,4,28,4,18,8,14)
            Pixel-Rect $gold 9 6 9 4; Pixel-Rect $shadow 4 25 26 4
            Pixel-Rect $shine 15 12 4 2; Pixel-Rect $shine 15 16 4 2
        }
        {$_ -in 'NixOSWizard','DistroHopper','SystemdSkeleton','LinuxPenguin'} {
            $body = switch ($name) { 'NixOSWizard' {$purple} 'DistroHopper' {$green} 'SystemdSkeleton' {$metal} default {$shadow} }
            Pixel-Poly $body @(9,(12+$bob),22,(12+$bob),26,25,22,28,8,28,5,24)
            Pixel-Oval $shine 9 (3+$bob) 15 15
            Pixel-Rect $ink 12 (8+$bob) 3 3; Pixel-Rect $ink 19 (8+$bob) 3 3
            if($name -eq 'NixOSWizard') {
                Pixel-Poly $purple @(4,7,15,0,25,7,30,10,2,10)
            } elseif($name -eq 'LinuxPenguin') {
                Pixel-Oval $shine 10 15 12 11
                Pixel-Poly $gold @(13,12,19,12,16,15)
            }
            Pixel-Rect $shadow (6+$bob) 27 9 3; Pixel-Rect $shadow (19-$bob) 27 8 3
        }
        {$_ -in 'UbuntuSlime','SmallUbuntuSlime'} {
            Pixel-Oval $orange 2 (8+$bob) 28 (21-$bob)
            Pixel-Oval $gold 6 (10+$bob) 12 5
            Pixel-Rect $ink 12 18 3 4; Pixel-Rect $ink 22 18 3 4
        }
        {$_ -in 'TorBrowserBoss','GentooCompilerBoss','WindowsUpdateBoss'} {
            $base = switch ($name) { 'TorBrowserBoss' {$purple} 'GentooCompilerBoss' {$blue} default {$metal} }
            Pixel-Poly $shadow @(16,1,28,5,31,15,27,27,16,31,4,26,1,15,5,5)
            Pixel-Poly $base @(16,4,26,8,28,16,24,25,16,28,7,24,4,15,8,8)
            if($name -eq 'WindowsUpdateBoss') {
                Pixel-Rect $ink 6 7 20 19
                foreach($x in 8,17) { foreach($y in 9,17) { Pixel-Rect $blue $x $y 7 6; Pixel-Rect $cyan $x $y 5 2 } }
            } elseif($name -eq 'GentooCompilerBoss') {
                foreach($x in 4,13,22) { Pixel-Rect $metal $x 5 5 4; Pixel-Rect $metal $x 23 5 4 }
                Pixel-Oval $ink 8 8 16 16
                Pixel-Poly $gold @(16,10,22,16,16,22,10,16)
                Pixel-Rect $purple 15 13 6 3
            } else {
                Pixel-Oval $ink 7 8 18 17
                Pixel-Poly $cyan @(16,9,23,16,16,23,9,16)
                Pixel-Rect $shine 12 11 5 3
            }
            foreach($x in 5,24) { Pixel-Rect $gold $x 13 3 5 }
        }
        {$_ -in 'TorBrowserBoss_Head_Boss','GentooCompilerBoss_Head_Boss','WindowsUpdateBoss_Head_Boss'} {
            Pixel-Oval $purple 2 2 28 28
            Pixel-Poly $cyan @(16,5,26,16,16,26,6,16)
            Pixel-Rect $shine 11 9 7 3
        }
        {$_ -in 'NixStone','NixBrick','MXLaboratoryPanel'} {
            Pixel-Rect $shadow 0 0 32 32
            Pixel-Rect $metal 1 1 30 29
            Pixel-Rect $shine 2 2 24 2
            if($name -eq 'NixBrick') {
                Pixel-Rect $shadow 0 15 32 3; Pixel-Rect $shadow 15 0 3 15
            } elseif($name -eq 'MXLaboratoryPanel') {
                Pixel-Rect $blue 5 5 22 22; Pixel-Rect $cyan 8 8 10 4
                Pixel-Rect $gold 22 21 4 4
            } else {
                Pixel-Rect $shadow 4 11 9 3; Pixel-Rect $shadow 19 23 10 3
            }
        }
        {$_ -in 'NixChest','NixChestItem','DistributionAltar','DistributionAltarItem','MXLaboratoryConsole'} {
            Pixel-Poly $shadow @(2,9,8,4,24,4,30,9,30,27,2,27)
            Pixel-Rect $metal 4 10 24 15; Pixel-Rect $shine 5 7 22 3
            Pixel-Rect $purple 5 12 22 8; Pixel-Rect $cyan 9 14 9 3
            Pixel-Rect $gold 14 19 5 5; Pixel-Rect $ink 15 20 3 2
        }
        default {
            Pixel-Poly $purple @(16,2,29,10,27,23,16,30,4,23,3,10)
            Pixel-Poly $cyan @(16,7,23,15,16,24,9,15)
        }
    }
}
function Write-PixelAsset($folder,$name,$width,$height,$frames=1) {
    $path=Join-Path $ModRoot ("Content/"+$folder+"/"+$name+".png")
    [System.IO.Directory]::CreateDirectory([System.IO.Path]::GetDirectoryName($path)) | Out-Null
    $sheet=New-PixelBitmap $width ($height*$frames)
    $sheetG=[System.Drawing.Graphics]::FromImage($sheet)
    for($f=0;$f -lt $frames;$f++) {
        $frame=New-PixelBitmap $width $height
        $g=[System.Drawing.Graphics]::FromImage($frame)
        $g.SmoothingMode=[System.Drawing.Drawing2D.SmoothingMode]::None
        $g.ScaleTransform([single]($width/32.0),[single]($height/32.0))
        Draw-PixelDesign $name $f
        $g.Dispose()
        $sheetG.DrawImageUnscaled($frame,0,($f*$height)); $frame.Dispose()
    }
    $sheetG.Dispose(); $sheet.Save($path,[System.Drawing.Imaging.ImageFormat]::Png); $sheet.Dispose()
}
$assets = @(
    @('Items','ProtonCore',24,24,1), @('Items','ProtonShield',32,32,1),
    @('Items','ProtonStaff',40,40,1), @('Projectiles','ProtonStaffProjectile',24,24,1),
    @('Items','ProtonWings',32,32,1), @('Items','ProtonWings_Wings',64,48,4),
    @('Items','GentooGreatsword',48,48,1), @('Projectiles','GentooWave',32,32,1),
    @('Items','FedoraStaff',40,40,1), @('Projectiles','FedoraProjectile',20,20,1),
    @('Items','UbuntuBoots',24,24,1), @('Items','KernelBreaker',40,40,1),
    @('Items','ArchLinuxBow',36,36,1), @('Projectiles','ArchArrowSplit',16,16,1),
    @('NPCs','NixOSWizard',40,48,4), @('Projectiles','NixOSBolt',20,20,1),
    @('NPCs','UbuntuSlime',32,24,4), @('NPCs','SmallUbuntuSlime',20,16,4),
    @('NPCs','DistroHopper',32,36,4), @('NPCs','SystemdSkeleton',36,48,4),
    @('NPCs','TorBrowserBoss',96,96,1), @('NPCs','TorBrowserBoss_Head_Boss',32,32,1),
    @('Projectiles','TorPortal',48,48,1), @('NPCs','GentooCompilerBoss',128,128,1),
    @('NPCs','GentooCompilerBoss_Head_Boss',32,32,1), @('Projectiles','CompilerPart',24,24,1),
    @('NPCs','WindowsUpdateBoss',128,128,1), @('NPCs','WindowsUpdateBoss_Head_Boss',32,32,1),
    @('Projectiles','UpdatePopup',64,40,1), @('Tiles','NixStone',16,16,1),
    @('Tiles','NixBrick',16,16,1), @('Items','NixChestItem',24,24,1),
    @('Items','DistributionAltarItem',40,32,1), @('Tiles','MXLaboratoryPanel',16,16,1),
    @('NPCs','LinuxPenguin',24,24,4), @('Items','TorSummon',24,24,1),
    @('Items','GentooSummon',24,24,1), @('Items','WindowsUpdateSummon',24,24,1)
)
foreach($a in $assets) { Write-PixelAsset $a[0] $a[1] $a[2] $a[3] $a[4] }
function Write-TileSheet($name,$columns,$rows) {
    Write-PixelAsset 'Tiles' $name ($columns*16) ($rows*16)
    $path=Join-Path $ModRoot ("Content/Tiles/"+$name+".png")
    $source=[System.Drawing.Bitmap]::FromFile($path)
    $sheet=New-PixelBitmap ($columns*18) ($rows*18)
    $graphics=[System.Drawing.Graphics]::FromImage($sheet)
    for($y=0;$y -lt $rows;$y++) { for($x=0;$x -lt $columns;$x++) {
        $graphics.DrawImage($source,[System.Drawing.Rectangle]::new($x*18,$y*18,16,16),
            [System.Drawing.Rectangle]::new($x*16,$y*16,16,16),[System.Drawing.GraphicsUnit]::Pixel)
    }}
    $graphics.Dispose(); $source.Dispose()
    $sheet.Save($path,[System.Drawing.Imaging.ImageFormat]::Png); $sheet.Dispose()
}
Write-TileSheet 'NixChest' 2 2
Write-TileSheet 'DistributionAltar' 4 3
Write-TileSheet 'MXLaboratoryConsole' 3 2
