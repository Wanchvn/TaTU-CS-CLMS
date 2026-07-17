Imports System.Drawing

Namespace TaTU_CS_CLMS.Controls
    Public Enum ThemeMode
        Light
        Dark
    End Enum

    Public NotInheritable Class ThemeManager
        Private Sub New()
        End Sub

        Public Shared ReadOnly Property PrimaryColor As Color = Color.FromArgb(37, 99, 235)
        Public Shared ReadOnly Property BackgroundColor As Color = Color.FromArgb(248, 250, 252)
        Public Shared ReadOnly Property SidebarColor As Color = Color.FromArgb(15, 23, 42)
        Public Shared ReadOnly Property CardColor As Color = Color.White
        Public Shared ReadOnly Property TextColor As Color = Color.FromArgb(17, 24, 39)
        Public Shared ReadOnly Property AccentColor As Color = Color.FromArgb(59, 130, 246)
        Public Shared ReadOnly Property SurfaceColor As Color = Color.FromArgb(255, 255, 255)
        Public Shared ReadOnly Property BorderColor As Color = Color.FromArgb(229, 231, 235)

        Public Shared Function GetTextBrush(theme As ThemeMode) As Brush
            Return If(theme = ThemeMode.Dark, Brushes.White, New SolidBrush(TextColor))
        End Function

        Public Shared Function GetBackgroundColor(theme As ThemeMode) As Color
            Return If(theme = ThemeMode.Dark, Color.FromArgb(15, 23, 42), BackgroundColor)
        End Function
    End Class
End Namespace
