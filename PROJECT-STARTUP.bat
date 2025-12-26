@echo off

start "ActiveMq" activemq start
echo Waiting 10s for ActiveMQ...
timeout /t 10 /nobreak >nul

start "Mocker Window" /D "%~dp0ActiveMqMock\bin\Debug\net9.0" dotnet ActiveMqMock.dll

start "Cache Server" /D "%~dp0Cache\bin\Debug" Cache.exe
timeout /t 2 /nobreak >nul

start "Middleware Server" /D "%~dp0ProjectMiddleware\bin\Debug" ProjectMiddleware.exe
timeout /t 2 /nobreak >nul

cd /d "%~dp0ProjectMiddleware"
start "Frontend Web Server" cmd /k "py -m http.server 5500"

echo Go to http://localhost:5500
pause