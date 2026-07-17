Imports System.Drawing
Imports System.Windows.Forms

Namespace TaTU_CS_CLMS.Controls
    Public Class HeaderBar
        Inherits Panel

        Private titleLabel As Label
        Private subtitleLabel As Label

        Public Sub New()
            Height = 100
            Dock = DockStyle.Top
            BackColor = Color.White
            Padding = New Padding(24, 20, 24, 12)
            SetupControls()
        End Sub

        Private Sub SetupControls()
            titleLabel = New Label() With {
                .AutoSize = True,
                .Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold),
                .ForeColor = ThemeManager.TextColor,
                .Text = "Tamale Technical University"
            }
            subtitleLabel = New Label() With {
                .AutoSize = True,
                .Font = New Font("Segoe UI", 10F, FontStyle.Regular),
                .ForeColor = Color.FromArgb(75, 85, 99),
                .Text = "Computer Science Department | Computer Lab Management System"
            }
            Controls.Add(titleLabel)
            Controls.Add(subtitleLabel)
        End Sub

        Protected Overrides Sub OnLayout(levent As LayoutEventArgs)
            MyBase.OnLayout(levent)
            titleLabel.Location = New Point(24, 16)
            subtitleLabel.Location = New Point(24, titleLabel.Bottom + 8)
        End Sub
    End Class
End Namespace
