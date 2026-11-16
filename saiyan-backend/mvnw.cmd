@REM ============================================================
@REM Maven Wrapper cho Windows — Saiyan Backend
@REM Cách dùng: mvnw.cmd spring-boot:run
@REM ============================================================
@echo off
setlocal

@REM --- Maven đã cài tại C:\maven-install ---
set MAVEN_LOCAL=C:\maven-install\apache-maven-3.9.6\bin\mvn.cmd

if exist "%MAVEN_LOCAL%" (
    "%MAVEN_LOCAL%" %*
    exit /b %ERRORLEVEL%
)

@REM --- Fallback: tải Maven nếu chưa có ---
set MAVEN_VERSION=3.9.6
set MAVEN_DIR=%USERPROFILE%\.m2\wrapper\dists\apache-maven-%MAVEN_VERSION%
set MAVEN_EXE=%MAVEN_DIR%\apache-maven-%MAVEN_VERSION%\bin\mvn.cmd

if not exist "%MAVEN_EXE%" (
    echo Maven chua co, dang tai ve tu archive.apache.org...
    mkdir "%MAVEN_DIR%" 2>nul
    powershell -Command "$ProgressPreference='SilentlyContinue'; Invoke-WebRequest -Uri 'https://archive.apache.org/dist/maven/maven-3/%MAVEN_VERSION%/binaries/apache-maven-%MAVEN_VERSION%-bin.zip' -OutFile '%MAVEN_DIR%\maven.zip' -UseBasicParsing"
    powershell -Command "Expand-Archive -Path '%MAVEN_DIR%\maven.zip' -DestinationPath '%MAVEN_DIR%' -Force"
    del "%MAVEN_DIR%\maven.zip" 2>nul
    echo Maven da tai xong!
)

"%MAVEN_EXE%" %*
endlocal
