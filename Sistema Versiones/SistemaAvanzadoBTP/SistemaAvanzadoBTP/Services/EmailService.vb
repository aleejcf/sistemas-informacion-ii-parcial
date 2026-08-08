Imports System.Net
Imports System.Net.Mail
Imports System.Threading.Tasks

Public Class EmailService

    Public Shared Async Function EnviarCodigoRecuperacion(emailDestino As String,
                                                          codigo As String) As Task(Of Boolean)
        If String.IsNullOrWhiteSpace(AppSettings.EmailRemitente) OrElse
           String.IsNullOrWhiteSpace(AppSettings.EmailAppPassword) Then
            Logger.Warning("EmailService: credenciales no configuradas en App.config")
            Return False
        End If
        Try
            Using smtp As New SmtpClient(AppSettings.EmailSmtpServer, AppSettings.EmailSmtpPuerto)
                smtp.EnableSsl = True
                smtp.Credentials = New NetworkCredential(AppSettings.EmailRemitente,
                                                         AppSettings.EmailAppPassword)
                Using mail As New MailMessage(AppSettings.EmailRemitente, emailDestino,
                                              "Código de Recuperación — BTP Informática",
                                              ConstruirEmailHtml(codigo))
                    mail.IsBodyHtml = True
                    Await smtp.SendMailAsync(mail)
                End Using
            End Using
            Logger.Info($"Email enviado a: {emailDestino}")
            Return True
        Catch ex As Exception
            Logger.Error($"EmailService: fallo al enviar a {emailDestino}", ex)
            Return False
        End Try
    End Function

    Private Shared Function ConstruirEmailHtml(codigo As String) As String
        Return $"<!DOCTYPE html><html lang='es'><head><meta charset='UTF-8'>
<style>
  body{{margin:0;padding:0;background:#f0f4f8;font-family:'Segoe UI',Arial,sans-serif;}}
  .wrap{{max-width:520px;margin:30px auto;}}
  .header{{background:linear-gradient(135deg,#E63946,#c62828);padding:30px;text-align:center;border-radius:12px 12px 0 0;}}
  .header h1{{color:#fff;margin:0;font-size:22px;}}
  .body{{background:#fff;padding:30px 36px;}}
  .body p{{color:#444;line-height:1.6;margin:0 0 14px;}}
  .code-box{{background:#00BCD4;border-radius:10px;text-align:center;padding:20px;margin:24px 0;}}
  .code-box span{{color:#fff;font-size:34px;font-weight:700;letter-spacing:8px;}}
  .notice{{background:#fff8e1;border-left:4px solid #FFC107;padding:12px 16px;border-radius:4px;font-size:13px;color:#795548;}}
  .footer{{background:#f8f9fa;padding:18px;text-align:center;border-radius:0 0 12px 12px;font-size:12px;color:#999;}}
</style></head>
<body><div class='wrap'>
  <div class='header'><h1>🔐 Recuperación de Contraseña</h1></div>
  <div class='body'>
    <p>Hola, usa el siguiente código para restablecer tu contraseña:</p>
    <div class='code-box'><span>{codigo}</span></div>
    <div class='notice'>⏱ Expira en <strong>30 minutos</strong>.</div>
  </div>
  <div class='footer'>© {DateTime.Now.Year} BTP Informática · Sistema Avanzado v2.0</div>
</div></body></html>"
    End Function

End Class
