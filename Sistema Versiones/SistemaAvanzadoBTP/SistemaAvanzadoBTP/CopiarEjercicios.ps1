# Copia los ejercicios compilados a la salida de BTP, aplanados.
#
# Copiar la carpeta de un ejercicio tal cual (Ejercicio\Proyecto\bin\Debug\
# net9.0-windows\...) anidada dentro de la propia salida de BTP
# (bin\Release\net9.0-windows\...) supera el limite de 260 caracteres de
# Windows para una ruta -paso de verdad, MSB3021-. Por eso cada ejercicio
# se aplana a "Programas Alejandro Calderon\<Ejercicio>\" con solo lo que
# hace falta para ejecutarlo: el .exe y lo que esta junto a el.
#
# El copiado usa robocopy y no Copy-Item: el proyecto vive dentro de una
# carpeta sincronizada por OneDrive, y los .exe/.dll de los ejercicios son
# archivos "Files On-Demand" -en disco solo hay un marcador hasta que algo
# los lee, momento en que OneDrive los descarga de la nube, y eso puede
# tardar unos segundos-. Copy-Item con reintentos propios seguia fallando
# de forma intermitente; robocopy trae reintentos (/R /W) pensados para
# exactamente este tipo de bloqueo transitorio.
param(
    [Parameter(Mandatory)] [string]$Origen,
    [Parameter(Mandatory)] [string]$Destino
)

if (-not (Test-Path $Origen)) {
    Write-Host "CopiarEjercicios: no existe '$Origen', se omite."
    exit 0
}

New-Item -ItemType Directory -Force -Path $Destino | Out-Null

Get-ChildItem -Path $Origen -Directory | ForEach-Object {
    $carpetaEjercicio = $_.FullName
    $nombreEjercicio = $_.Name

    # Un ejercicio puede tener mas de un .exe compilado -Debug y Release, o
    # una version vieja en net9.0 y otra mas nueva en net10.0-; el mas
    # reciente es el que vale.
    $exe = Get-ChildItem -Path $carpetaEjercicio -Filter "*.exe" -Recurse -File -ErrorAction SilentlyContinue |
           Where-Object { $_.FullName -notmatch '\\obj\\' } |
           Sort-Object LastWriteTime -Descending |
           Select-Object -First 1

    if ($null -eq $exe) { return }

    $destinoEjercicio = Join-Path $Destino $nombreEjercicio
    New-Item -ItemType Directory -Force -Path $destinoEjercicio | Out-Null

    # Todo lo que esta junto al .exe -dll, runtimeconfig.json, deps.json- hace
    # falta para correrlo; el resto de la carpeta (codigo fuente, obj) no.
    # /R:10 /W:2: hasta 10 reintentos con 2 segundos de espera si un archivo
    # todavia esta bajando de OneDrive. Los codigos de salida 0-7 de robocopy
    # son exito -0 no significa "no hizo nada", es la rareza de robocopy-.
    robocopy $exe.DirectoryName $destinoEjercicio /R:10 /W:2 /NFL /NDL /NJH /NJS | Out-Null
    if ($LASTEXITCODE -ge 8) {
        Write-Warning "CopiarEjercicios: '$nombreEjercicio' fallo (robocopy salio con $LASTEXITCODE)"
    }
}

Write-Host "CopiarEjercicios: listo."
