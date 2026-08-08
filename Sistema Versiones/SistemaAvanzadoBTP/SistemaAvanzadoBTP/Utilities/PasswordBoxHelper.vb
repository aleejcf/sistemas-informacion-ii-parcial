Imports System.Windows
Imports System.Windows.Controls

Namespace SistemaAvanzadoBTP.Utilities
    Public Class PasswordBoxHelper
        Public Shared Function GetAttachedPassword(obj As DependencyObject) As String
            Return CStr(obj.GetValue(AttachedPasswordProperty))
        End Function

        Public Shared Sub SetAttachedPassword(obj As DependencyObject, value As String)
            obj.SetValue(AttachedPasswordProperty, value)
        End Sub

        Public Shared ReadOnly AttachedPasswordProperty As DependencyProperty =
            DependencyProperty.RegisterAttached(
                "AttachedPassword",
                GetType(String),
                GetType(PasswordBoxHelper),
                New PropertyMetadata(String.Empty, New PropertyChangedCallback(AddressOf OnPasswordChanged)))

        Private Shared Sub OnPasswordChanged(d As DependencyObject, e As DependencyPropertyChangedEventArgs)
            Dim passwordBox As PasswordBox = CType(d, PasswordBox)
            If passwordBox IsNot Nothing Then
                passwordBox.Password = e.NewValue.ToString()
            End If
        End Sub
    End Class
End Namespace
