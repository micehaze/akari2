# Starts a local static server for the prototype at http://localhost:5080
param([int]$Port = 5080)
$ErrorActionPreference = "Stop"
$py = Get-Command python -ErrorAction SilentlyContinue
if (-not $py) { throw "Python 3 not found. Install it from https://www.python.org/downloads/ and reopen PowerShell." }
Set-Location $PSScriptRoot
Start-Process "http://localhost:$Port"
python -m http.server $Port
