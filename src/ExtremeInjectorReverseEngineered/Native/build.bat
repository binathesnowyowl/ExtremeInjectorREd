@echo off
setlocal
call "C:\Program Files\Microsoft Visual Studio\18\Community\VC\Auxiliary\Build\vcvars64.bat"
if errorlevel 1 exit /b 1
cd /d "%~dp0"
cl /nologo /LD /O2 /W3 /MT /DUNICODE /D_UNICODE TiElevate.c /link /OUT:TiElevate.dll advapi32.lib kernel32.lib user32.lib wtsapi32.lib /MACHINE:X64
endlocal
