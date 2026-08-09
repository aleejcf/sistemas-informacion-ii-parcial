# Copia los ejercicios compilados a la salida de BTP, aplanados.
#
# Copiar la carpeta de un ejercicio tal cual (Ejercicio\Proyecto\bin\Debug\
# net9.0-windows\...) anidada dentro de la propia salida de BTP
# (bin\Release\net9.0-windows\...) supera el limite de 260 caracteres de
# Windows para una ruta -paso de verdad, MSB3021-. Por eso cada ejercicio
# se aplana a "Programas Alejandro Calderon\<Ejercicio>\" con solo lo que
# hace falta para ejecutarlo.
#
# El exe y sus archivos de apoyo se RENOMBRAN a "programa.*" -no se dejan con
# el nombre original del ensamblado-. Aplanar la carpeta no siempre alcanza:
# el Ejercicio 10 quedaba en 266 caracteres porque el nombre de la carpeta y
# el del exe son casi el mismo texto largo repetido dos veces. Con "programa"
# de nombre fijo y corto sobra margen de sobra, y de paso el destino deja de
# depender de como se llame el ensamblado en el codigo fuente -que es
# justamente lo que le paso al Ejercicio 9: un cambio de AssemblyName dejaba
# tirado un exe viejo con otro nombre que ProgramLauncher a veces abria en
# vez del vigente-. Los archivos que NO son del build en si -imagenes,
# videos, DLLs de interop de un control ActiveX- se copian y se dejan con su
# nombre original, porque el propio ejercicio los busca por ese nombre
# (ver Ejercicio 21: I0.jpg..I11.jpg; Ejercicio 22: A001.mp4..A012.mp4 y
# AxInterop.WMPLib.dll/Interop.WMPLib.dll).
#
# El copiado usa robocopy y no Copy-Item: el proyecto vive dentro de una
# carpeta sincronizada por OneDrive, y los archivos de los ejercicios son
# "Files On-Demand" -en disco solo hay un marcador hasta que algo los lee,
# momento en que OneDrive los descarga de la nube, y eso puede tardar unos
# segundos-. Copy-Item con reintentos propios seguia fallando de forma
# intermitente; robocopy trae reintentos (/R /W) pensados para exactamente
# este tipo de bloqueo transitorio.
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

    # Limpia restos de un .exe viejo -de antes de este cambio, o de un
    # ejercicio que cambio de AssemblyName, como le paso al 4 y al 9- junto
    # con sus archivos de apoyo (mismo nombre base). Los recursos sueltos
    # -imagenes, videos, DLLs de interop- no comparten ese nombre y no se
    # tocan aqui.
    Get-ChildItem -Path $destinoEjercicio -Filter "*.exe" -File -ErrorAction SilentlyContinue |
        Where-Object { $_.Name -ne "programa.exe" } |
        ForEach-Object {
            $prefijoViejo = "$($_.BaseName)."
            Get-ChildItem -Path $destinoEjercicio -File |
                Where-Object { $_.Name.StartsWith($prefijoViejo) } |
                ForEach-Object {
                    # $_ dentro del catch pasa a ser el error, no el archivo
                    # -por eso se guarda la ruta aparte antes del try/catch-.
                    # Prefijo "\\?\" por si el nombre viejo hace que la ruta
                    # pase el limite de 260 caracteres (ver el paso de
                    # renombrado de abajo, mismo motivo).
                    $archivoViejo = $_.FullName
                    $archivoViejoLargo = "\\?\$archivoViejo"
                    for ($intento = 1; $intento -le 5; $intento++) {
                        try {
                            Remove-Item -LiteralPath $archivoViejoLargo -Force -ErrorAction Stop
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
        }

    # Copia TODO lo que hay junto al .exe elegido -no solo lo que comparte su
    # nombre base-: el 21 y el 22 dependen de recursos sueltos que antes se
    # quedaban fuera. Solo el nivel de arriba, sin subcarpetas (bin\Debug no
    # deberia tener; si algun dia las tiene, mejor que fallen por ruta larga
    # a que se copien silenciosamente).
    # /R:10 /W:2: hasta 10 reintentos con 2 segundos de espera si un archivo
    # todavia esta bajando de OneDrive. Los codigos de salida 0-7 de robocopy
    # son exito -0 no significa "no hizo nada", es la rareza de robocopy-.
    robocopy $exe.DirectoryName $destinoEjercicio /R:10 /W:2 /NFL /NDL /NJH /NJS | Out-Null
    if ($LASTEXITCODE -ge 8) {
        Write-Warning "CopiarEjercicios: '$nombreEjercicio' fallo (robocopy salio con $LASTEXITCODE)"
    }

    # Renombra el exe y sus archivos de apoyo directo -dll, config, pdb, xml,
    # deps.json, runtimeconfig.json- a "programa.*". Los recursos sueltos
    # (imagenes, videos, interop) se quedan con su nombre original porque el
    # propio ejercicio los busca por ese nombre.
    #
    # Move-Item, NO Rename-Item: source siempre tiene el archivo con su
    # nombre original -eso no cambia nunca-, asi que CADA build robocopy
    # lo vuelve a copiar fresco con ese nombre viejo, y esta vez "programa.*"
    # YA EXISTE de la corrida anterior. Rename-Item -Force truena con "ya
    # existe" contra un destino que ya existe -el -Force de Rename-Item es
    # para atributos de solo lectura, no para pisar el destino-, y esa falla
    # se disfrazaba de "quedo bloqueado" porque cualquier excepcion caía en
    # el mismo catch. Move-Item -Force si pisa el destino.
    # El nombre original puede ser tan largo -el Ejercicio 10 llegaba a 266
    # caracteres antes de renombrar- que ni Move-Item puede tocarlo: pasa el
    # limite clasico de 260 de Windows, que .NET/PowerShell respetan salvo
    # que se les de la ruta con el prefijo "\\?\" para pedir explicitamente
    # ruta larga. Por eso $rutaVieja va con ese prefijo -el destino corto
    # ("programa.*") no lo necesita, pero no estorba tenerlo tambien-.
    $prefijoOriginal = "$($exe.BaseName)."
    Get-ChildItem -Path $destinoEjercicio -File -ErrorAction SilentlyContinue |
        Where-Object { $_.Name.StartsWith($prefijoOriginal) } |
        ForEach-Object {
            $sufijo = $_.Name.Substring($exe.BaseName.Length)
            $nuevoNombre = "programa$sufijo"
            $rutaVieja = "\\?\$($_.FullName)"
            $rutaNueva = "\\?\$(Join-Path $destinoEjercicio $nuevoNombre)"
            if ($_.Name -ne $nuevoNombre) {
                for ($intento = 1; $intento -le 5; $intento++) {
                    try {
                        Move-Item -LiteralPath $rutaVieja -Destination $rutaNueva -Force -ErrorAction Stop
                        break
                    } catch {
                        if ($intento -eq 5) {
                            Write-Warning "CopiarEjercicios: no se pudo renombrar '$($_.FullName)' (quedo bloqueado)"
                        } else {
                            Start-Sleep -Milliseconds 400
                        }
                    }
                }
            }
        }
}

Write-Host "CopiarEjercicios: listo."
