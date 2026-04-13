# Default: HTTPS API (matches bhojanbandhu-app environment.apiBaseUrl https://localhost:7046).
# Run in one terminal, then `ionic serve` / `ng serve` in another.
Set-Location $PSScriptRoot
Write-Host "Starting Food-Backend (https://localhost:7046)..." -ForegroundColor Cyan
dotnet run --launch-profile https
