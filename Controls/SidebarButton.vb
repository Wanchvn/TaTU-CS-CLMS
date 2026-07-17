Imports System.Drawing
Imports System.Windows.Forms

Namespace TaTU_CS_CLMS.Controls
    Public Class SidebarButton
        Inherits Button

        Public Sub New()
            FlatStyle = FlatStyle.Flat
            FlatAppearance.BorderSize = 0
            Height = 50
            TextAlign = ContentAlignment.MiddleLeft
            Padding = New Padding(18, 0, 0, 0)
            Font = New Font("Segoe UI", 10F, FontStyle.Regular)
            ForeColor = Color.White
            BackColor = ThemeManager.SidebarColor
            Cursor = Cursors.Hand
        End Sub

        Protected Overrides Sub OnPaint(pe As PaintEventArgs)
            MyBase.OnPaint(pe)
            If MouseIsOver Then
                BackColor = Color.FromArgb(30, 41, 59)
            ElseIf Focused OrElse MyBase.FlatAppearance.BorderSize > 0 Then
                BackColor = Color.FromArgb(15, 23, 42)
            Else
                BackColor = ThemeManager.SidebarColor
            End If
        End Sub

        Protected Overrides Sub OnMouseEnter(e As EventArgs)
            MyBase.OnMouseEnter(e)
            BackColor = Color.FromArgb(30, 41, 59)
        End Sub

        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            MyBase.OnMouseLeave(e)
            BackColor = ThemeManager.SidebarColor
        End Sub

        Private ReadOnly Property MouseIsOver As Boolean
            Get
                Dim client = PointToClient(Cursor.Position)
                Return ClientRectangle.Contains(client)
            End Get
        End Property
    End Class
End Namespace
