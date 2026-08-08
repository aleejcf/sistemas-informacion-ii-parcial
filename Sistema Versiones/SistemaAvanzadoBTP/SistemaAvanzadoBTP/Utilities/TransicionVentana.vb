Imports System.Windows
Imports System.Windows.Media.Animation

Namespace SistemaAvanzadoBTP.Utilities

    ''' <summary>
    ''' Helper de transiciones suaves entre ventanas. Aplica fade-in al mostrar
    ''' y fade-out al cerrar, dando sensación de continuidad en vez de "saltos".
    ''' </summary>
    Public Module TransicionVentana

        Private Const DURACION_MS As Integer = 220

        ''' <summary>Muestra la ventana con un fade-in suave desde transparente a opaca.</summary>
        Public Sub MostrarConFade(ventana As Window)
            ventana.Opacity = 0
            ventana.Show()

            Dim anim As New DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(DURACION_MS)) With {
                .EasingFunction = New QuadraticEase() With {.EasingMode = EasingMode.EaseOut}
            }
            ventana.BeginAnimation(Window.OpacityProperty, anim)
        End Sub

        ''' <summary>
        ''' Cierra la ventana actual con un fade-out, y al terminar muestra la siguiente con fade-in.
        ''' Esto crea la sensación de una transición continua entre pantallas.
        ''' </summary>
        Public Sub TransicionarA(ventanaActual As Window, ventanaNueva As Window)
            Dim anim As New DoubleAnimation(ventanaActual.Opacity, 0, TimeSpan.FromMilliseconds(DURACION_MS)) With {
                .EasingFunction = New QuadraticEase() With {.EasingMode = EasingMode.EaseIn}
            }

            AddHandler anim.Completed, Sub()
                                           ventanaActual.Close()
                                           MostrarConFade(ventanaNueva)
                                       End Sub

            ventanaActual.BeginAnimation(Window.OpacityProperty, anim)
        End Sub

    End Module

End Namespace
