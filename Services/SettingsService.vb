Imports System.IO
Imports System.Text.Json

Namespace TaTU_CS_CLMS.Services
    Public NotInheritable Class SettingsService
        Private Sub New()
        End Sub

        Private Shared ReadOnly Property SettingsPath As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TaTU_CS_CLMS.settings.json")

        Public Shared Property CurrentTheme As Controls.ThemeMode = Controls.ThemeMode.Light

        Public Shared Sub LoadSettings()
            Try
                If Not File.Exists(SettingsPath) Then Return
                Dim json = File.ReadAllText(SettingsPath)
                Using doc = JsonDocument.Parse(json)
                    Dim root = doc.RootElement
                    Dim elem As JsonElement
                    If root.TryGetProperty("Theme", elem) Then
                        Dim t = elem.GetString()
                        Dim mode As Controls.ThemeMode
                        If [Enum].TryParse(Of Controls.ThemeMode)(t, True, mode) Then
                            CurrentTheme = mode
                        End If
                    End If
                End Using
            Catch
            End Try
        End Sub

        Public Shared Sub SaveSettings()
            Try
                Dim obj = New Dictionary(Of String, String) From {{"Theme", CurrentTheme.ToString()}}
                Dim json = JsonSerializer.Serialize(obj, New JsonSerializerOptions With {.WriteIndented = True})
                File.WriteAllText(SettingsPath, json)
            Catch
            End Try
        End Sub
    End Class
End Namespace