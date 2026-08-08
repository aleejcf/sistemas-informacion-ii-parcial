Imports System.Windows
Imports System.Windows.Input

Namespace SistemaAvanzadoBTP.Views

    ''' <summary>Tipo de diálogo a mostrar — determina íconos y botones visibles.</summary>
    Public Enum TipoDialogoBTP
        Informacion
        ErrorGrave
        Advertencia
        Pregunta
    End Enum

    ''' <summary>Resultado de un diálogo de tipo Pregunta.</summary>
    Public Enum ResultadoDialogoBTP
        Si
        No
        Aceptado
    End Enum

    Partial Public Class DialogoBTP
        Inherits Window

        Private _resultado As ResultadoDialogoBTP = ResultadoDialogoBTP.No

        Public Sub New()
            InitializeComponent()
        End Sub

        ' ── API pública estática — se usa igual que MessageBox.Show ──────────

        ''' <summary>Muestra un diálogo informativo con un solo botón "Aceptar".</summary>
        Public Shared Sub MostrarInformacion(mensaje As String, Optional titulo As String = "BTP Informática")
            Mostrar(mensaje, titulo, TipoDialogoBTP.Informacion)
        End Sub

        ''' <summary>Muestra un diálogo de error con un solo botón "Aceptar".</summary>
        Public Shared Sub MostrarError(mensaje As String, Optional titulo As String = "Error")
            Mostrar(mensaje, titulo, TipoDialogoBTP.ErrorGrave)
        End Sub

        ''' <summary>Muestra un diálogo de advertencia con un solo botón "Aceptar".</summary>
        Public Shared Sub MostrarAdvertencia(mensaje As String, Optional titulo As String = "Atención")
            Mostrar(mensaje, titulo, TipoDialogoBTP.Advertencia)
        End Sub

        ''' <summary>Muestra un diálogo de pregunta con botones "Sí" / "No". Devuelve True si el usuario eligió Sí.</summary>
        Public Shared Function MostrarPregunta(mensaje As String, Optional titulo As String = "Confirmar") As Boolean
            Dim dialogo As New DialogoBTP()
            dialogo.ConfigurarContenido(mensaje, titulo, TipoDialogoBTP.Pregunta)
            dialogo.ShowDialog()
            Return dialogo._resultado = ResultadoDialogoBTP.Si
        End Function

        Private Shared Sub Mostrar(mensaje As String, titulo As String, tipo As TipoDialogoBTP)
            Dim dialogo As New DialogoBTP()
            dialogo.ConfigurarContenido(mensaje, titulo, tipo)
            dialogo.ShowDialog()
        End Sub

        ' ── Configuración interna ─────────────────────────────────────────────

        Private Sub ConfigurarContenido(mensaje As String, titulo As String, tipo As TipoDialogoBTP)
            TxtMensaje.Text = mensaje
            TxtTitulo.Text  = titulo

            Select Case tipo
                Case TipoDialogoBTP.Informacion
                    TxtIcono.Text = "ℹ️"
                    SoundPlayer.Click()        ' Informativo → click neutro
                    MostrarBotonUnico()
                Case TipoDialogoBTP.ErrorGrave
                    TxtIcono.Text = "✗"
                    SoundPlayer.Error()        ' Error grave → sonido de error
                    MostrarBotonUnico()
                Case TipoDialogoBTP.Advertencia
                    TxtIcono.Text = "⚠️"
                    SoundPlayer.Error()        ' Advertencia → sonido de error (alternativo)
                    MostrarBotonUnico()
                Case TipoDialogoBTP.Pregunta
                    TxtIcono.Text = "❓"
                    SoundPlayer.Click()        ' Pregunta → click neutro
                    MostrarBotonesSiNo()
            End Select
        End Sub

        Private Sub MostrarBotonUnico()
            BtnSi.Visibility     = Visibility.Collapsed
            BtnNo.Visibility     = Visibility.Collapsed
            BtnAceptar.Visibility = Visibility.Visible
            BtnAceptar.Focus()
        End Sub

        Private Sub MostrarBotonesSiNo()
            BtnSi.Visibility      = Visibility.Visible
            BtnNo.Visibility      = Visibility.Visible
            BtnAceptar.Visibility = Visibility.Collapsed
            BtnNo.Focus()
        End Sub

        ' ── Botones ───────────────────────────────────────────────────────────

        Private Sub BtnSi_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Exito()
            _resultado = ResultadoDialogoBTP.Si
            Me.Close()
        End Sub

        Private Sub BtnNo_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            _resultado = ResultadoDialogoBTP.No
            Me.Close()
        End Sub

        Private Sub BtnAceptar_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            _resultado = ResultadoDialogoBTP.Aceptado
            Me.Close()
        End Sub

        Private Sub Window_MouseDown(sender As Object, e As MouseButtonEventArgs)
            Me.DragMove()
        End Sub

    End Class

End Namespace
