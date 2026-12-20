param([string]$IdentityName,[string]$Publisher,[string]$PublisherDisplayName,[string]$DisplayName,[string]$Version="1.0.0.0")
$ErrorActionPreference="Stop"
Set-Location "$PSScriptRoot/.."
$dir = "build/store"
$stage = "$dir/stage"
if(Test-Path $dir){throw 'Use a clean checkout or move build/store before rebuilding.'}
New-Item -ItemType Directory "$stage/Assets" | Out-Null
[xml]$xml=Get-Content store/AppxManifest.xml -Raw
$pkg=$xml.Package
$mode="Preview"
if($IdentityName -or $Publisher -or $PublisherDisplayName -or $DisplayName){
  if(!$IdentityName -or !$Publisher -or !$PublisherDisplayName -or !$DisplayName){throw 'Supply all Partner Center identity fields together.'}
  $pkg.Identity.Name=$IdentityName
  $pkg.Identity.Publisher=$Publisher
  $pkg.Properties.PublisherDisplayName=$PublisherDisplayName
  $pkg.Properties.DisplayName=$DisplayName
  $pkg.Applications.Application.VisualElements.DisplayName=$DisplayName
  $mode="Store"
}
if($Version -notmatch '^[1-9]\d*\.\d+\.\d+\.0$'){throw 'Use major.minor.build.0 with positive major.'}
$pkg.Identity.Version=$Version
$xml.Save((Join-Path $PWD "$stage/AppxManifest.xml"))
Copy-Item LICENSE,CREDITS.md,art/Liberation-LICENSE.txt $stage
Add-Type -AssemblyName System.Drawing
foreach($item in @{StoreLogo=50;Tile=150;App=44}.GetEnumerator()){
  $n=$item.Value
  $bmp=[Drawing.Bitmap]::new($n,$n)
  $g=[Drawing.Graphics]::FromImage($bmp)
  $g.SmoothingMode='AntiAlias'
  $g.ScaleTransform($n/150.0,$n/150.0)
  $g.Clear([Drawing.Color]::FromArgb(9,15,27))
  foreach($d in @(-1,1)){
    $g.ResetTransform()
    $g.ScaleTransform($n/150.0,$n/150.0)
    $g.TranslateTransform(75,75)
    $g.RotateTransform($d*43)
    $pen=[Drawing.Pen]::new([Drawing.Color]::FromArgb(170,205,240),5)
    $g.DrawLine($pen,0,-55,0,-25)
    $g.DrawLine($pen,-13,-28,13,-28)
    $g.FillPolygon([Drawing.Brushes]::White,[Drawing.Point[]]@([Drawing.Point]::new(-8,-22),[Drawing.Point]::new(8,-22),[Drawing.Point]::new(0,59)))
    $pen.Dispose()
  }
  $bmp.Save((Join-Path $PWD "$stage/Assets/$($item.Key).png"),[Drawing.Imaging.ImageFormat]::Png)
  $g.Dispose();$bmp.Dispose()
}
$vs=& "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -products '*' -find 'MSBuild\Current\Bin\Roslyn\csc.exe' | Select-Object -First 1
if(!$vs){throw 'Roslyn not found'}
& $vs /nologo /target:winexe /platform:x64 /define:STORE /deterministic "/out:$stage/Nailmates.exe" /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.IO.Compression.dll /r:System.Web.Extensions.dll /resource:build/SharedBoss/SharedBoss.dll,SharedBoss.dll /resource:installer/vault.png,vault.png /resource:installer/nail.cur,nail.cur /resource:installer/nail-active.cur,nail-active.cur installer/Setup.cs installer/Manage.cs installer/Window.cs
if($LASTEXITCODE){throw 'Compilation failed'}
$sdk=Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\bin\*\x64\makeappx.exe"|Sort-Object FullName -Descending|Select-Object -First 1
$out="$dir/Nailmates-$mode-$Version-x64.msix"
& $sdk.FullName pack /d $stage /p $out /h SHA256
if($LASTEXITCODE){throw 'Packaging failed'}
& $sdk.FullName unpack /p $out /d "$dir/unpacked"
if($LASTEXITCODE){throw 'Unpack failed'}
Get-ChildItem $stage -File -Recurse | ForEach-Object {
  $rel=[IO.Path]::GetRelativePath((Resolve-Path $stage).Path,$_.FullName)
  if((Get-FileHash $_.FullName).Hash -ne (Get-FileHash "$dir/unpacked/$rel").Hash){throw "Mismatch $rel"}
}
(Get-FileHash $out).Hash.ToLower()+"  "+(Split-Path $out -Leaf) | Set-Content "$out.sha256" -Encoding ascii
