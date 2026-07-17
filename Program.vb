Imports System
Imports System.IO
Imports System.Windows.Forms
Imports TaTU_CS_CLMS.Services

Namespace TaTU_CS_CLMS
    Friend Module Program
        <STAThread>
        Public Sub Main()
            Application.EnableVisualStyles()
            Application.SetCompatibleTextRenderingDefault(False)
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException)
            AddHandler Application.ThreadException, AddressOf HandleThreadException
            AddHandler AppDomain.CurrentDomain.UnhandledException, AddressOf HandleAppDomainException

            DatabaseHelper.InitializeDatabase()
            Application.Run(New Forms.LoginForm())
        End Sub

        Private Sub HandleThreadException(sender As Object, e As Threading.ThreadExceptionEventArgs)
            LogException(e.Exception, "UI Thread Exception")
            MessageBox.Show($"An unexpected error occurred. See TaTU_CS_CLMS-error.log for details.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Sub

        Private Sub HandleAppDomainException(sender As Object, e As UnhandledExceptionEventArgs)
            Dim ex = TryCast(e.ExceptionObject, Exception)
            If ex IsNot Nothing Then
                LogException(ex, "AppDomain Exception")
            End If
            MessageBox.Show($"An unexpected error occurred. See TaTU_CS_CLMS-error.log for details.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Sub

        Private Sub LogException(ex As Exception, context As String)
            Try
                Dim logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TaTU_CS_CLMS-error.log")
                Dim text = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {context}{Environment.NewLine}{ex}{Environment.NewLine}{Environment.NewLine}"
                File.AppendAllText(logPath, text)
            Catch
            End Try
        End Sub
    End Module
End Namespace
