param([string]$Sdk)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
if (!$Sdk) {
 $Sdk = "$PSScriptRoot\.sdk"
 if (!(Test-Path $Sdk)) {
  Invoke-WebRequest 'https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/1.0.2903.40/microsoft.web.webview2.1.0.2903.40.nupkg' -OutFile sdk.zip
  if ((Get-FileHash sdk.zip).Hash -ne 'EF128016DD1E51C59178C827ED5B8AA3322C57AFA8675D930F8109505542AD74'){throw 'SDK hash mismatch'}
  Expand-Archive sdk.zip -DestinationPath $Sdk
 }
}
$lib="$Sdk\lib\net462\Microsoft.Web.WebView2"
$flags=@('/nologo','/target:winexe','/platform:x64','/optimize+','/win32icon:app.ico','/win32manifest:app.manifest','/out:Zhixu.exe','/resource:index.html,index.html',"/resource:$Sdk\runtimes\win-x64\native\WebView2Loader.dll,WebView2Loader.dll")
foreach($part in 'WinForms','Core'){
 $flags+="/reference:$lib.$part.dll"
 $flags+="/resource:$lib.$part.dll,Microsoft.Web.WebView2.$part.dll"
}
Get-ChildItem licenses -File | ForEach-Object { $flags+="/resource:$($_.FullName),$($_.Name)" }
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" @flags App.cs
if($LASTEXITCODE){throw 'Build failed'}

