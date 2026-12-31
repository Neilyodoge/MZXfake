@echo off
setlocal
set "editor=D:\other\unityhub\UnityEditor\Editor\Unity.exe"
if not exist "%editor%" (echo Unity 2022.3.62f3c1 Editor was not found. & exit /b 1)
start "" "%editor%" -projectPath "%~dp0." -executeMethod MZX.Native.EditorPort.NativeSceneSwitchCheck.OpenEntry

