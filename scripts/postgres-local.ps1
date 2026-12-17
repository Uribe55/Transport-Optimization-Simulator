<#
.SYNOPSIS
    Inicia, detiene o consulta la instancia PostgreSQL local de revisión.

.DESCRIPTION
    Instancia aislada en un puerto no estándar, con los datos en una carpeta
    fuera del repositorio. El script no almacena credenciales: cuando se
    necesiten, se toman de las variables de entorno PGHOST, PGPORT, PGDATABASE,
    PGUSER y PGPASSWORD.

    Valores por omisión de la instancia local de pruebas:
        puerto  55436
        datos   %TEMP%\bd_encomiendas_local\data

.EXAMPLE
    .\scripts\postgres-local.ps1 -Action start

.EXAMPLE
    .\scripts\postgres-local.ps1 -Action stop
#>
param(
    [ValidateSet('start', 'stop', 'status')]
    [string]$Action = 'status',

    [int]$Port = 55436,

    [string]$DataDir = (Join-Path $env:TEMP 'bd_encomiendas_local\data')
)

$ErrorActionPreference = 'Stop'

# Localizar las herramientas de PostgreSQL 17; si no están, usar el PATH.
$pgBin = 'C:\Program Files\PostgreSQL\17\bin'
if (-not (Test-Path (Join-Path $pgBin 'pg_ctl.exe'))) {
    $pgCtl = Get-Command pg_ctl.exe -ErrorAction SilentlyContinue
    if (-not $pgCtl) {
        throw 'No se encontró pg_ctl.exe. Instale PostgreSQL 17 o ajuste $pgBin en este script.'
    }
    $pgBin = Split-Path $pgCtl.Source
}

$pgCtlExe     = Join-Path $pgBin 'pg_ctl.exe'
$pgIsReadyExe = Join-Path $pgBin 'pg_isready.exe'
$logFile      = Join-Path (Split-Path $DataDir) 'postgres.log'

if (-not (Test-Path (Join-Path $DataDir 'PG_VERSION'))) {
    throw "No existe un clúster PostgreSQL en '$DataDir'. Consulte database/README.md para crearlo."
}

switch ($Action) {
    'start' {
        & $pgCtlExe -D $DataDir -o "-p $Port -c listen_addresses=localhost" -l $logFile start
        & $pgIsReadyExe -h localhost -p $Port
    }
    'stop' {
        & $pgCtlExe -D $DataDir stop -m fast
    }
    'status' {
        & $pgCtlExe -D $DataDir status
        & $pgIsReadyExe -h localhost -p $Port
    }
}
