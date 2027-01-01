param([string]$GameDir=$env:BAROTRAUMA_DIR,[switch]$Mock,[ValidateSet("zh","en")][string]$MockLanguage="zh")
$ErrorActionPreference='Stop'
if(!$IsWindows -or $PSVersionTable.PSVersion.Major -lt 7){throw 'Windows + PowerShell 7 required'}
Push-Location $PSScriptRoot
try {
 $compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
 if(!(Test-Path $compiler)){throw '.NET Framework x64 compiler missing'}
 New-Item -ItemType Directory bin -Force|Out-Null
 function Compile-App {
  & $compiler /nologo /codepage:65001 /platform:x64 @args
  if($LASTEXITCODE){throw 'Compilation failed'}
 }
 Compile-App /out:bin\Check.exe src\Install.cs tests\Check.cs
 if($GameDir){$GameDir=(Resolve-Path -LiteralPath $GameDir).Path}
 $g=(& .\bin\Check.exe $GameDir)
 if($LASTEXITCODE){throw ($g -join ' ')}
 Write-Host 'Game files OK / 1.15.41.0'
 . .\translate.ps1
 Export-EnglishSources
 foreach($app in 'EuropaMate','Guide'){
  Compile-App /target:winexe /win32icon:src\Dive11.ico "/out:bin\$app.exe" src\Install.cs tests\Router.cs
 }
 foreach($lang in 'zh','en'){
  $folder=if($lang -eq 'en'){'bin\translated'}else{'src'}
  $dest="bin\$lang"
  New-Item -ItemType Directory $dest -Force|Out-Null
  $guide=if($lang -eq 'en'){'guide.en'}else{'guide90'}

  $main=Get-ChildItem src\*.cs|Where-Object BaseName -notin 'Bridge90','Guide90'|ForEach-Object {Join-Path $folder $_.Name}
  $shared=@('/target:winexe','/win32icon:src\Dive11.ico','/resource:src\Dive11.ico,dive.ico',"/resource:src\$guide.txt,guide")
  Compile-App @shared "/out:$dest\EuropaMate.exe" @main
  $manual='Install','LocalStats','Guide90','Guide11','Manual90','Fleet','Wiki','WindowFit'|ForEach-Object {"$folder\$_.cs"}
  Compile-App @shared "/out:$dest\Guide.exe" @manual
 }
function Build-DiveModule($name,$src,$out,$extra,$kind='DynamicallyLinkedLibrary'){
$libs=@('System.Private.CoreLib','System.Runtime','System.Linq','System.Collections','System.Threading','System.Threading.Thread','System.Console','System.Xml.XDocument','System.Private.Xml.Linq','System.Xml.ReaderWriter','System.Private.Xml','System.Runtime.InteropServices','System.IO.MemoryMappedFiles','System.Runtime.Extensions')+$extra
$refs=[Microsoft.CodeAnalysis.MetadataReference[]]($libs | ForEach-Object {[Microsoft.CodeAnalysis.MetadataReference]::CreateFromFile("$g\$_.dll")})
$tree=[Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText((Get-Content -Raw $src))
$opts=[Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions]::new([Microsoft.CodeAnalysis.OutputKind]$kind)
$trees=@($tree);if($name -eq "Barotrauma"){$trees+=[Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText((Get-Content $mockBridge -Raw))};$comp=[Microsoft.CodeAnalysis.CSharp.CSharpCompilation]::Create($name,[Microsoft.CodeAnalysis.SyntaxTree[]]$trees,$refs,$opts)
$stream=[IO.File]::Create("$pwd\$out")
try{$res=$comp.Emit($stream);$res.Diagnostics | ForEach-Object {$_.ToString()};if(!$res.Success){throw 'compile failed'}}finally{$stream.Dispose()}
}
Build-DiveModule 'DiveBridge' 'src\Bridge90.cs' 'bin\zh\DiveBridge.dll' @('Barotrauma','BarotraumaCore','netstandard','XNATypes','System.Collections.Immutable','MonoGame.Framework.Windows.NetStandard','Farseer.NetStandard')
Build-DiveModule 'DiveBridge' 'bin\translated\Bridge90.cs' 'bin\en\DiveBridge.dll' @('Barotrauma','BarotraumaCore','netstandard','XNATypes','System.Collections.Immutable','MonoGame.Framework.Windows.NetStandard','Farseer.NetStandard')
if($Mock){
New-Item -ItemType Directory bin\mock -Force | Out-Null
New-Item -ItemType Directory bin/mock/Content/Talents -Force | Out-Null
'<TalentTrees><TalentTree jobidentifier="captain"><TalentOption identifier="testtalent"/></TalentTree></TalentTrees>' | Set-Content bin/mock/Content/Talents/TalentTrees.xml
$core=Join-Path $g 'BarotraumaCore.dll'
$dep='bin\mock\BarotraumaCore.dll'
if(!(Test-Path $dep) -or (Get-FileHash $core).Hash -ne (Get-FileHash $dep).Hash){Copy-Item -LiteralPath $core -Destination $dep -Force}
$mockBridge='src\Bridge90.cs'
$fake='tests\Fake90.cs'
if($MockLanguage -eq 'en'){
 $mockBridge='bin\translated\Bridge90.cs'
 $fake='bin\mock\FakeEN.cs'
 (Get-Content tests\Fake90.cs -Raw).Replace('进行中','Active mission').Replace('对方阵营潜艇','Rival submarine').Replace('破口','Breach')|Set-Content $fake
}
Build-DiveModule 'Barotrauma' $fake 'bin\mock\Barotrauma.dll' @('BarotraumaCore') 'ConsoleApplication'
'{"runtimeOptions":{"tfm":"net10.0","framework":{"name":"Microsoft.NETCore.App","version":"10.0.0"}}}' | Set-Content bin\mock\Barotrauma.runtimeconfig.json
$id="Local\Dive_"+[guid]::NewGuid().ToString('N')
$map=[IO.MemoryMappedFiles.MemoryMappedFile]::CreateNew($id,5439488)
try{
$info=[Diagnostics.ProcessStartInfo]::new('dotnet',"bin\mock\Barotrauma.dll $id")
$info.WorkingDirectory=$PSScriptRoot;$info.UseShellExecute=$false
$info.Environment.Remove("DOTNET_STARTUP_HOOKS")|Out-Null
$info.Environment['DIVE_PANEL_ID']=$id
$info.RedirectStandardOutput=$true;$p=[Diagnostics.Process]::Start($info);$output12=$p.StandardOutput.ReadToEndAsync()
while(!$p.WaitForExit(200)){$view=$map.CreateViewAccessor();if($view.ReadInt32(4) -ne -1 -and $view.ReadInt32(64) -eq 0){$view.Write(4,[int](Get-Random -Maximum 1000000))};$view.Dispose()}
$output12.Result | Set-Content "bin\mock-$MockLanguage.log";if($p.ExitCode -ne 0){throw "Mock failed with exit code $($p.ExitCode)"}
}finally{$map.Dispose()}
 Get-Content "bin\mock-$MockLanguage.log"|Select-String 'PASS'
}
}finally{Pop-Location}


