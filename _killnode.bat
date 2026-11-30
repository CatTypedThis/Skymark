@echo off
echo === Finding and killing node processes ===
for /f "tokens=5" %%a in ('netstat -aon ^| findstr ":3000" ^| findstr "LISTENING"') do (
    echo Killing PID %%a
    taskkill /F /PID %%a /T
)
echo === Remaining node processes ===
tasklist /FI "IMAGENAME eq node.exe" 2>nul | findstr "node.exe"
if errorlevel 1 echo NONE
echo === Port 3000 status ===
netstat -aon | findstr ":3000"
echo DONE
