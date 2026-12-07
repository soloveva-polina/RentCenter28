@echo off
cd /d "%~dp0"
cmake -S Hello -B build_hello
if errorlevel 1 goto :eof
cmake --build build_hello --config Release
if errorlevel 1 goto :eof
if exist build_hello\Release\test_cmake.exe (build_hello\Release\test_cmake.exe) else (build_hello\test_cmake.exe)
cmake -S Complex -B build_complex
if errorlevel 1 goto :eof
cmake --build build_complex --config Release
if errorlevel 1 goto :eof
ctest --test-dir build_complex -C Release --output-on-failure
if exist build_complex\complex_app\Release\complex_app.exe (build_complex\complex_app\Release\complex_app.exe) else (build_complex\complex_app\complex_app.exe)

pause
