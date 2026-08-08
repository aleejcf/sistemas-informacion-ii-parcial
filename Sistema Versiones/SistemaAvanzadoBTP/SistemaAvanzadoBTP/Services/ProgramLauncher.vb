Imports System
Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.IO
Imports System.Linq

Namespace SistemaAvanzadoBTP.Services
    Public Class Programa
        Public Property Nombre As String
        Public Property RutaEjecutable As String
        Public Property RutaIcono As String
    End Class

    Public Class ProgramLauncher
        Private Const RutaProgramas As String = "C:\Users\Alejandro Calderon\Downloads\Compressed\Programas Alejandro Calderon"

        Public Shared Function ObtenerProgramas() As List(Of Programa)
            Dim programas As New List(Of Programa)

            Try
                Dim dirInfo As New DirectoryInfo(RutaProgramas)

                If Not dirInfo.Exists Then
                    System.Diagnostics.Debug.WriteLine("ERROR: La ruta no existe: " & RutaProgramas)
                    Return programas
                End If

                Dim carpetas As DirectoryInfo() = dirInfo.GetDirectories()
                System.Diagnostics.Debug.WriteLine("=== BUSCANDO PROGRAMAS ===")
                System.Diagnostics.Debug.WriteLine("Carpetas encontradas: " & carpetas.Length)

                For Each carpeta In carpetas
                    ' Saltar carpetas que no son programas
                    If carpeta.Name = "imagenes" OrElse carpeta.Name = "musica" Then
                        Continue For
                    End If

                    ' Buscar todos los .exe recursivamente en la carpeta
                    Dim todosLosExes As FileInfo() = carpeta.GetFiles("*.exe", SearchOption.AllDirectories)

                    System.Diagnostics.Debug.WriteLine("Carpeta: " & carpeta.Name & " - EXEs encontrados: " & todosLosExes.Length)

                    If todosLosExes.Length > 0 Then
                        ' Tomar el primer .exe encontrado
                        Dim rutaExeEncontrada As String = todosLosExes(0).FullName

                        programas.Add(New Programa With {
                    .Nombre = carpeta.Name,
                    .RutaEjecutable = rutaExeEncontrada,
                    .RutaIcono = Nothing
                })

                        System.Diagnostics.Debug.WriteLine("✓ Programa agregado: " & carpeta.Name & " -> " & rutaExeEncontrada)
                    Else
                        System.Diagnostics.Debug.WriteLine("✗ No se encontró .exe en: " & carpeta.Name)
                    End If
                Next

                ' Ordenar de forma inteligente (por número)
                Dim programasOrdenados = programas.OrderBy(Function(p) ExtraerNumero(p.Nombre)).ThenBy(Function(p) p.Nombre).ToList()

                System.Diagnostics.Debug.WriteLine("=== TOTAL DE PROGRAMAS CARGADOS: " & programasOrdenados.Count & " ===")

                Return programasOrdenados
            Catch ex As Exception
                System.Diagnostics.Debug.WriteLine("ERROR en ObtenerProgramas: " & ex.Message)
                System.Diagnostics.Debug.WriteLine(ex.StackTrace)
                Return New List(Of Programa)
            End Try
        End Function

        Private Shared Function ExtraerNumero(texto As String) As Integer
            Dim match = System.Text.RegularExpressions.Regex.Match(texto, "\d+")
            If match.Success Then
                Return Integer.Parse(match.Value)
            End If
            Return Integer.MaxValue ' Si no tiene número, va al final
        End Function

        Public Shared Function LanzarPrograma(rutaEjecutable As String) As Boolean
            Try
                Dim psi As New ProcessStartInfo With {
                    .FileName = rutaEjecutable,
                    .UseShellExecute = True
                }

                Process.Start(psi)
                Return True
            Catch ex As Exception
                System.Diagnostics.Debug.WriteLine($"Error lanzando programa: {ex.Message}")
                Return False
            End Try
        End Function
    End Class
End Namespace
