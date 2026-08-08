Imports System.Windows
Imports System.Windows.Threading

Namespace SistemaAvanzadoBTP

    Partial Public Class App

        Private Sub App_Startup(sender As Object, e As StartupEventArgs)
            Logger.Info("Sistema BTP Iniciando v2.0")

            If Not DatabaseConnection.PuedeConectar() Then
                Logger.Error("Sin conexión a la base de datos al arrancar")
                MessageBox.Show(
                    "No se pudo conectar a la base de datos." & vbCrLf & vbCrLf &
                    "Verifica que SQL Server esté activo." & vbCrLf & vbCrLf &
                    $"Archivo BD: {AppSettings.DbArchivo}",
                    "Error de Conexión", MessageBoxButton.OK, MessageBoxImage.Error)
                Application.Current.Shutdown()
                Return
            End If

            Logger.Info("Conexión a BD verificada ✓")

            Try
                Dim splash As New SistemaAvanzadoBTP.Views.SplashView()
                splash.Show()
            Catch ex As Exception
                Logger.Error("Error mostrando SplashView", ex)
                MessageBox.Show("Error al iniciar: " & ex.Message, "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error)
                Application.Current.Shutdown()
            End Try
        End Sub

        Private Sub App_DispatcherUnhandledException(sender As Object,
                                                      e As DispatcherUnhandledExceptionEventArgs)
            Logger.Error("ERROR NO MANEJADO", e.Exception)
            MessageBox.Show(
                "Ocurrió un error inesperado:" & vbCrLf & e.Exception.Message & vbCrLf & vbCrLf &
                "El error fue registrado en el archivo de logs.",
                "Error del Sistema", MessageBoxButton.OK, MessageBoxImage.Error)
            e.Handled = True
        End Sub

    End Class

End Namespace
