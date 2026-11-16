@echo off
title Saiyan Backend Server
color 0A
echo ==========================================
echo   SAIYAN BACKEND - KHOI DONG SERVER
echo ==========================================
echo.
echo Dang kiem tra Java...
"C:\Program Files\Java\jdk-21\bin\java.exe" -version 2>&1
echo.
echo Dang khoi dong Spring Boot tren cong 8080...
echo Cho den khi thay dong "Started SaiyanBackendApplication"
echo Nhan Ctrl+C de dung server.
echo.
echo ==========================================

set JAVA_HOME=C:\Program Files\Java\jdk-21
"C:\maven-install\apache-maven-3.9.6\bin\mvn.cmd" spring-boot:run

echo.
echo Server da dung. Nhan phim bat ky de thoat...
pause
