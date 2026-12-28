param($Out = "$PSScriptRoot\Y44wControl.exe")
$fw = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$src = "$PSScriptRoot\src"
& "$fw\csc.exe" /nologo /codepage:65001 /target:winexe /platform:x64 /optimize+ /warn:4 `
    "/out:$Out" "/win32manifest:$src\app.manifest" "/win32icon:$src\app.ico" `
    "/lib:$fw\WPF" /r:PresentationFramework.dll /r:PresentationCore.dll /r:WindowsBase.dll /r:"$fw\System.Xaml.dll" `
    "$src\Y44wControl.cs" "$src\MainWindow.cs" "$src\Motion.cs" "$src\Arrange.cs" "$src\Lang.cs"
exit $LASTEXITCODE
