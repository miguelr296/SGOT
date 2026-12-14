#Requires -Version 5.1
<#
.SYNOPSIS
    Crea las etiquetas y las 8 tarjetas del Sprint 1 (S1-01..S1-08) como Issues de GitHub.

.DESCRIPTION
    Lee el contenido de docs/plan/kanban.md seccion 7 y lo convierte en Issues con el
    cuerpo de la plantilla de la seccion 6.3. Es idempotente: si un Issue con el mismo
    titulo ya existe, lo omite y reutiliza su numero.

    Dependencias: GitHub CLI (gh) instalado y autenticado (gh auth login).

    NO crea el tablero de GitHub Projects ni fija los limites WIP: eso se hace en la
    interfaz (docs/plan/kanban.md 6.2.1, pasos 1 a 4).

.PARAMETER Repo
    Repositorio destino en formato propietario/nombre. Si se omite, usa el del directorio actual.

.PARAMETER DryRun
    Muestra las tarjetas que se crearian sin crear nada.

.EXAMPLE
    pwsh -File scripts/crear-tarjetas-s1.ps1 -DryRun
    pwsh -File scripts/crear-tarjetas-s1.ps1

.NOTES
    Tras ejecutarlo, anota la tabla ID -> #numero en docs/plan/kanban.md seccion 7
    (el numero de Issue no coincide con el ID de la tarjeta).
#>
[CmdletBinding()]
param(
    [string]$Repo = "",
    [switch]$DryRun,
    [switch]$ActualizarCuerpos
)

$ErrorActionPreference = 'Stop'

# --- Etiquetas del repositorio (docs/plan/kanban.md 6.2.1, paso 6) -------------------
$Etiquetas = @(
    @{ Nombre = 'codigo';        Color = '1D76DB'; Descripcion = 'Entidades, EF Core y codigo' }
    @{ Nombre = 'pruebas';       Color = '0E8A16'; Descripcion = 'Pruebas automatizadas y verificacion' }
    @{ Nombre = 'docs';          Color = '0075CA'; Descripcion = 'Documentacion y decisiones' }
    @{ Nombre = 'configuracion'; Color = '5319E7'; Descripcion = 'Repo, tablero, despliegue y entorno' }
    @{ Nombre = 'riesgo';        Color = 'B60205'; Descripcion = 'Control de riesgo (Rnn)' }
)

# --- Tarjetas del Sprint 1 (docs/plan/kanban.md seccion 7) --------------------------
# Depende contiene IDs de tarjeta; el script los sustituye por #numero al final.
$Tarjetas = @(
    @{
        Id       = 'S1-01'
        Titulo   = 'Validar las reglas de negocio del taller'
        Tipo     = 'docs'
        Horas    = 3
        Reglas   = 'R01-R24 (revision completa)'
        Criterio = 'Reglas R01-R24 revisadas contra el informe y el taller; dudas anotadas como Qn'
        Depende  = @()
        Notas    = 'Contrastar cada regla con lo que hace hoy el taller; lo que no se pueda verificar queda como pregunta abierta en docs/decisiones.md.'
    }
    @{
        Id       = 'S1-02'
        Titulo   = 'Crear repositorio, estructura de carpetas y tablero'
        Tipo     = 'configuracion'
        Horas    = 2
        Reglas   = ''
        Criterio = 'Repo con la estructura del README; tablero con 4 columnas y las 8 tarjetas cargadas'
        Depende  = @()
        Notas    = 'Repo y main ya existen y estan sincronizados. Falta el tablero de GitHub Projects (kanban.md 6.2.1) y cargar las tarjetas. Este script cubre las tarjetas y las etiquetas.'
    }
    @{
        Id       = 'S1-03'
        Titulo   = 'Resolver las preguntas abiertas que afectan el modelo'
        Tipo     = 'docs'
        Horas    = 2
        Reglas   = ''
        Criterio = 'Q3, Q8 y Q9 resueltas y registradas como Dnn'
        Depende  = @('S1-01')
        Notas    = 'Q3: donde viven los parametros del negocio. Q8: un solo diseno y un solo tipo de prenda por orden. Q9: EstadoPago como tabla catalogo o enum, y si CuentaPorCobrar exige IdOrden unico.'
    }
    @{
        Id       = 'S1-04'
        Titulo   = 'Crear entidades catalogo y sembrar sus valores'
        Tipo     = 'codigo'
        Horas    = 2
        Reglas   = 'R03, R08'
        Criterio = 'Entidades y configuraciones EF Core creadas; la migracion siembra los valores iniciales con HasData'
        Depende  = @('S1-02', 'S1-03')
        Notas    = 'Rol, TipoPrenda, EstadoOrden, MetodoPago y EstadoPago. Los estados y metodos de pago no son texto libre (D07, D12).'
    }
    @{
        Id       = 'S1-05'
        Titulo   = 'Crear entidades nucleo'
        Tipo     = 'codigo'
        Horas    = 3
        Reglas   = 'R10, R11, R23'
        Criterio = 'Entidades creadas con Data Annotations y configuracion; la migracion las crea con sus longitudes y precision'
        Depende  = @('S1-04')
        Notas    = 'Cliente, Diseno, Usuario y OrdenPedido. Telefono de 9 digitos obligatorio y DNI de 8 opcional (R23); puntadas entre 1 y 500 000 (R10); matriz .DST/.EMB obligatoria (R11).'
    }
    @{
        Id       = 'S1-06'
        Titulo   = 'Crear entidades financieras y de cierre'
        Tipo     = 'codigo'
        Horas    = 3
        Reglas   = 'R24'
        Criterio = 'Entidades creadas; relaciones 1:1 y 1:N configuradas; migracion aplicada'
        Depende  = @('S1-05')
        Notas    = 'CuentaPorCobrar, Pago, CierreOperativo e HistorialEstadoOrden. Una cuenta por cobrar y un cierre por orden (1:1). Dinero en DECIMAL(7,2), nunca float.'
    }
    @{
        Id       = 'S1-07'
        Titulo   = 'Definir claves, indices y restricciones en EF Core'
        Tipo     = 'codigo'
        Horas    = 2
        Reglas   = 'R02, R24'
        Criterio = 'PK, FK, UNIQUE, longitudes y precision configuradas; insertar un registro huerfano falla'
        Depende  = @('S1-06')
        Notas    = 'Verificar con una prueba que la base rechaza el registro huerfano. El esquema vive en migraciones: la base no se edita a mano (D11).'
    }
    @{
        Id       = 'S1-08'
        Titulo   = 'Cerrar el diccionario de datos y revisar el modelo'
        Tipo     = 'docs'
        Horas    = 3
        Reglas   = ''
        Criterio = 'Diccionario actualizado desde las entidades; modelo revisado contra el informe (referencia funcional); capitulo de la semana 1'
        Depende  = @('S1-07')
        Notas    = 'El capitulo sale de docs/capitulos/_plantilla.md y enlaza al tag semana-01, que se crea al cerrar la semana.'
    }
)

# --- Utilidades ---------------------------------------------------------------------
function Assert-Gh {
    if (-not (Get-Command gh -ErrorAction SilentlyContinue)) {
        throw 'No se encontro GitHub CLI (gh). Instalalo desde https://cli.github.com y vuelve a intentar.'
    }
    & gh auth status *> $null
    if ($LASTEXITCODE -ne 0) {
        throw 'GitHub CLI no esta autenticado. Ejecuta: gh auth login'
    }
}

function Get-Repositorio {
    if ($Repo) { return $Repo }
    $nombre = (& gh repo view --json nameWithOwner --jq '.nameWithOwner')
    if ($LASTEXITCODE -ne 0 -or -not $nombre) {
        throw 'No se pudo detectar el repositorio. Pasa -Repo propietario/nombre.'
    }
    return $nombre.Trim()
}

function Write-Cuerpo {
    param($Tarjeta, [hashtable]$Numeros)

    if ($Tarjeta.Depende.Count -eq 0) {
        $depende = '—'
    }
    else {
        $partes = foreach ($dep in $Tarjeta.Depende) {
            if ($Numeros.ContainsKey($dep)) { "#$($Numeros[$dep]) ($dep)" }
            else { "$dep (sin numero todavia)" }
        }
        $depende = $partes -join ', '
    }

    $reglas = if ($Tarjeta.Reglas) { $Tarjeta.Reglas } else { '—' }

    return @"
**ID:** $($Tarjeta.Id)
**Tipo:** $($Tarjeta.Tipo)
**Estimación:** $($Tarjeta.Horas) h
**Reglas relacionadas:** $reglas
**Criterio de aceptación:** $($Tarjeta.Criterio)
**Depende de:** $depende
**Notas:** $($Tarjeta.Notas)

Parte del Sprint 1 (20 HH). Definición de terminado: `docs/plan/sprints.md` 5.4.
"@
}

function Write-Temporal {
    param([string]$Texto)
    $ruta = Join-Path ([System.IO.Path]::GetTempPath()) ("tarjeta-{0}.md" -f ([guid]::NewGuid()))
    # UTF-8 sin BOM: gh no debe recibir el BOM como parte del cuerpo.
    [System.IO.File]::WriteAllText($ruta, $Texto, (New-Object System.Text.UTF8Encoding($false)))
    return $ruta
}

# --- Ejecucion ----------------------------------------------------------------------
Assert-Gh
$repoDestino = Get-Repositorio
Write-Host "Repositorio: $repoDestino" -ForegroundColor Cyan
Write-Host ("Tarjetas a procesar: {0}" -f $Tarjetas.Count)
if ($DryRun) { Write-Host 'Modo -DryRun: no se crea nada.' -ForegroundColor Yellow }

if (-not $DryRun) {
    foreach ($etiqueta in $Etiquetas) {
        & gh label create $etiqueta.Nombre --repo $repoDestino --color $etiqueta.Color `
            --description $etiqueta.Descripcion --force | Out-Null
    }
}

$numeros = @{}

# Issues existentes, para no duplicar si el script se corre dos veces.
$existentes = @{}
if (-not $DryRun) {
    $json = & gh issue list --repo $repoDestino --state all --limit 200 --json number,title
    foreach ($item in ($json | ConvertFrom-Json)) { $existentes[$item.title] = $item.number }
}

# Primera pasada: crear.
foreach ($tarjeta in $Tarjetas) {
    $titulo = "$($tarjeta.Id) $($tarjeta.Titulo)"
    if ($existentes.ContainsKey($titulo)) {
        Write-Host ("= {0} ya existe como #{1}" -f $titulo, $existentes[$titulo]) -ForegroundColor DarkGray
        $numeros[$tarjeta.Id] = $existentes[$titulo]
        continue
    }
    if ($DryRun) {
        Write-Host "+ $titulo [$($tarjeta.Tipo), $($tarjeta.Horas) h]" -ForegroundColor Gray
        continue
    }

    $temporal = Write-Temporal (Write-Cuerpo -Tarjeta $tarjeta -Numeros $numeros)
    try {
        $url = & gh issue create --repo $repoDestino --title $titulo `
            --body-file $temporal --label $tarjeta.Tipo
        if ($LASTEXITCODE -ne 0 -or -not $url) { throw "Fallo al crear la tarjeta $($tarjeta.Id)." }
        $numero = [int]($url.Trim() -split '/')[-1]
        $numeros[$tarjeta.Id] = $numero
        Write-Host "+ $titulo -> #$numero" -ForegroundColor Green
    }
    finally {
        Remove-Item $temporal -ErrorAction SilentlyContinue
    }
}

# Segunda pasada: reemplazar "Depende de" por enlaces reales.
# Con -ActualizarCuerpos se reescriben todos los cuerpos, incluidos los que no
# tienen dependencias (para corregir acentos o criterios ya publicados).
if (-not $DryRun) {
    foreach ($tarjeta in $Tarjetas) {
        if (-not $numeros.ContainsKey($tarjeta.Id)) { continue }
        if (-not $ActualizarCuerpos -and $tarjeta.Depende.Count -eq 0) { continue }
        $temporal = Write-Temporal (Write-Cuerpo -Tarjeta $tarjeta -Numeros $numeros)
        try {
            & gh issue edit $numeros[$tarjeta.Id] --repo $repoDestino --body-file $temporal | Out-Null
        }
        finally {
            Remove-Item $temporal -ErrorAction SilentlyContinue
        }
    }
}

# --- Resumen ------------------------------------------------------------------------
Write-Host ''
Write-Host 'Mapa ID -> #numero (anotalo en docs/plan/kanban.md seccion 7):' -ForegroundColor Cyan
$filas = foreach ($tarjeta in $Tarjetas) {
    $n = if ($numeros.ContainsKey($tarjeta.Id)) { "#$($numeros[$tarjeta.Id])" } else { '(pendiente)' }
    [pscustomobject]@{ ID = $tarjeta.Id; Issue = $n; 'HH' = $tarjeta.Horas; Tipo = $tarjeta.Tipo }
}
$filas | Format-Table -AutoSize

Write-Host 'Siguiente: crear el tablero (docs/plan/kanban.md 6.2.1) y' -ForegroundColor Yellow
Write-Host 'agregar los Issues como items, con Sprint, Estimacion y Prioridad.' -ForegroundColor Yellow
