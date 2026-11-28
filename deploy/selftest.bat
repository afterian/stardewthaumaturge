@echo off
rem In-game play-test: double-click this file.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0selftest.ps1" %*
pause
