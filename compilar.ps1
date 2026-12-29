$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$c="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $c /nologo /target:winexe /optimize+ /win32icon:Fonte\Falha.ico /out:Falha.exe Launcher\Inicio.cs
if($LASTEXITCODE -ne 0){throw 'Inicio'}
& $c /nologo /target:winexe /optimize+ /r:System.IO.Compression.dll /win32icon:Fonte\Falha.ico /out:Jogo.exe Fonte\*.cs
if($LASTEXITCODE -ne 0){throw 'Jogo'}
python empacotar.py
if($LASTEXITCODE -ne 0){throw 'Pacotes'}
