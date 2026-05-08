# Build and publish the WPF application (Release)
# Requires MSBuild in PATH (from Visual Studio Developer Command Prompt) or specify path to msbuild.exe

$solution = "D:\C#\QuanAoSHOP\QuanAoSHOP.csproj"
$configuration = "Release"
$output = "D:\C#\QuanAoSHOP\publish"

Write-Host "Building solution..."
& msbuild $solution /t:Rebuild /p:Configuration=$configuration /v:m

if ($LASTEXITCODE -ne 0) {
    Write-Error "Build failed."
    exit $LASTEXITCODE
}

Write-Host "Copying files to publish folder: $output"
if (!(Test-Path $output)) { New-Item -ItemType Directory -Path $output | Out-Null }

# Copy build output
$binPath = "D:\C#\QuanAoSHOP\bin\$configuration"
if (Test-Path $binPath) {
    Copy-Item -Path (Join-Path $binPath "*") -Destination $output -Recurse -Force
    Write-Host "Publish completed to $output"
} else {
    Write-Error "Build output not found at $binPath"
}
