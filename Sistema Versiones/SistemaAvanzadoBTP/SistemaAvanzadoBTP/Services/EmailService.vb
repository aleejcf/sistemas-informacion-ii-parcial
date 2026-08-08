Imports System
Imports System.Net
Imports System.Net.Mail
Imports System.Threading.Tasks

Namespace SistemaAvanzadoBTP.Services
    Public Class EmailService
        ' Las credenciales NO van escritas aquí. Estaban, y por eso esta versión
        ' repartió una contraseña de aplicación de Gmail real dentro del código
        ' fuente y dentro del .zip que se entregó con ella.
        '
        ' Se leen de variables de entorno, que es lo más simple que funciona sin
        ' añadir dependencias a un proyecto ya entregado. Ojo: ponerlas en
        ' App.config NO habría servido —las versiones posteriores lo hicieron y
        ' siguió viajando con el proyecto—, porque App.config es parte del
        ' proyecto y se entrega con él.
        '
        '   setx BTP_EMAIL_REMITENTE "tucorreo@gmail.com"
        '   setx BTP_EMAIL_CLAVE     "tu contraseña de aplicación"
        Private Shared ReadOnly SenderEmail As String =
            If(Environment.GetEnvironmentVariable("BTP_EMAIL_REMITENTE"), "")
        Private Shared ReadOnly AppPassword As String =
            If(Environment.GetEnvironmentVariable("BTP_EMAIL_CLAVE"), "")
        Private Const SmtpServer As String = "smtp.gmail.com"
        Private Const SmtpPort As Integer = 587

        Public Shared Async Function EnviarCodigoRecuperacion(emailDestino As String, codigo As String) As Task(Of Boolean)
            ' Sin credenciales no se intenta el envío. Devuelve False, que es lo
            ' que esta versión ya usaba para "no se pudo enviar".
            If String.IsNullOrWhiteSpace(SenderEmail) OrElse String.IsNullOrWhiteSpace(AppPassword) Then
                Return False
            End If

            Try
                Using smtpClient As New SmtpClient(SmtpServer, SmtpPort)
                    smtpClient.EnableSsl = True
                    smtpClient.Credentials = New NetworkCredential(SenderEmail, AppPassword)

                    Dim asunto As String = "Código de Recuperación de Contraseña - BTP Informática"
                    Dim cuerpo As String = String.Format("
                        <!DOCTYPE html>
                        <html>
                        <head>
                            <style>
                                body {{ font-family: Arial, sans-serif; background-color: #f4f4f4; }}
                                .container {{ max-width: 500px; margin: 20px auto; background: white; padding: 20px; border-radius: 8px; box-shadow: 0 0 10px rgba(0,0,0,0.1); }}
                                .header {{ color: #E63946; text-align: center; margin-bottom: 20px; }}
                                .codigo {{ background: #00BCD4; color: white; font-size: 24px; font-weight: bold; text-align: center; padding: 15px; border-radius: 5px; margin: 20px 0; }}
                                .footer {{ color: #999; text-align: center; font-size: 12px; margin-top: 20px; }}
                            </style>
                        </head>
                        <body>
                            <div class='container'>
                                <div class='header'>
                                    <h2>🔐 Recuperación de Contraseña</h2>
                                </div>
                                <p>Hola,</p>
                                <p>Has solicitado recuperar tu contraseña. Usa el siguiente código para continuar:</p>
                                <div class='codigo'>{0}</div>
                                <p><strong>Este código expira en 30 minutos.</strong></p>
                                <p>Si no solicitaste esto, ignora este correo.</p>
                                <div class='footer'>
                                    <p>© 2026 BTP Informática - Sistema Avanzado</p>
                                </div>
                            </div>
                        </body>
                        </html>", codigo)

                    Using mailMessage As New MailMessage(SenderEmail, emailDestino, asunto, cuerpo)
                        mailMessage.IsBodyHtml = True
                        Await smtpClient.SendMailAsync(mailMessage)
                        Return True
                    End Using
                End Using
            Catch ex As Exception
                System.Diagnostics.Debug.WriteLine($"Error enviando email: {ex.Message}")
                Return False
            End Try
        End Function
    End Class
End Namespace
