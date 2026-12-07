$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
function Run-CMake { & cmake @args; if ($LASTEXITCODE -ne 0) { throw 'CMake failed' } }
$version = '4.12.0'
$src = Join-Path $PWD "opencv-$version"
$build = Join-Path $PWD 'opencv_build'
$install = Join-Path $build 'install'
if (!(Test-Path "$src/CMakeLists.txt")) {
    if (!(Test-Path opencv.zip)) { Invoke-WebRequest -UseBasicParsing "https://github.com/opencv/opencv/archive/refs/tags/$version.zip" -OutFile opencv.zip }
    Expand-Archive opencv.zip -DestinationPath . -Force
}
Run-CMake -S $src -B $build "-DCMAKE_INSTALL_PREFIX=$install" '-DBUILD_LIST=core,imgproc,imgcodecs,objdetect,highgui' '-DBUILD_TESTS=OFF' '-DBUILD_PERF_TESTS=OFF' '-DBUILD_EXAMPLES=OFF' '-DBUILD_opencv_apps=OFF' '-DBUILD_JAVA=OFF' '-DBUILD_opencv_python3=OFF' '-DWITH_IPP=OFF' '-DWITH_FFMPEG=OFF' '-DWITH_OPENCL=OFF' '-DWITH_ITT=OFF' '-DBUILD_SHARED_LIBS=OFF'
Run-CMake --build $build --config Release --parallel 2
Run-CMake --install $build --config Release
Run-CMake -S . -B app_build "-DOpenCV_DIR=$install"
Run-CMake --build app_build --config Release
$exe = Get-ChildItem app_build -Filter face_detection.exe -Recurse | Select-Object -First 1
if (!$exe) { throw 'Executable not found' }
& $exe.FullName photo.jpg haarcascade_frontalface_alt2.xml result_cpp.jpg
if ($LASTEXITCODE -ne 0) { throw 'Face detection failed' }
Invoke-Item result_cpp.jpg
