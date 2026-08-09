Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.IO
Imports System.Linq
Imports System.Windows

Namespace SistemaAvanzadoBTP

    Public Class Programa
        Public Property Nombre As String
        Public Property NombreLimpio As String
        Public Property RutaEjecutable As String
        Public Property RutaIcono As String
        Public Property NumeroPorgrama As Integer
    End Class

    Public Class ProgramLauncher

        Public Shared Function ObtenerProgramas() As List(Of Programa)
            Dim programas As New List(Of Programa)
            Dim rutaBase As String = AppSettings.ProgramasRuta
            Dim exclusiones As HashSet(Of String) = AppSettings.ProgramasExcluir
            Logger.Info($"Escaneando programas en: {rutaBase}")
            If Not Directory.Exists(rutaBase) Then
                Logger.Warning($"Carpeta no existe: {rutaBase}")
                Return programas
            End If
            Try
                For Each carpeta In New DirectoryInfo(rutaBase).GetDirectories()
                    If exclusiones.Contains(carpeta.Name.ToLower()) Then
                        Logger.Info($"  Omitida: {carpeta.Name}")
                        Continue For
                    End If
                    Dim exes As FileInfo() = carpeta.GetFiles("*.exe", SearchOption.AllDirectories)
                    If exes.Length > 0 Then
                        programas.Add(New Programa With {
                            .Nombre         = carpeta.Name,
                            .NombreLimpio   = LimpiarNombre(carpeta.Name),
                            .RutaEjecutable = exes(0).FullName,
                            .RutaIcono      = Nothing,
                            .NumeroPorgrama = ExtraerNumero(carpeta.Name)
                        })
                        Logger.Info($"  ✓ {carpeta.Name}")
                    Else
                        Logger.Warning($"  ✗ Sin .exe: {carpeta.Name}")
                    End If
                Next
                Dim ordenados = programas.OrderBy(Function(p) p.NumeroPorgrama) _
                                         .ThenBy(Function(p) p.Nombre).ToList()
                Logger.Info($"Total: {ordenados.Count} programas")
                Return ordenados
            Catch ex As Exception
                Logger.Error("ObtenerProgramas falló", ex)
                Return New List(Of Programa)
            End Try
        End Function

        Public Shared Function LanzarPrograma(rutaEjecutable As String) As Boolean
            If String.IsNullOrWhiteSpace(rutaEjecutable) OrElse Not File.Exists(rutaEjecutable) Then
                Logger.Warning($"LanzarPrograma: no encontrado: {rutaEjecutable}")
                Return False
            End If

            ' Verificar si el ejecutable necesita .NET moderno (Core/5+) y si esa
            ' version concreta del runtime esta instalada -no basta con "algo"
            ' moderno: un exe de net9.0 no arranca con solo el 10 instalado si
            ' 9 no esta, porque el roll-forward de .NET no cruza mayor version-.
            Dim versionRequerida As Integer? = VersionRuntimeRequerida(rutaEjecutable)
            If versionRequerida.HasValue AndAlso Not TieneRuntimeInstalado(versionRequerida.Value) Then
                Logger.Warning($"Runtime .NET {versionRequerida.Value} no detectado.")

                If versionRequerida.Value = 10 Then
                    ' Solo el instalador de la 10 viene empaquetado con BTP.
                    Logger.Info("Iniciando instalación automática...")
                    Dim instalado As Boolean = InstalarRuntimeNet10()
                    If Not instalado Then
                        Logger.Error("No se pudo instalar el runtime .NET automáticamente")
                        Return False
                    End If
                    Logger.Info("Runtime instalado correctamente. Continuando con el lanzamiento.")
                Else
                    Logger.Error($"Falta el runtime .NET {versionRequerida.Value} y BTP no trae instalador para esa versión")
                    Views.DialogoBTP.MostrarError(
                        $"Este programa necesita el componente .NET {versionRequerida.Value} Desktop Runtime," &
                        " que no está instalado." & vbCrLf & vbCrLf &
                        $"Instálalo desde https://dotnet.microsoft.com/download/dotnet/{versionRequerida.Value}.0" &
                        " y vuelve a intentarlo.",
                        "Componente faltante")
                    Return False
                End If
            End If

            Try
                Process.Start(New ProcessStartInfo With {
                    .FileName        = rutaEjecutable,
                    .UseShellExecute = True
                })
                Logger.Info($"Lanzado: {rutaEjecutable}")
                Return True
            Catch ex As Exception
                Logger.Error($"LanzarPrograma falló: {rutaEjecutable}", ex)
                Return False
            End Try
        End Function

        ' ── Detección y manejo del runtime .NET ────────────────────────

        ''' <summary>Nothing si es un proyecto clásico de .NET Framework (esos no
        ''' pasan por ninguno de estos chequeos). Si es SDK-style, la versión
        ''' mayor que pide -sacada de la carpeta "netX.0-windows" de la ruta-,
        ''' que es la que hay que tener instalada, no cualquier versión moderna:
        ''' el roll-forward de .NET no cruza de una versión mayor a otra.</summary>
        Private Shared Function VersionRuntimeRequerida(rutaEjecutable As String) As Integer?
            Dim m = System.Text.RegularExpressions.Regex.Match(rutaEjecutable, "net(\d+)\.0-windows")
            If Not m.Success Then Return Nothing
            Return Integer.Parse(m.Groups(1).Value)
        End Function

        Private Shared Function TieneRuntimeInstalado(version As Integer) As Boolean
            Try
                Dim rutaBase As String = "C:\Program Files\dotnet\shared\Microsoft.WindowsDesktop.App"
                If Not Directory.Exists(rutaBase) Then Return False

                Dim carpetas = Directory.GetDirectories(rutaBase, $"{version}.*")
                Return carpetas.Length > 0
            Catch
                Return False
            End Try
        End Function

        Private Shared Function InstalarRuntimeNet10() As Boolean
            Try
                Dim instalador As String = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Redist\windowsdesktop-runtime-10.0.9-win-x64.exe")

                If Not File.Exists(instalador) Then
                    Logger.Error($"Instalador de .NET Runtime no encontrado: {instalador}")
                    Views.DialogoBTP.MostrarError(
                        "No se encontró el instalador del componente necesario." & vbCrLf &
                        "Contacta al administrador del sistema.",
                        "Componente faltante")
                    Return False
                End If

                Views.DialogoBTP.MostrarInformacion(
                    "Este programa necesita un componente adicional de Windows." & vbCrLf & vbCrLf &
                    "Se instalará automáticamente — esto solo ocurre la primera vez." & vbCrLf &
                    "A continuación verás una ventana de Windows pidiendo permiso: presiona 'Sí'." & vbCrLf & vbCrLf &
                    "Espera unos 20-30 segundos mientras se instala...",
                    "Instalando componente necesario")

                Logger.Info("Instalando .NET Desktop Runtime 10 (silencioso)...")

                Dim psi As New ProcessStartInfo With {
                    .FileName        = instalador,
                    .Arguments       = "/install /quiet /norestart",
                    .UseShellExecute = True,
                    .Verb            = "runas"
                }

                Dim proceso = Process.Start(psi)
                proceso.WaitForExit()

                Logger.Info($"Instalación de runtime finalizada. Código: {proceso.ExitCode}")

                If proceso.ExitCode = 0 Then
                    Views.DialogoBTP.MostrarInformacion(
                        "Componente instalado correctamente." & vbCrLf &
                        "El programa se abrirá ahora.",
                        "Listo")
                    Return True
                Else
                    Views.DialogoBTP.MostrarAdvertencia(
                        "No se pudo completar la instalación del componente." & vbCrLf &
                        "Verifica tu conexión a internet o instala manualmente desde:" & vbCrLf &
                        "https://dotnet.microsoft.com/download/dotnet/10.0",
                        "Error de instalación")
                    Return False
                End If

            Catch ex As Exception
                Logger.Error("Falló la instalación del runtime", ex)
                Views.DialogoBTP.MostrarError(
                    "Ocurrió un error al instalar el componente necesario." & vbCrLf &
                    "Detalle: " & ex.Message,
                    "Error")
                Return False
            End Try
        End Function

        ' ── Helpers ────────────────────────────────────────────────────

        Private Shared Function ExtraerNumero(texto As String) As Integer
            Dim m = System.Text.RegularExpressions.Regex.Match(texto, "\d+")
            Return If(m.Success, Integer.Parse(m.Value), Integer.MaxValue)
        End Function

        Private Shared Function LimpiarNombre(nombre As String) As String
            Dim m = System.Text.RegularExpressions.Regex.Match(
                        nombre, "^Ejercicio\s+\d+\s+(.*)",
                        System.Text.RegularExpressions.RegexOptions.IgnoreCase)
            Return If(m.Success, m.Groups(1).Value.Trim(), nombre)
        End Function

    End Class

End Namespace
