Imports System.Windows
Imports System.Windows.Input

Namespace SistemaAvanzadoBTP.Views

    Partial Public Class WelcomeView
        Inherits Window

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub BtnRegistro_Click(sender As Object, e As RoutedEventArgs)
            Dim register As New RegisterView()
            register.Show()
            Me.Close()
        End Sub

        Private Sub BtnLogin_Click(sender As Object, e As RoutedEventArgs)
            Dim login As New LoginView()
            login.Show()
            Me.Close()
        End Sub

        Private Sub BtnSalir_Click(sender As Object, e As RoutedEventArgs)
            Application.Current.Shutdown()
        End Sub

        Private Sub Window_MouseDown(sender As Object, e As MouseButtonEventArgs)
            Me.DragMove()
        End Sub

    End Class

End Namespace
