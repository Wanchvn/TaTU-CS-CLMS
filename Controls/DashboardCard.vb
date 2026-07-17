Imports System.Drawing
Imports System.Windows.Forms

Namespace TaTU_CS_CLMS.Controls
    Public Class DashboardCard
        Inherits Panel

        Private titleLabel As Label
        Private valueLabel As Label
        Private iconBox As PictureBox
        Private descrLabel As Label

        Public Property Title As String
            Get
                Return titleLabel.Text
            End Get
            Set(value As String)
                titleLabel.Text = value
            End Set
        End Property

        Public Property ValueText As String
            Get
                Return valueLabel.Text
            End Get
            Set(value As String)
                valueLabel.Text = value
            End Set
        End Property

        Public Property DescriptionText As String
            Get
                Return descrLabel.Text
            End Get
            Set(value As String)
                descrLabel.Text = value
            End Set
        End Property

        Public Property Icon As Image
            Get
                Return iconBox.Image
            End Get
            Set(value As Image)
                iconBox.Image = value
            End Set
        End Property

        Public Sub New()
            BackColor = Color.White
            BorderStyle = BorderStyle.None
            Radius = 20
            SetupControls()
            Padding = New Padding(16)
            Margin = New Padding(8)
        End Sub

        Public Property Radius As Integer

        Private Sub SetupControls()
            titleLabel = New Label() With {
                .AutoSize = True,
                .Font = New Font("Segoe UI", 9.75F, FontStyle.Regular),
                .ForeColor = Color.FromArgb(75, 85, 99),
                .Text = "Title"
            }
            valueLabel = New Label() With {
                .AutoSize = True,
                .Font = New Font("Segoe UI Semibold", 24F, FontStyle.Bold),
                .ForeColor = Color.FromArgb(17, 24, 39),
                .Text = "0"
            }
            descrLabel = New Label() With {
                .AutoSize = True,
                .Font = New Font("Segoe UI", 9F, FontStyle.Regular),
                .ForeColor = Color.FromArgb(107, 114, 128),
                .Text = "Description"
            }
            iconBox = New PictureBox() With {
                .Size = New Size(36, 36),
                .SizeMode = PictureBoxSizeMode.Zoom,
                .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
                .Image = Nothing
            }

            Controls.Add(iconBox)
            Controls.Add(titleLabel)
            Controls.Add(valueLabel)
            Controls.Add(descrLabel)
        End Sub

        Protected Overrides Sub OnLayout(levent As LayoutEventArgs)
            MyBase.OnLayout(levent)
            If iconBox Is Nothing OrElse titleLabel Is Nothing OrElse valueLabel Is Nothing OrElse descrLabel Is Nothing Then
                Return
            End If

            iconBox.Location = New Point(Width - iconBox.Width - 20, 20)
            titleLabel.Location = New Point(20, 20)
            valueLabel.Location = New Point(20, titleLabel.Bottom + 12)
            descrLabel.Location = New Point(20, valueLabel.Bottom + 8)
        End Sub

        Protected Overrides Sub OnPaint(pe As PaintEventArgs)
            MyBase.OnPaint(pe)
            Using brush = New SolidBrush(BackColor)
                pe.Graphics.FillRoundedRectangle(brush, ClientRectangle, Radius)
            End Using
        End Sub
    End Class

    Public Module GraphicsExtensions
        <System.Runtime.CompilerServices.Extension>
        Public Sub FillRoundedRectangle(g As Graphics, brush As Brush, rect As Rectangle, radius As Integer)
            Using path = New Drawing2D.GraphicsPath()
                path.AddArc(rect.X, rect.Y, radius, radius, 180, 90)
                path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90)
                path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90)
                path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90)
                path.CloseFigure()
                g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
                g.FillPath(brush, path)
            End Using
        End Sub
    End Module
End Namespace
