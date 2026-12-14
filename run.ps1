# First run: creates the database, loads demo data, starts the site at http://localhost:5080
# Later runs: pass -SkipDb to keep your data out of the setup step.
param([switch]$SkipDb, [string]$Server = "(localdb)\ProjectModels")
$ErrorActionPreference = "Stop"
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) { throw "Install the .NET 10 SDK first: https://dotnet.microsoft.com/download" }
if (-not $SkipDb) {
    if (-not (Get-Command sqlcmd -ErrorAction SilentlyContinue)) { throw "sqlcmd not found. Install SQL Server command line tools, or Visual Studio with LocalDB." }
    & (Join-Path $PSScriptRoot "Database/setup.ps1") -Server $Server
}
Set-Location (Join-Path $PSScriptRoot "src/Meetings")
dotnet run
