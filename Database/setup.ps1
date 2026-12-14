# Creates MeetingsDb on LocalDB and loads the demo data. Requires sqlcmd.
param([string]$Server = "(localdb)\ProjectModels")
$ErrorActionPreference = "Stop"
foreach ($f in "01_create_database.sql","02_create_tables.sql","03_constraints_indexes.sql","04_seed_data.sql","05_countries.sql","06_fandom_admin.sql","07_tickets_reviews_moderation.sql") {
    Write-Host "== $f"
    sqlcmd -S $Server -E -I -b -f 65001 -i (Join-Path $PSScriptRoot $f)
    if ($LASTEXITCODE -ne 0) { throw "Failed: $f" }
}
Write-Host "Done."
