param([string]$ModRoot = (Join-Path (Get-Location) 'OpsecMod'))
Add-Type -AssemblyName System.Drawing
$ink='#202334'; $dark='#383b55'; $mid='#737e9e'; $light='#c5d4e8'
$blue='#418fe5'; $cyan='#65e4ed'; $gold='#f6c65d'; $purple='#a16bea'; $orange='#ef8438'; $green='#54ad78'
function New-Art($w,$h) { [System.Drawing.Bitmap]::new($w,$h) }
function Color-Art($c) { [System.Drawing.ColorTranslator]::FromHtml($c) }
function Rect-Art($c,$x,$y,$w,$h) {
    $b=[System.Drawing.SolidBrush]::new((Color-Art $c)); $g.FillRectangle($b,$x,$y,$w,$h); $b.Dispose()
}
function Poly-Art($c,$xy) {
    $pts=@(); for($i=0;$i -lt $xy.Count;$i+=2) { $pts += [System.Drawing.Point]::new($xy[$i],$xy[$i+1]) }
    $b=[System.Drawing.SolidBrush]::new((Color-Art $c)); $p=[System.Drawing.Pen]::new((Color-Art $ink),1)
    $g.FillPolygon($b,[System.Drawing.Point[]]$pts); $g.DrawPolygon($p,[System.Drawing.Point[]]$pts); $b.Dispose(); $p.Dispose()
}
function Draw-Art($name,$frame) {
    $bob=@(0,1,0,-1)[$frame%4]
    switch -Regex ($name) {
        'Crystal|Alloy' {
            $c=if($name -eq 'GentooAlloy'){$purple}else{$cyan}
            Poly-Art $c @(4,21,8,9,19,2,25,12,22,24,12,29)
            Poly-Art $blue @(12,28,15,13,19,3,20,15,22,24)
            Rect-Art $light 16 8 2 6
        }
        'Crown|Helmet|Leggings|Chestplate|Robes' {
            $c=if($name -match 'Gentoo'){$purple}elseif($name -match 'Debian'){$orange}else{$cyan}
            if($name -match 'Leggings') {
                Poly-Art $mid @(7,3,25,3,24,27,18,29,16,13,13,29,7,27)
                Rect-Art $c 8 5 16 4
            } elseif($name -match 'Chestplate|Robes') {
                Poly-Art $mid @(8,4,13,3,16,8,20,3,25,5,30,14,24,17,23,28,8,28,8,17,2,14)
                Poly-Art $c @(11,8,16,11,21,8,20,20,12,20)
            } else {
                Poly-Art $c @(4,13,5,7,10,12,14,4,18,12,25,6,28,15,25,24,7,24)
                Rect-Art $dark 8 19 16 4; Rect-Art $light 14 12 4 4
            }
        }
        'Staff|Pickaxe|Repeater' {
            Poly-Art $mid @(3,27,6,30,25,9,22,6)
            if($name -match 'Pickaxe') { Poly-Art $cyan @(10,4,19,2,29,9,30,17,24,11,17,8) }
            elseif($name -match 'Repeater') { Poly-Art $purple @(10,6,19,2,29,5,23,10,17,16,13,13); Rect-Art $gold 15 8 10 2 }
            else { Poly-Art $cyan @(18,7,24,2,30,8,25,15,18,13); Rect-Art $light 23 6 3 4 }
        }
        'Compass' {
            Poly-Art $mid @(16,2,27,8,30,18,23,28,10,28,3,18,6,8)
            Poly-Art $cyan @(19,5,17,17,9,25,13,13)
        }
        'Bolt|Drone' {
            Poly-Art $purple @(17,2,27,8,30,18,23,26,10,27,2,17,6,8)
            Poly-Art $cyan @(9,13,20,7,24,14,18,20,10,20)
            Rect-Art $light 14 12 5 3
        }
        default {
            if($name -eq 'NixMimic') {
                Poly-Art $gold @(3,13,7,7,25,7,29,13,28,27,4,27)
                Rect-Art $dark 5 16 22 3; Rect-Art $cyan 14 14 5 8
            } elseif($name -eq 'PackageSlime') {
                Poly-Art $blue @(3,23,6,15,12,10,21,11,27,16,30,25,22,29,8,28)
                Rect-Art $light 9 16 5 3; Rect-Art $ink 17 20 3 3
            } else {
                Poly-Art $dark @(8,10,13,4,21,4,26,12,25,23,29,28,4,28,8,20)
                Poly-Art $purple @(8,12,16,7,24,12,22,19,10,19)
                Rect-Art $cyan 11 13 4 3; Rect-Art $cyan 19 13 4 3
                Rect-Art $mid (8+$bob) 26 6 4; Rect-Art $mid (19-$bob) 26 6 4
                if($name -match 'King|Guardian') { Poly-Art $gold @(6,8,8,2,13,6,17,1,21,6,27,2,26,10) }
            }
        }
    }
}
function Save-Art($name,$path,$w,$h,$frames) {
    $sheet=New-Art $w ($h*$frames)
    $sg=[System.Drawing.Graphics]::FromImage($sheet)
    for($f=0;$f -lt $frames;$f++) {
        $b=New-Art $w $h
        $script:g=[System.Drawing.Graphics]::FromImage($b)
        $g.ScaleTransform([single]($w/32.0),[single]($h/32.0))
        Draw-Art $name $f
        $g.Dispose(); $sg.DrawImageUnscaled($b,0,($f*$h)); $b.Dispose()
    }
    $sg.Dispose(); $sheet.Save($path,[System.Drawing.Imaging.ImageFormat]::Png); $sheet.Dispose()
}
$assets=@(
    @('Items','NixCrystal',24,24,1),@('Items','NixCrown',32,32,1),@('Items','NixStaff',40,40,1),
    @('Items','NixCompass',24,24,1),@('Items','GitPickaxe',40,40,1),@('Items','GentooAlloy',24,24,1),
    @('Items','GentooRepeater',40,40,1),@('Items','GentooPickaxe',40,40,1),
    @('Items','DebianHelmet',28,28,1),@('Items','DebianChestplate',32,28,1),@('Items','DebianLeggings',24,24,1),
    @('Items','GentooHelmet',28,28,1),@('Items','GentooChestplate',32,28,1),@('Items','GentooLeggings',24,24,1),
    @('Items','NixRobes',32,28,1),@('NPCs','NixOSWizardKing',96,96,1),@('NPCs','NixOSWizardKing_Head_Boss',32,32,1),
    @('NPCs','PackageSlime',32,24,4),@('NPCs','NixGuardian',40,48,4),@('NPCs','NixMimic',40,32,4),
    @('NPCs','MullvadDrone',40,32,4),@('NPCs','MXGuardian',40,48,4),@('NPCs','CompilerDrone',40,32,4),
    @('Tiles','NixCrystalTile',16,16,1),@('Projectiles','NixStaffBolt',20,20,1),@('Projectiles','ProtonHostileBolt',20,20,1)
)
foreach($a in $assets) { Save-Art $a[1] (Join-Path $ModRoot ("Content/{0}/{1}.png" -f $a[0],$a[1])) $a[2] $a[3] $a[4] }
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @"
using System.Drawing;
public static class ArtRecolor {
    public static void Save(string src,string dst,int r,int g,int b) {
        using(var input=new Bitmap(src)) using(var output=new Bitmap(input.Width,input.Height)) {
            for(int y=0;y<input.Height;y++) for(int x=0;x<input.Width;x++) {
                var c=input.GetPixel(x,y); if(c.A==0) continue;
                float l=(c.R*0.30f+c.G*0.59f+c.B*0.11f)/160f;
                output.SetPixel(x,y,Color.FromArgb(c.A,(int)System.Math.Min(255,r*l),(int)System.Math.Min(255,g*l),(int)System.Math.Min(255,b*l)));
            }
            output.Save(dst,System.Drawing.Imaging.ImageFormat.Png);
        }
    }
}
"@
foreach($pair in @(@('Debian',239,132,56),@('Gentoo',161,107,234),@('Nix',65,143,229))) {
    $srcs=@('ArchLinuxHellmet_Head','ArchLinuxChestplate_Body','ArchLinuxLeggings_Legs')
    $names=if($pair[0] -eq 'Nix'){@('','NixRobes_Body','')}else{@("$($pair[0])Helmet_Head","$($pair[0])Chestplate_Body","$($pair[0])Leggings_Legs")}
    for($i=0;$i -lt 3;$i++) {
        if(!$names[$i]) { continue }
        [ArtRecolor]::Save((Join-Path $ModRoot "Content/Items/$($srcs[$i]).png"),(Join-Path $ModRoot "Content/Items/$($names[$i]).png"),$pair[1],$pair[2],$pair[3])
    }
}

# Match the chest tile sheet's alpha for Terraria's smart-cursor highlight.
$source=[System.Drawing.Bitmap]::new((Join-Path $ModRoot 'Content/Tiles/NixChest.png'))
$highlight=[System.Drawing.Bitmap]::new($source.Width,$source.Height)
for($y=0;$y -lt $source.Height;$y++) {
    for($x=0;$x -lt $source.Width;$x++) {
        $a=$source.GetPixel($x,$y).A
        if($a -gt 0) { $highlight.SetPixel($x,$y,[System.Drawing.Color]::FromArgb($a,255,255,255)) }
    }
}
$source.Dispose()
$highlight.Save((Join-Path $ModRoot 'Content/Tiles/NixChest_Highlight.png'),[System.Drawing.Imaging.ImageFormat]::Png)
$highlight.Dispose()
