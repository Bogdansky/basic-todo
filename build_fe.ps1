$ErrorActionPreference = "Stop"

Push-Location $PSScriptRoot
try {
    dotnet restore .\Frontend\Frontend.csproj
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

    dotnet build .\Frontend\Frontend.csproj --no-restore
    exit $LASTEXITCODE
}
finally {
    Pop-Location
}
