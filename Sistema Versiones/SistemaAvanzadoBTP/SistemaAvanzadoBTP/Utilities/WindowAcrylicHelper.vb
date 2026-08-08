Imports System.Runtime.InteropServices
Imports System.Windows
Imports System.Windows.Interop

Namespace Utilities

    ''' <summary>
    ''' Activa el efecto de fondo translúcido nativo de Windows (Mica/Acrylic)
    ''' en una ventana WPF. Funciona en Windows 11 (build 22000+).
    ''' En versiones anteriores de Windows, la ventana simplemente se ve normal
    ''' (sin efecto, pero sin errores).
    ''' </summary>
    Public Module WindowAcrylicHelper

        Private Enum DWMWINDOWATTRIBUTE
            DWMWA_SYSTEMBACKDROP_TYPE = 38
            DWMWA_WINDOW_CORNER_PREFERENCE = 33
            DWMWA_USE_IMMERSIVE_DARK_MODE = 20
        End Enum

        ''' <summary>Tipos de fondo translúcido disponibles en Windows 11.</summary>
        Public Enum BackdropType
            Auto = 0
            Ninguno = 1
            Mica = 2          ' El fondo difuso estándar de Windows 11 (Explorador, Configuración)
            Acrylic = 3       ' Vidrio esmerilado más translúcido (con blur fuerte)
            MicaAlt = 4       ' Variante de Mica con más contraste
        End Enum

        Private Enum CornerPreference
            PorDefecto = 0
            DoNotRound = 1
            Round = 2
            RoundSmall = 3
        End Enum

        <DllImport("dwmapi.dll", PreserveSig:=True)>
        Private Function DwmSetWindowAttribute(hwnd As IntPtr,
                                                attribute As Integer,
                                                ByRef pvAttribute As Integer,
                                                cbAttribute As Integer) As Integer
        End Function

        ''' <summary>
        ''' Aplica el efecto de fondo translúcido a la ventana indicada.
        ''' Llamar DESPUÉS de que la ventana ya se mostró (Window.SourceInitialized
        ''' o en el evento Loaded), porque necesita el handle (HWND) ya creado.
        ''' </summary>
        Public Sub AplicarFondoTranslucido(ventana As Window, Optional tipo As BackdropType = BackdropType.Mica)
            Try
                Dim helper As New WindowInteropHelper(ventana)
                Dim hwnd As IntPtr = helper.Handle
                If hwnd = IntPtr.Zero Then
                    Logger.Warning("AplicarFondoTranslucido: hwnd es Zero, la ventana no tiene handle todavía")
                    Return
                End If

                ' Esquinas redondeadas (look nativo de Windows 11)
                Dim esquina As Integer = CInt(CornerPreference.Round)
                Dim resultadoEsquina As Integer = DwmSetWindowAttribute(
                    hwnd, CInt(DWMWINDOWATTRIBUTE.DWMWA_WINDOW_CORNER_PREFERENCE), esquina, 4)

                ' Fondo translúcido (Mica / Acrylic)
                Dim valor As Integer = CInt(tipo)
                Dim resultadoBackdrop As Integer = DwmSetWindowAttribute(
                    hwnd, CInt(DWMWINDOWATTRIBUTE.DWMWA_SYSTEMBACKDROP_TYPE), valor, 4)

                Logger.Info($"AplicarFondoTranslucido: hwnd={hwnd}, tipo={tipo}, " &
                            $"resultadoEsquina={resultadoEsquina} (0=OK), resultadoBackdrop={resultadoBackdrop} (0=OK)")

            Catch ex As Exception
                Logger.Warning($"No se pudo aplicar fondo translúcido: {ex.Message}")
            End Try
        End Sub

    End Module

End Namespace
