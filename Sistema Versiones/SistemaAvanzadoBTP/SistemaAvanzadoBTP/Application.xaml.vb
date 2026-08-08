Imports System.Windows
Imports System.Windows.Threading


Namespace SistemaAvanzadoBTP

    Partial Public Class App

        Private Sub App_Startup(sender As Object, e As StartupEventArgs)
            Logger.Info("Sistema BTP Iniciando v2.0")

            ' Deja lista la plantilla del correo en %APPDATA%. No configurarla no
            ' rompe nada: sin credenciales el envio simplemente no se intenta.
            AppSettings.CrearPlantillaCorreoSiFalta()

            If Not DatabaseConnection.PuedeConectar() Then
                Logger.Error("Sin conexión a la base de datos al arrancar")
                Views.DialogoBTP.MostrarError(
                    "No se pudo conectar a la base de datos." & vbCrLf & vbCrLf &
                    "Verifica que SQL Server esté activo." & vbCrLf & vbCrLf &
                    $"Servidor: {AppSettings.DbServer}" & vbCrLf &
                    $"Base de datos: {AppSettings.DbDatabase}",
                    "Error de Conexión")
                Application.Current.Shutdown()
                Return
            End If

            Logger.Info("Conexión a BD verificada ✓")

            ' ── Música de fondo — inicia una sola vez aquí y persiste toda la sesión
            MusicaService.Iniciar()

            Try
                Dim splash As New SistemaAvanzadoBTP.Views.SplashView()
                splash.Show()
            Catch ex As Exception
                Logger.Error("Error mostrando SplashView", ex)
                Views.DialogoBTP.MostrarError("Error al iniciar: " & ex.Message, "Error")
                Application.Current.Shutdown()
            End Try
        End Sub

        Private Sub App_DispatcherUnhandledException(sender As Object,
                                                      e As DispatcherUnhandledExceptionEventArgs)
            Logger.Error("ERROR NO MANEJADO", e.Exception)
            Views.DialogoBTP.MostrarError(
                "Ocurrió un error inesperado:" & vbCrLf & e.Exception.Message & vbCrLf & vbCrLf &
                "El error fue registrado en el archivo de logs.",
                "Error del Sistema")
            e.Handled = True
        End Sub

    End Class

End Namespace
