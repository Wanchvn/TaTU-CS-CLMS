Imports System.Data.SQLite
Imports System.Security.Cryptography
Imports System.Text

Namespace TaTU_CS_CLMS.Services
    Public Class UserService
        Public Shared Function Authenticate(username As String, password As String) As Models.User
            Dim hashed = HashPassword(password)
            Const query = "SELECT Id, Username, Role, DisplayName, Email FROM Users WHERE Username = @username AND PasswordHash = @passwordHash"

            Using conn = DatabaseHelper.GetConnection()
                Using cmd = New SQLiteCommand(query, conn)
                    cmd.Parameters.AddWithValue("@username", username)
                    cmd.Parameters.AddWithValue("@passwordHash", hashed)
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Return New Models.User() With {
                                .Id = reader.GetInt32(0),
                                .Username = reader.GetString(1),
                                .Role = reader.GetString(2),
                                .DisplayName = reader.GetString(3),
                                .Email = reader.GetString(4)
                            }
                        End If
                    End Using
                End Using
            End Using
            Return Nothing
        End Function

        Public Shared Function HashPassword(password As String) As String
            Using sha = SHA256.Create()
                Dim bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password))
                Return Convert.ToBase64String(bytes)
            End Using
        End Function

        Public Shared Function UpdateProfile(userId As Integer, displayName As String, email As String) As Boolean
            Try
                Using conn = DatabaseHelper.GetConnection()
                    Using cmd = New SQLiteCommand("UPDATE Users SET DisplayName = @displayName, Email = @email WHERE Id = @id", conn)
                        cmd.Parameters.AddWithValue("@displayName", displayName)
                        cmd.Parameters.AddWithValue("@email", email)
                        cmd.Parameters.AddWithValue("@id", userId)
                        Return cmd.ExecuteNonQuery() > 0
                    End Using
                End Using
            Catch
                Return False
            End Try
        End Function
        Public Shared Function ChangePassword(userId As Integer, currentPassword As String, newPassword As String) As Boolean
            Try
                Dim currentHash = HashPassword(currentPassword)
                Using conn = DatabaseHelper.GetConnection()
                    Using cmd = New SQLiteCommand("SELECT PasswordHash FROM Users WHERE Id = @id", conn)
                        cmd.Parameters.AddWithValue("@id", userId)
                        Dim existing = TryCast(cmd.ExecuteScalar(), String)
                        If existing Is Nothing OrElse existing <> currentHash Then
                            Return False
                        End If
                    End Using

                    Using updateCmd = New SQLiteCommand("UPDATE Users SET PasswordHash = @newHash WHERE Id = @id", conn)
                        updateCmd.Parameters.AddWithValue("@newHash", HashPassword(newPassword))
                        updateCmd.Parameters.AddWithValue("@id", userId)
                        Return updateCmd.ExecuteNonQuery() > 0
                    End Using
                End Using
            Catch
                Return False
            End Try
        End Function
    End Class
End Namespace
