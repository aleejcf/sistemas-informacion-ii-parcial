Imports System.Windows.Threading
Imports System.Windows
Imports System.Windows.Input

Namespace SistemaAvanzadoBTP.Views
    Partial Public Class SplashView
        Inherits Window

        Private timer As DispatcherTimer

        Public Sub New()
            InitializeComponent()
            timer = New DispatcherTimer()
            AddHandler timer.Tick, AddressOf Timer_Tick
            timer.Interval = New TimeSpan(0, 0, 3) ' 3 segundos
            timer.Start()
        End Sub

        Private Sub Timer_Tick(sender As Object, e As EventArgs)
            timer.Stop()
            Dim welcome As New WelcomeView()
            welcome.Show()
            Me.Close()
        End Sub

        Private Sub Window_MouseDown(sender As Object, e As MouseButtonEventArgs)
            Me.DragMove()
        End Sub
    End Class
End Namespace
