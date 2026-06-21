@echo off
setlocal EnableDelayedExpansion
chcp 65001 >nul
title Levend Landschap - Installatie

echo ============================================
echo   Levend Landschap - Installatie
echo ============================================
echo.
echo Dit script installeert alle benodigde onderdelen
echo om het prototype te kunnen gebruiken.
echo.
echo Zorg dat je verbonden bent met het internet.
echo.
pause

:: ============================================
:: STAP 1: Controleer of het script als administrator wordt uitgevoerd
:: ============================================
echo [1/5] Controleren op beheerdersrechten...
net session >nul 2>&1
if %errorlevel% neq 0 (
    echo.
    echo FOUT: Dit script moet als administrator worden uitgevoerd.
    echo Klik met de rechtermuisknop op install.bat en kies
    echo "Als administrator uitvoeren".
    echo.
    pause
    exit /b 1
)
echo OK
echo.

:: ============================================
:: STAP 2: Installeer Visual C++ Redistributables
:: ============================================
echo [2/5] Visual C++ Redistributables controleren en installeren...
echo Dit is vereist om het prototype te kunnen starten.
echo.

:: Download Visual C++ Redistributable 2015-2022 (x64)
set "VCREDIST_URL=https://aka.ms/vs/17/release/vc_redist.x64.exe"
set "VCREDIST_PATH=%TEMP%\vc_redist.x64.exe"

powershell -Command "& {Invoke-WebRequest -Uri '%VCREDIST_URL%' -OutFile '%VCREDIST_PATH%'}" >nul 2>&1
if exist "%VCREDIST_PATH%" (
    "%VCREDIST_PATH%" /install /quiet /norestart
    echo OK
) else (
    echo WAARSCHUWING: Visual C++ Redistributables konden niet worden gedownload.
    echo Het prototype werkt mogelijk niet correct.
)
echo.

:: ============================================
:: STAP 3: Controleer of Python al geïnstalleerd is
:: ============================================
echo [3/5] Python controleren...

python --version >nul 2>&1
if %errorlevel% equ 0 (
    for /f "tokens=2" %%i in ('python --version 2^>^&1') do set PYTHON_VERSION=%%i
    echo Python !PYTHON_VERSION! is al geïnstalleerd.
    echo OK
    echo.
    goto :install_packages
)

:: Python is niet gevonden, installeer het
echo Python is niet geïnstalleerd. Python 3.13.4 wordt gedownload...
echo Dit kan even duren.
echo.

set "PYTHON_URL=https://www.python.org/ftp/python/3.13.4/python-3.13.4-amd64.exe"
set "PYTHON_INSTALLER=%TEMP%\python-3.13.4-amd64.exe"

powershell -Command "& {Invoke-WebRequest -Uri '%PYTHON_URL%' -OutFile '%PYTHON_INSTALLER%'}" 
if not exist "%PYTHON_INSTALLER%" (
    echo.
    echo FOUT: Python kon niet worden gedownload.
    echo Controleer je internetverbinding en probeer opnieuw.
    echo.
    pause
    exit /b 1
)

echo Python wordt geïnstalleerd...
"%PYTHON_INSTALLER%" /quiet InstallAllUsers=1 PrependPath=1 Include_test=0
if %errorlevel% neq 0 (
    echo.
    echo FOUT: Python installatie mislukt.
    echo Probeer Python handmatig te installeren via https://www.python.org/downloads/
    echo.
    pause
    exit /b 1
)

:: Herlaad PATH zodat Python direct beschikbaar is
call refreshenv >nul 2>&1
set "PATH=%PATH%;C:\Program Files\Python313;C:\Program Files\Python313\Scripts"
echo OK
echo.

:: ============================================
:: STAP 4: Installeer Python packages
:: ============================================
:install_packages
echo [4/5] Python packages installeren (opencv-python en numpy)...
echo.

python -m pip install --upgrade pip --quiet
python -m pip install opencv-python numpy --quiet

if %errorlevel% neq 0 (
    echo.
    echo FOUT: Python packages konden niet worden geïnstalleerd.
    echo Controleer je internetverbinding en probeer opnieuw.
    echo.
    pause
    exit /b 1
)
echo OK
echo.

:: ============================================
:: STAP 5: Maak snelkoppeling op bureaublad
:: ============================================
echo [5/5] Snelkoppeling aanmaken op het bureaublad...

set "SCRIPT_DIR=%~dp0"
set "EXE_PATH=%SCRIPT_DIR%Application\Levend Landschap.exe"
set "SHORTCUT_PATH=%USERPROFILE%\Desktop\Levend Landschap.lnk"

if not exist "%EXE_PATH%" (
    echo.
    echo WAARSCHUWING: LevendLandschap.exe niet gevonden in de Build-map.
    echo Zorg dat de Application-map aanwezig is naast dit installatiebestand.
    echo.
    goto :done
)

powershell -Command "& { $ws = New-Object -ComObject WScript.Shell; $s = $ws.CreateShortcut('%SHORTCUT_PATH%'); $s.TargetPath = '%SCRIPT_DIR%Application\Levend Landschap.exe'; $s.WorkingDirectory = '%SCRIPT_DIR%Application'; $s.Description = 'Levend Landschap'; $s.Save() }"
echo OK
echo.

:: ============================================
:: KLAAR
:: ============================================
:done
echo ============================================
echo   Installatie voltooid!
echo ============================================
echo.
echo Je kunt het prototype nu starten via de
echo snelkoppeling op het bureaublad:
echo "Levend Landschap"
echo.
echo Zorg bij het opstarten dat:
echo  - De camera is aangesloten
echo  - De projector is aangesloten
echo.
pause
exit /b 0
