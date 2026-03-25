$ErrorActionPreference = "Stop"

Push-Location $PSScriptRoot
try {
    $backend = Start-Process powershell -ArgumentList '-NoExit', '-Command', "Set-Location '$PSScriptRoot'; dotnet run --project .\Backend\Backend.csproj --launch-profile http" -PassThru
    $frontend = Start-Process powershell -ArgumentList '-NoExit', '-Command', "Set-Location '$PSScriptRoot'; dotnet run --project .\Frontend\Frontend.csproj --launch-profile http" -PassThru

    Write-Host "Backend starting at http://localhost:5288"
    Write-Host "Frontend starting at http://localhost:5149"
    Write-Host "Backend process id: $($backend.Id)"
    Write-Host "Frontend process id: $($frontend.Id)"
}
finally {
    Pop-Location
}
