$ErrorActionPreference='Stop'
Push-Location "$PSScriptRoot\.."
$old=$env:BAROTRAUMA_DIR
try {
 $game=& .\bin\Check.exe
 if($LASTEXITCODE -or !$game){throw 'No supported installation'}
 $fixture=Join-Path $pwd ('bin\compat '+[guid]::NewGuid().ToString('N')+' 航行')
 New-Item -ItemType Directory -Path $fixture|Out-Null
 function Assert-Install([bool]$ok,[string]$label,[string]$path){
  $answer=& .\bin\Check.exe $path
  if(($LASTEXITCODE -eq 0) -ne $ok){throw "$label failed $answer"}
  Write-Output "PASS $label"
 }
 Assert-Install $true 'supported directory' $game
 Assert-Install $false 'missing executable' $fixture
 New-Item -ItemType File "$fixture\Barotrauma.exe"|Out-Null
 Assert-Install $false 'missing assemblies' $fixture
 New-Item -ItemType Directory -Path "$fixture\Content\Items","$fixture\Content\Texts\English","$fixture\Content\Texts\SimplifiedChinese"|Out-Null
 New-Item -ItemType File "$fixture\BarotraumaCore.dll","$fixture\Barotrauma.dll"|Out-Null
 Assert-Install $false 'missing manifest' $fixture
 New-Item -ItemType Directory "$fixture\Content\ContentPackages"|Out-Null
 New-Item -ItemType File "$fixture\Content\ContentPackages\Vanilla.xml"|Out-Null
 Assert-Install $false 'malformed assembly' $fixture
 Copy-Item bin\zh\DiveBridge.dll "$fixture\Barotrauma.dll" -Force
 Assert-Install $false 'unsupported game version' $fixture
 Copy-Item -LiteralPath "$game\Barotrauma.dll" -Destination "$fixture\Barotrauma.dll" -Force
 Assert-Install $false 'invalid core' $fixture
 Copy-Item -LiteralPath "$game\BarotraumaCore.dll" -Destination "$fixture\BarotraumaCore.dll" -Force
 Assert-Install $false 'empty game files' $fixture
 'test stub'|Set-Content "$fixture\Barotrauma.exe"
 '<contentpackage />'|Set-Content "$fixture\Content\ContentPackages\Vanilla.xml"
 Assert-Install $false 'missing language files' $fixture
 foreach($lang in 'English','SimplifiedChinese'){'<infotexts />'|Set-Content "$fixture\Content\Texts\$lang\Vanilla.xml"}
 Assert-Install $true 'Unicode folder with spaces, metadata check only' $fixture
 $env:BAROTRAUMA_DIR=$fixture
 $mapped=& .\bin\Check.exe
 if($LASTEXITCODE -or $mapped -ne $fixture){throw 'Unicode environment override'}
 'PASS environment override'
 foreach($lang in 'zh','en'){
  foreach($module in 'EuropaMate.exe','Guide.exe','DiveBridge.dll'){
   $path=(Resolve-Path "bin\$lang\$module").Path
   if([Reflection.AssemblyName]::GetAssemblyName($path).Version.ToString() -ne '13.1.0.0'){throw $module}
  }
  "PASS $lang module versions"
 }
 foreach($file in 'guide.en'){
  $lines=Get-Content "src/$file.txt"|Where-Object {$_.Trim()}
  if(($lines|Where-Object {$_ -match '\p{IsCJKUnifiedIdeographs}'}) -or $lines.Count -ne 157){throw $file}
  "PASS $file $($lines.Count) entries"
 }
 foreach($file in Get-ChildItem bin/translated/*.cs|Where-Object BaseName -ne 'Install'){
  if([IO.File]::ReadAllText($file.FullName) -match '\p{IsCJKUnifiedIdeographs}'){throw $file.Name}
 }
 'PASS English program scan, except bilingual installation diagnostics'
}finally{
 $env:BAROTRAUMA_DIR=$old
 if($fixture -and (Test-Path -LiteralPath $fixture)){
  $actual=(Resolve-Path -LiteralPath $fixture).Path
  if((Split-Path $actual) -eq "$pwd\bin" -and (Split-Path $actual -Leaf) -match '^compat [0-9a-f]{32} 航行$' -and $actual -eq $fixture -and !(Get-ChildItem -LiteralPath $actual -Force -Recurse -Attributes ReparsePoint)){
   Remove-Item -LiteralPath $actual -Recurse -Force
  }
 }
 Pop-Location
}

