Imports System.Windows
Imports System.Windows.Input
Imports System.Windows.Threading

Namespace SistemaAvanzadoBTP.Views

    Partial Public Class SplashView
        Inherits Window

        Private timer As DispatcherTimer

        Public Sub New()
            InitializeComponent()
            timer = New DispatcherTimer()
            AddHandler timer.Tick, AddressOf Timer_Tick
            timer.Interval = New TimeSpan(0, 0, 3)
            timer.Start()
        End Sub

        Private Sub Timer_Tick(sender As Object, e As EventArgs)
            timer.Stop()
            Dim welcome As New WelcomeView()
            Utilities.TransicionVentana.TransicionarA(Me, welcome)
        End Sub

        Private Sub Window_MouseDown(sender As Object, e As MouseButtonEventArgs)
            Me.DragMove()
        End Sub

    End Class

End Namespace
