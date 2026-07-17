Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms
Imports TaTU_CS_CLMS.Controls
Imports TaTU_CS_CLMS.Services

Namespace TaTU_CS_CLMS.Forms
    Public Partial Class LoginForm
        Inherits Form

        Public Sub New()
            InitializeComponent()
            ThemeSetup()
        End Sub

        Private Sub ThemeSetup()
            BackColor = ThemeManager.BackgroundColor
            lblTitle.ForeColor = ThemeManager.TextColor
            lblSubtitle.ForeColor = Color.FromArgb(75, 85, 99)
            btnLogin.BackColor = ThemeManager.PrimaryColor
            btnLogin.ForeColor = Color.White
        End Sub

        Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
            Try
                Dim username = txtUsername.Text.Trim()
                Dim password = txtPassword.Text

                If String.IsNullOrWhiteSpace(username) OrElse String.IsNullOrWhiteSpace(password) Then
                    MessageBox.Show("Please enter your username and password.", "Login Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                Dim user = UserService.Authenticate(username, password)
                If user Is Nothing Then
                    MessageBox.Show("Invalid username or password.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                Dim mainForm As MainForm = Nothing
                Try
                    mainForm = New MainForm(user)
                    Hide()
                    mainForm.ShowDialog()
                Catch ex As Exception
                    LogException(ex, "MainForm Initialization Error")
                    MessageBox.Show($"An error occurred while opening the dashboard.\n\n{ex.Message}\n\nSee TaTU_CS_CLMS-error.log for details.", "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    If mainForm IsNot Nothing Then
                        mainForm.Dispose()
                    End If
                End Try
                Close()
            Catch ex As Exception
                LogException(ex, "Login Error")
                MessageBox.Show($"An error occurred while attempting to login.\n\n{ex.Message}\n\nSee TaTU_CS_CLMS-error.log in the application folder for details.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Shared Sub LogException(ex As Exception, context As String)
            Try
                Dim logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TaTU_CS_CLMS-error.log")
                Dim text = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {context}{Environment.NewLine}{ex}{Environment.NewLine}{Environment.NewLine}"
                File.AppendAllText(logPath, text)
            Catch
            End Try
        End Sub
    End Class
End Namespace
