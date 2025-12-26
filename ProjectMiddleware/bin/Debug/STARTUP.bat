@echo off


cd /d "C:\Users\xXRazvanXx\Desktop\MiddleWare\ProjectMiddleware\ActiveMQ\apache-activemq-6.1.7\bin"
start "" activemq start

timeout /t 10 /nobreak

cd /d "C:\Users\xXRazvanXx\Desktop\MiddleWare\ActiveMqMock\bin\Debug\net9.0"
start "Mocker Window" dotnet ActiveMqMock.dll

start "" "C:\Users\xXRazvanXx\Desktop\MiddleWare\Cache\bin\Debug\Cache.exe"
timeout /t 1 /nobreak
start "" "C:\Users\xXRazvanXx\Desktop\MiddleWare\ProjectMiddleware\bin\Debug\ProjectMiddleware.exe"

cd /d "C:\Users\xXRazvanXx\Desktop\MiddleWare\ProjectMiddleware"

py -m http.server 5500

