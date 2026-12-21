@echo off
set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe

echo ====================================================
echo Generating App Icon for CrosshairWhiz by whiz kid...
echo ====================================================
%CSC% /nologo /target:exe /out:GenerateIcon.exe src\GenerateIcon.cs
if exist GenerateIcon.exe (
    GenerateIcon.exe
    del GenerateIcon.exe
)

echo.
echo ====================================================
echo Building CrosshairWhiz Application by whiz kid...
echo ====================================================
%CSC% /nologo /target:winexe /win32icon:app.ico /out:CrosshairWhiz.exe src\Win32Api.cs src\CrosshairStyle.cs src\AppSettings.cs src\LanguageManager.cs src\CrosshairForm.cs src\LayeredSurface.cs src\SettingsForm.cs src\Program.cs
if errorlevel 1 (
    echo BUILD FAILED!
    exit /b 1
)

echo.
echo ====================================================
echo Building Setup_CrosshairWhiz.exe Installer...
echo ====================================================
%CSC% /nologo /target:winexe /win32icon:app.ico /out:Setup_CrosshairWhiz.exe src\SetupProgram.cs
if errorlevel 1 (
    echo INSTALLER BUILD FAILED!
    exit /b 1
)

echo.
echo Updating installed copy in LocalAppData...
if not exist "%LOCALAPPDATA%\CrosshairWhiz" mkdir "%LOCALAPPDATA%\CrosshairWhiz"
copy /Y CrosshairWhiz.exe "%LOCALAPPDATA%\CrosshairWhiz\CrosshairWhiz.exe" >NUL

echo.
echo ====================================================
echo BUILD SUCCESSFUL FOR CROSSHAIRWHIZ BY WHIZ KID!
echo 1. CrosshairWhiz.exe (Application)
echo 2. Setup_CrosshairWhiz.exe (Windows Installer Wizard)
echo ====================================================
