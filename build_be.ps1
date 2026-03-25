$ErrorActionPreference = "Stop"

Push-Location $PSScriptRoot
try {
    dotnet restore .\Backend\Backend.csproj
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

    dotnet build .\Backend\Backend.csproj --no-restore
    exit $LASTEXITCODE
}
finally {
    Pop-Location
}
