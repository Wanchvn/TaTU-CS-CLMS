Imports System.Drawing
Imports System.IO

Namespace TaTU_CS_CLMS.Controls
    Public Module IconFactory
        Public Function CreateIcon(kind As String, Optional size As Integer = 36) As Image
            If String.IsNullOrEmpty(kind) Then kind = "default"
            Dim baseDir = AppDomain.CurrentDomain.BaseDirectory
            Dim assetsDir = Path.Combine(baseDir, "Assets")
            Dim pngPath = Path.Combine(assetsDir, kind & ".png")
            Dim jpgPath = Path.Combine(assetsDir, kind & ".jpg")
            Try
                If File.Exists(pngPath) Then
                    Using img = Image.FromFile(pngPath)
                        Return New Bitmap(img, New Size(size, size))
                    End Using
                End If
                If File.Exists(jpgPath) Then
                    Using img = Image.FromFile(jpgPath)
                        Return New Bitmap(img, New Size(size, size))
                    End Using
                End If
            Catch
                ' fall back to generated icon
            End Try

            Dim bmp = New Bitmap(size, size)
            Using g = Graphics.FromImage(bmp)
                g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
                g.Clear(Color.Transparent)

                Dim bg As Color = Color.FromArgb(59, 130, 246)
                Select Case kind?.ToLower()
                    Case "students", "student", "user"
                        bg = Color.FromArgb(16, 185, 129)
                    Case "computers", "computer"
                        bg = Color.FromArgb(99, 102, 241)
                    Case "network", "networkicon"
                        bg = Color.FromArgb(234, 88, 12)
                    Case "maintenance", "wrench", "repair"
                        bg = Color.FromArgb(249, 115, 22)
                    Case "reservation", "calendar"
                        bg = Color.FromArgb(16, 185, 129)
                    Case "reports", "analytics", "chart"
                        bg = Color.FromArgb(236, 72, 153)
                    Case "settings", "gear"
                        bg = Color.FromArgb(107, 114, 128)
                    Case "university", "logo"
                        bg = Color.FromArgb(250, 204, 21)
                    Case Else
                        bg = Color.FromArgb(59, 130, 246)
                End Select

                Using brush = New SolidBrush(bg)
                    g.FillEllipse(brush, 0, 0, size - 1, size - 1)
                End Using

                Dim glyph = If(String.IsNullOrEmpty(kind), "?", kind.Substring(0, 1).ToUpper())
                Dim fontSize = Math.Max(10, CInt(size * 0.5))
                Using font = New Font("Segoe UI", fontSize, FontStyle.Bold, GraphicsUnit.Pixel)
                    Dim fm = g.MeasureString(glyph, font)
                    Using brush = New SolidBrush(Color.White)
                        g.DrawString(glyph, font, brush, (size - fm.Width) / 2, (size - fm.Height) / 2)
                    End Using
                End Using
            End Using
            Return bmp
        End Function
    End Module
End Namespace
