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

    # El filtro del robocopy de abajo solo controla lo que ENTRA. Si el
    # destino ya tenia un build de una copia anterior con otro nombre base
    # -ej. un AssemblyName viejo, como le paso al Ejercicio 9- ese build
    # se queda ahi para siempre sin este paso, y GetFiles(...)(0) en
    # ProgramLauncher puede terminar abriendo el exe viejo en vez del
    # vigente. Se limpia todo lo que no sea del build actual antes de copiar.
    # Con reintentos: un archivo bloqueado un instante por OneDrive no debe
    # dejar basura de un build viejo tirada para siempre.
    # OJO: comparar por .BaseName no sirve para "X.runtimeconfig.json" o
    # "X.deps.json" -el BaseName de PowerShell solo quita la ULTIMA
    # extension, asi que da "X.runtimeconfig" y "X.deps", nunca "X"-. Con
    # BaseName estos dos archivos del build VIGENTE se veian como basura y
    # se borraban y volvian a copiar en cada compilacion. Comparar por
    # prefijo de nombre es lo mismo que usa el filtro del robocopy de abajo.
    $prefijoVigente = "$($exe.BaseName)."
    Get-ChildItem -Path $destinoEjercicio -File -ErrorAction SilentlyContinue |
        Where-Object { -not $_.Name.StartsWith($prefijoVigente) } |
        ForEach-Object {
            # $_ dentro del catch pasa a ser el error, no el archivo -por
            # eso se guarda la ruta aparte antes de entrar al try/catch-.
            $archivoViejo = $_.FullName
            for ($intento = 1; $intento -le 5; $intento++) {
                try {
                    Remove-Item $archivoViejo -Force -ErrorAction Stop
                    break
                } catch {
                    if ($intento -eq 5) {
                        Write-Warning "CopiarEjercicios: no se pudo borrar '$archivoViejo' (quedo bloqueado)"
                    } else {
                        Start-Sleep -Milliseconds 400
                    }
                }
            }
        }

    # Solo los archivos CON EL MISMO NOMBRE BASE que el .exe elegido -dll,
    # runtimeconfig.json, deps.json-, no toda la carpeta.
    # /R:10 /W:2: hasta 10 reintentos con 2 segundos de espera si un archivo
    # todavia esta bajando de OneDrive. Los codigos de salida 0-7 de robocopy
    # son exito -0 no significa "no hizo nada", es la rareza de robocopy-.
    robocopy $exe.DirectoryName $destinoEjercicio "$($exe.BaseName).*" /R:10 /W:2 /NFL /NDL /NJH /NJS | Out-Null
    if ($LASTEXITCODE -ge 8) {
        Write-Warning "CopiarEjercicios: '$nombreEjercicio' fallo (robocopy salio con $LASTEXITCODE)"
    }
}

Write-Host "CopiarEjercicios: listo."
