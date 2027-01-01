$ErrorActionPreference='Stop'
Push-Location "$PSScriptRoot\.."
try{
 & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /out:bin\PanelCheck.exe tests\Smoke.cs
 if($LASTEXITCODE){throw 'Smoke compile failed'}
 foreach($lang in '--en','--zh'){
  & .\bin\PanelCheck.exe $lang
  if($LASTEXITCODE){throw "Smoke failed $lang"}
 }
}finally{Pop-Location}

