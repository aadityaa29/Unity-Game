@echo off
echo Building Simple Unity Platformer...

REM Set Unity path (modify this to your Unity installation path)
set UNITY_PATH="C:\Program Files\Unity\Hub\Editor\2022.3.7f1\Editor\Unity.exe"

REM Set project path
set PROJECT_PATH="%~dp0"

REM Set build output path
set BUILD_PATH="%~dp0\Builds\Windows"

REM Create builds directory if it doesn't exist
if not exist "Builds" mkdir Builds
if not exist "Builds\Windows" mkdir "Builds\Windows"

REM Build the project
%UNITY_PATH% -batchmode -quit -projectPath %PROJECT_PATH% -buildWindows64Player "%BUILD_PATH%\SimpleUnityPlatformer.exe"

echo Build complete! Check the Builds\Windows folder for your executable.
pause
