Imports System.Windows
Imports System.Windows.Threading
Imports SistemaAvanzadoBTP.SistemaAvanzadoBTP.Views
Imports SistemaAvanzadoBTP.Views

Namespace SistemaAvanzadoBTP
    Partial Public Class App

        Private Sub App_Startup(sender As Object, e As StartupEventArgs) Handles Me.Startup
            Try
                System.Diagnostics.Debug.WriteLine("=== INICIANDO APLICACIÓN ===")

                ' Mostrar SplashView
                System.Diagnostics.Debug.WriteLine("Creando SplashView...")
                Dim splash As New SplashView()
                System.Diagnostics.Debug.WriteLine("SplashView creado, mostrando...")
                splash.Show()
                System.Diagnostics.Debug.WriteLine("SplashView mostrado")

            Catch ex As Exception
                System.Diagnostics.Debug.WriteLine("!!! ERROR EN STARTUP !!!")
                System.Diagnostics.Debug.WriteLine("Mensaje: " & ex.Message)
                System.Diagnostics.Debug.WriteLine("Stack: " & ex.StackTrace)
                If ex.InnerException IsNot Nothing Then
                    System.Diagnostics.Debug.WriteLine("Inner Exception: " & ex.InnerException.Message)
                    System.Diagnostics.Debug.WriteLine("Inner Stack: " & ex.InnerException.StackTrace)
                End If
                MessageBox.Show("Error en startup: " & ex.Message & vbCrLf & vbCrLf & ex.StackTrace, "ERROR", MessageBoxButton.OK, MessageBoxImage.Error)
                Me.Shutdown()
            End Try
        End Sub

        Private Sub App_DispatcherUnhandledException(sender As Object, e As DispatcherUnhandledExceptionEventArgs) Handles Me.DispatcherUnhandledException
            System.Diagnostics.Debug.WriteLine("!!! ERROR NO MANEJADO !!!")
            System.Diagnostics.Debug.WriteLine("Mensaje: " & e.Exception.Message)
            System.Diagnostics.Debug.WriteLine("Stack: " & e.Exception.StackTrace)
            MessageBox.Show("Error: " & e.Exception.Message & vbCrLf & vbCrLf & e.Exception.StackTrace, "ERROR", MessageBoxButton.OK, MessageBoxImage.Error)
            e.Handled = False
        End Sub

    End Class
End Namespace