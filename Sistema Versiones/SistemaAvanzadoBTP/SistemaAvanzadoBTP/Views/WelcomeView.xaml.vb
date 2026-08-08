Imports System.Windows
Imports System.Windows.Input
Namespace SistemaAvanzadoBTP.Views
    Partial Public Class WelcomeView
        Inherits Window
        Public Sub New()
            InitializeComponent()
        End Sub
        Private Sub BtnRegistro_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            Dim register As New RegisterView()
            Utilities.TransicionVentana.TransicionarA(Me, register)
        End Sub
        Private Sub BtnLogin_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            Dim login As New LoginView()
            Utilities.TransicionVentana.TransicionarA(Me, login)
        End Sub
        Private Sub BtnSalir_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            Application.Current.Shutdown()
        End Sub

        Private Sub Window_MouseDown(sender As Object, e As MouseButtonEventArgs)
            Me.DragMove()
        End Sub
    End Class
End Namespace
