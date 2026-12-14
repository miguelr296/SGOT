#Requires -Version 5.1
<#
.SYNOPSIS
    Asigna en el tablero SGOT los campos de proyecto, las etiquetas y las relaciones
    "blocked by" de las 8 tarjetas del Sprint 1.

.DESCRIPTION
    Trabaja sobre Issues y un GitHub Projects ya existentes (script crear-tarjetas-s1.ps1).
    Es idempotente: se puede correr varias veces sin duplicar nada.

    Hace cuatro cosas:
      1. Etiquetas: asegura las 5 del repositorio y agrega las que falten a cada Issue.
      2. Campos del Project: Estado, Estimación (horas) y Prioridad.
      3. Sprint (iteración): solo si el campo ya existe y tiene iteraciones cargadas.
      4. Dependencias: crea las relaciones "blocked by" segun docs/plan/kanban.md seccion 7.

    NO crea campos ni renombra opciones: eso se hace en la interfaz del Project
    (docs/plan/kanban.md 6.2.1). Si un campo no existe, lo informa y sigue.

.PARAMETER Repo
    Repositorio en formato propietario/nombre. Si se omite, usa el del directorio actual.

.PARAMETER Proyecto
    Titulo del GitHub Project. Por defecto: SGOT.

.PARAMETER Estado
    Nombre de la columna inicial. Por defecto: "Por Hacer"; si no existe, prueba Backlog.

.PARAMETER DryRun
    Muestra lo que haria sin crear ni modificar nada.

.EXAMPLE
    pwsh -File scripts/configurar-tablero-s1.ps1 -DryRun
    pwsh -File scripts/configurar-tablero-s1.ps1

.NOTES
    Requiere GitHub CLI autenticado con permiso de proyecto (scope project).
    El detalle de las 8 tarjetas vive en docs/plan/kanban.md seccion 7.
#>
[CmdletBinding()]
param(
    [string]$Repo = "",
    [string]$Proyecto = "SGOT",
    [string]$Estado = "Backlog",
    [switch]$DryRun
)

$ErrorActionPreference = 'Stop'

# --- Datos de las tarjetas (docs/plan/kanban.md seccion 7) --------------------------
# Etiquetas: tipo en content.labels del Issue; Extra = etiquetas adicionales.
# Prioridad: "Núcleo" mientras el campo tenga esa opcion; si no, cae a P0.
$Tarjetas = @(
    @{ Id = 'S1-01'; Horas = 3; Prioridad = 'Núcleo'; Extra = @() }
    @{ Id = 'S1-02'; Horas = 2; Prioridad = 'Núcleo'; Extra = @() }
    @{ Id = 'S1-03'; Horas = 2; Prioridad = 'Núcleo'; Extra = @() }
    @{ Id = 'S1-04'; Horas = 2; Prioridad = 'Núcleo'; Extra = @() }
    @{ Id = 'S1-05'; Horas = 3; Prioridad = 'Núcleo'; Extra = @('riesgo') }
    @{ Id = 'S1-06'; Horas = 3; Prioridad = 'Núcleo'; Extra = @() }
    @{ Id = 'S1-07'; Horas = 2; Prioridad = 'Núcleo'; Extra = @('pruebas') }
    @{ Id = 'S1-08'; Horas = 3; Prioridad = 'Núcleo'; Extra = @() }
)

# Dependencias: la clave espera; los valores la bloquean.
$Bloqueos = @(
    @{ Espera = 'S1-03'; Bloquean = @('S1-01') }
    @{ Espera = 'S1-04'; Bloquean = @('S1-02', 'S1-03') }
    @{ Espera = 'S1-05'; Bloquean = @('S1-04') }
    @{ Espera = 'S1-06'; Bloquean = @('S1-05') }
    @{ Espera = 'S1-07'; Bloquean = @('S1-06') }
    @{ Espera = 'S1-08'; Bloquean = @('S1-07') }
)

$Etiquetas = @(
    @{ Nombre = 'codigo';        Color = '1D76DB'; Descripcion = 'Entidades, EF Core y código' }
    @{ Nombre = 'pruebas';       Color = '0E8A16'; Descripcion = 'Pruebas automatizadas y verificación' }
    @{ Nombre = 'docs';          Color = '0075CA'; Descripcion = 'Documentación y decisiones' }
    @{ Nombre = 'configuracion'; Color = '5319E7'; Descripcion = 'Repo, tablero, despliegue y entorno' }
    @{ Nombre = 'riesgo';        Color = 'B60205'; Descripcion = 'Control de riesgo (Rnn)' }
)

# --- Utilidades ---------------------------------------------------------------------
function Assert-Gh {
    if (-not (Get-Command gh -ErrorAction SilentlyContinue)) {
        throw 'No se encontró GitHub CLI (gh). Instálalo desde https://cli.github.com y vuelve a intentar.'
    }
    & gh auth status *> $null
    if ($LASTEXITCODE -ne 0) { throw 'GitHub CLI no está autenticado. Ejecuta: gh auth login' }
}

function Get-Repositorio {
    param([string]$Valor)
    if ($Valor) { return $Valor }
    $nombre = (& gh repo view --json nameWithOwner --jq '.nameWithOwner')
    if ($LASTEXITCODE -ne 0 -or -not $nombre) {
        throw 'No se pudo detectar el repositorio. Pasa -Repo propietario/nombre.'
    }
    return $nombre.Trim()
}

function Get-Proyecto {
    param([string]$Propietario, [string]$Titulo)
    $json = & gh project list --owner $Propietario --format json
    if ($LASTEXITCODE -ne 0) { throw "No se pudieron listar los proyectos de $Propietario." }
    $tablero = ($json | ConvertFrom-Json).projects | Where-Object { $_.title -eq $Titulo } | Select-Object -First 1
    if (-not $tablero) {
        throw "No existe un project llamado '$Titulo' para $Propietario. Créalo primero (kanban.md 6.2.1)."
    }
    return $tablero
}

function Get-Campos {
    param([string]$Propietario, [int]$Numero)

    $consulta = @'
query($owner: String!, $number: Int!) {
  user(login: $owner) {
    projectV2(number: $number) {
      fields(first: 60) {
        nodes {
          __typename
          ... on ProjectV2FieldCommon { id name }
          ... on ProjectV2Field { dataType }
          ... on ProjectV2SingleSelectField { options { id name } }
          ... on ProjectV2IterationField { configuration { iterations { id title } } }
        }
      }
    }
  }
}
'@

    $json = & gh api graphql -f query=$consulta -F owner=$Propietario -F number=$Numero
    if ($LASTEXITCODE -ne 0) { throw 'Falló la consulta GraphQL de campos del proyecto.' }
    $crudo = $json | ConvertFrom-Json
    $nodos = $crudo.data.user.projectV2.fields.nodes

    $mapa = @{}
    foreach ($nodo in $nodos) {
        $clave = $nodo.name.ToLowerInvariant()
        $datos = @{ Id = $nodo.id; Nombre = $nodo.name; Tipo = $nodo.__typename }
        if ($nodo.dataType) { $datos.DataType = $nodo.dataType }
        if ($nodo.options) { $datos.Options = $nodo.options }
        if ($nodo.configuration) { $datos.Iterations = $nodo.configuration.iterations }
        $mapa[$clave] = $datos
    }
    return $mapa
}

function Get-Campo {
    param([hashtable]$Campos, [string[]]$Nombres)
    foreach ($nombre in $Nombres) {
        $clave = $nombre.ToLowerInvariant()
        if ($Campos.ContainsKey($clave)) { return $Campos[$clave] }
    }
    return $null
}

function Get-Opcion {
    param($Campo, [string[]]$Nombres)
    if (-not $Campo -or -not $Campo.Options) { return $null }
    foreach ($nombre in $Nombres) {
        $opcion = $Campo.Options | Where-Object { $_.name -eq $nombre } | Select-Object -First 1
        if (-not $opcion) {
            $opcion = $Campo.Options | Where-Object { $_.name.ToLowerInvariant() -eq $nombre.ToLowerInvariant() } | Select-Object -First 1
        }
        if ($opcion) { return $opcion }
    }
    return $null
}

function Set-Campo {
    param(
        [string]$ItemId, $Campo, [string]$Clase, $Valor, [string]$Etiqueta
    )

    $base = @(
        'project', 'item-edit',
        '--id', $ItemId,
        '--field-id', $Campo.Id,
        '--project-id', $script:projectId
    )

    switch ($Clase) {
        'number'    { $argumentos = $base + @('--number', "$Valor") }
        'text'      { $argumentos = $base + @('--text', "$Valor") }
        'single'    { $argumentos = $base + @('--single-select-option-id', $Valor) }
        'iteration' { $argumentos = $base + @('--iteration-id', $Valor) }
        default     { throw "Clase de campo desconocida: $Clase" }
    }

    if ($DryRun) {
        Write-Host "    - $Etiqueta = $Valor" -ForegroundColor DarkGray
        return
    }

    & gh @argumentos | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "No se pudo asignar $Etiqueta en el item $ItemId." }
    Write-Host "    - $Etiqueta = $Valor" -ForegroundColor Green
}

# --- Ejecución ----------------------------------------------------------------------
Assert-Gh
$repoDestino = Get-Repositorio -Valor $Repo
$propietario = ($repoDestino -split '/')[0]
$tablero = Get-Proyecto -Propietario $propietario -Titulo $Proyecto
$script:projectId = $tablero.id

Write-Host "Repositorio: $repoDestino" -ForegroundColor Cyan
Write-Host ("Project: {0} (#{1}) con {2} items" -f $tablero.title, $tablero.number, $tablero.items.totalCount)
if ($DryRun) { Write-Host 'Modo -DryRun: no se modifica nada.' -ForegroundColor Yellow }

# 1. Etiquetas del repositorio.
if (-not $DryRun) {
    foreach ($etiqueta in $Etiquetas) {
        & gh label create $etiqueta.Nombre --repo $repoDestino --color $etiqueta.Color `
            --description $etiqueta.Descripcion --force | Out-Null
    }
}

# 2. Items e Issues del proyecto.
$itemsJson = & gh project item-list $tablero.number --owner $propietario --format json --limit 100
$items = ($itemsJson | ConvertFrom-Json).items
$porId = @{}
foreach ($item in $items) {
    if (-not $item.content.title) { continue }
    $idTarjeta = ($item.content.title -split ' ')[0]
    $porId[$idTarjeta] = @{
        Item   = $item.id
        Numero = $item.content.number
        Url    = $item.content.url
        Labels = @($item.labels)
    }
}

$faltantes = $Tarjetas | Where-Object { -not $porId.ContainsKey($_.Id) }
if ($faltantes) {
    throw ("Faltan tarjetas en el tablero: {0}. Corre primero crear-tarjetas-s1.ps1 y agrégalas como items." -f (($faltantes.Id) -join ', '))
}

# 3. Campos del proyecto.
$campos = Get-Campos -Propietario $propietario -Numero $tablero.number

$campoEstado = Get-Campo -Campos $campos -Nombres @('Status', 'Estado', 'Estado del proyecto')
$campoHoras = Get-Campo -Campos $campos -Nombres @('Estimación', 'Estimacion', 'Estimate', 'Horas')
$campoPrioridad = Get-Campo -Campos $campos -Nombres @('Prioridad', 'Priority')
$campoSprint = Get-Campo -Campos $campos -Nombres @('Sprint', 'Iteración', 'Iteracion', 'Iteration')

if (-not $campoHoras) { Write-Warning 'No hay campo de horas (Estimación/Estimate): se omite.' }
if (-not $campoPrioridad) { Write-Warning 'No hay campo de prioridad (Prioridad/Priority): se omite.' }

$opcionEstado = $null
$opcionSprint = $null
if ($campoEstado) {
    $opcionEstado = Get-Opcion -Campo $campoEstado -Nombres @($Estado, 'Backlog', 'Por Hacer', 'Todo')
    if (-not $opcionEstado) { Write-Warning "No existe una opción de estado '$Estado' ni 'Backlog': se omite." }
}
if ($campoSprint) {
    if ($campoSprint.Iterations -and $campoSprint.Iterations.Count -gt 0) {
        $iteracion = $campoSprint.Iterations | Where-Object { $_.title -match 'Semana\s*1\b' } | Select-Object -First 1
        if (-not $iteracion) { $iteracion = $campoSprint.Iterations[0] }
        $opcionSprint = $iteracion.id
        Write-Host "Sprint: '$($iteracion.title)'" -ForegroundColor Cyan
    }
    else {
        Write-Warning 'El campo Sprint existe pero no tiene iteraciones cargadas: se omite (se crean en la interfaz).'
    }
}
else {
    Write-Warning 'No hay campo Sprint (Iteration). Crear en la interfaz: Project -> Settings -> New field -> Iteration, 1 semana.'
}

foreach ($tarjeta in $Tarjetas) {
    $ref = $porId[$tarjeta.Id]
    Write-Host "$($tarjeta.Id) (#$($ref.Numero))" -ForegroundColor Cyan

    # 3.1 Etiquetas: las de tipo ya están; agregar las extra.
    if ($tarjeta.Extra.Count -gt 0) {
        $nuevas = $tarjeta.Extra | Where-Object { $ref.Labels -notcontains $_ }
        if ($nuevas) {
            if ($DryRun) { Write-Host ("    - etiquetas + {0}" -f ($nuevas -join ', ')) -ForegroundColor DarkGray }
            else {
                & gh issue edit $ref.Numero --repo $repoDestino --add-label ($nuevas -join ',') | Out-Null
                if ($LASTEXITCODE -ne 0) { throw "No se pudieron agregar etiquetas a #$($ref.Numero)." }
                Write-Host ("    - etiquetas + {0}" -f ($nuevas -join ', ')) -ForegroundColor Green
            }
        }
    }

    # 3.2 Estado.
    if ($opcionEstado) {
        Set-Campo -ItemId $ref.Item -Campo $campoEstado -Clase 'single' -Valor $opcionEstado.id -Etiqueta "Estado=$($opcionEstado.name)"
    }

    # 3.3 Estimación (horas).
    if ($campoHoras) {
        if ($campoHoras.DataType -eq 'TEXT') {
            Set-Campo -ItemId $ref.Item -Campo $campoHoras -Clase 'text' -Valor "$($tarjeta.Horas) h" -Etiqueta "Horas=$($tarjeta.Horas)"
        }
        else {
            Set-Campo -ItemId $ref.Item -Campo $campoHoras -Clase 'number' -Valor $tarjeta.Horas -Etiqueta "Horas=$($tarjeta.Horas)"
        }
    }

    # 3.4 Prioridad.
    if ($campoPrioridad) {
        $opcionPrioridad = Get-Opcion -Campo $campoPrioridad -Nombres @($tarjeta.Prioridad, 'Núcleo', 'Nucleo', 'P0')
        if ($opcionPrioridad) {
            Set-Campo -ItemId $ref.Item -Campo $campoPrioridad -Clase 'single' -Valor $opcionPrioridad.id -Etiqueta "Prioridad=$($opcionPrioridad.name)"
        }
        else {
            Write-Warning "Sin opción de prioridad válida para $($tarjeta.Id)."
        }
    }

    # 3.5 Sprint.
    if ($opcionSprint) {
        Set-Campo -ItemId $ref.Item -Campo $campoSprint -Clase 'iteration' -Valor $opcionSprint -Etiqueta 'Sprint=Semana 1'
    }
}

# 4. Relaciones "blocked by" mediante las mutaciones GraphQL oficiales.
function Get-IssueNodeId {
    param([int]$Numero)
    $id = & gh api "repos/$repoDestino/issues/$Numero" --jq '.node_id'
    if ($LASTEXITCODE -ne 0 -or -not $id) { throw "No se pudo obtener el id interno del issue #$Numero." }
    return $id.Trim()
}

function Get-BlockedByNumbers {
    param([int]$Numero)

    $consulta = @'
query($owner: String!, $name: String!, $number: Int!) {
  repository(owner: $owner, name: $name) {
    issue(number: $number) {
      blockedBy(first: 100) { nodes { number } }
    }
  }
}
'@
    $nombreRepo = ($repoDestino -split '/')[1]
    $accionAnterior = $ErrorActionPreference
    try {
        $ErrorActionPreference = 'Continue'
        $respuesta = & gh api graphql -f query=$consulta -F owner=$propietario -F name=$nombreRepo -F number=$Numero 2>&1
        $codigoSalida = $LASTEXITCODE
    }
    finally {
        $ErrorActionPreference = $accionAnterior
    }
    if ($codigoSalida -ne 0) {
        throw "No se pudieron leer las dependencias actuales del issue #$Numero : $($respuesta -join ' ')"
    }
    $datos = $respuesta | ConvertFrom-Json
    return @($datos.data.repository.issue.blockedBy.nodes | ForEach-Object { [int]$_.number })
}

if (-not $DryRun) {
    $nodeIds = @{}
    foreach ($tarjeta in $Tarjetas) {
        $nodeIds[$tarjeta.Id] = Get-IssueNodeId -Numero $porId[$tarjeta.Id].Numero
    }
}

$mutacionBlockedBy = @'
mutation($issueId: ID!, $blockingIssueId: ID!) {
  addBlockedBy(input: {issueId: $issueId, blockingIssueId: $blockingIssueId}) {
    issue { number }
    blockingIssue { number }
  }
}
'@

foreach ($bloqueo in $Bloqueos) {
    $espera = $porId[$bloqueo.Espera].Numero
    foreach ($origen in $bloqueo.Bloquean) {
        $bloquea = $porId[$origen].Numero
        if ($DryRun) {
            Write-Host "    - #$espera blocked by #$bloquea ($($bloqueo.Espera) <- $origen)" -ForegroundColor DarkGray
            continue
        }

        $dependenciasActuales = Get-BlockedByNumbers -Numero $espera
        if ($dependenciasActuales -contains [int]$bloquea) {
            Write-Host "    - #$espera blocked by #$bloquea - ya existía" -ForegroundColor DarkGray
            continue
        }

        # Resolver las claves antes de pasar argumentos nativos: PowerShell 5.1
        # puede serializar mal el acceso a un hashtable anidado dentro de -F.
        $idIssueBloqueado = [string]$nodeIds[[string]$bloqueo.Espera]
        $idIssueBloqueante = [string]$nodeIds[[string]$origen]
        if (-not $idIssueBloqueado -or -not $idIssueBloqueante) {
            Write-Warning "No se resolvieron los IDs GraphQL para #$espera blocked by #$bloquea; se omite."
            continue
        }

        $accionAnterior = $ErrorActionPreference
        try {
            $ErrorActionPreference = 'Continue'
            $respuesta = & gh api graphql -f query=$mutacionBlockedBy `
                -F "issueId=$idIssueBloqueado" `
                -F "blockingIssueId=$idIssueBloqueante" 2>&1
            $codigoSalida = $LASTEXITCODE
        }
        finally {
            $ErrorActionPreference = $accionAnterior
        }
        if ($codigoSalida -eq 0) {
            Write-Host "    - #$espera blocked by #$bloquea - creada" -ForegroundColor Green
        }
        else {
            Write-Warning ("No se pudo crear #$espera blocked by #$bloquea : {0}" -f ($respuesta -join ' '))
        }
    }
}

# --- Resumen ------------------------------------------------------------------------
Write-Host ''
Write-Host 'Pendiente en la interfaz (gh no lo permite):' -ForegroundColor Yellow
Write-Host '  1. WIP: In progress = 1, In review = 2.'
Write-Host '  2. Opcional: renombrar la iteración "Iteration 1" a "Semana 1".'
