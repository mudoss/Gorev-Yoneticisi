@echo off
chcp 65001 >nul
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0setup-olustur.ps1"
if errorlevel 1 (
    echo Kurulum derlemesi basarisiz.
) else (
    echo.
    echo Tamamlandi.
)
pause
