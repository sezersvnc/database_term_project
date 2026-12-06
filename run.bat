@echo off
chcp 65001 >nul
cd /d "%~dp0"
call :main > "%~dp0run.log" 2>&1
echo Bitti. Ayrintilar icin run.log dosyasina bakin.
pause
exit /b

:main
set DBID=0
for /f "usebackq" %%i in (`sqlcmd -S localhost -E -C -h -1 -W -Q "SET NOCOUNT ON; SELECT ISNULL(DB_ID('RentalCarDB'),0)"`) do set DBID=%%i
if "%DBID%"=="0" (
  echo === Veritabani kuruluyor ^(RentalCarDB^) ===
  cd /d "%~dp0sql"
  sqlcmd -S localhost -E -C -f 65001 -b -i 00_run_all.sql
  if errorlevel 1 ( echo VERITABANI KURULUMU HATA VERDI & exit /b 1 )
) else (
  echo === RentalCarDB zaten var, kurulum atlandi ===
)
echo === Uygulama baslatiliyor: http://localhost:5028 ===
cd /d "%~dp0RentalCarApp"
start "" /min cmd /c "timeout /t 20 >nul & start http://localhost:5028"
dotnet run --launch-profile http
exit /b
