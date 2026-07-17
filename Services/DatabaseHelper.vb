Imports System.Data.SQLite
Imports System.IO

Namespace TaTU_CS_CLMS.Services
    Public Class DatabaseHelper
        Public Shared ReadOnly Property DatabasePath As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TaTU_CS_CLMS.db")
        Private Shared ReadOnly Property ConnectionString As String = $"Data Source={DatabasePath};Version=3;"

        Public Shared Sub InitializeDatabase()
            If Not File.Exists(DatabasePath) Then
                SQLiteConnection.CreateFile(DatabasePath)
            End If

            Using conn = New SQLiteConnection(ConnectionString)
                conn.Open()
                CreateTables(conn)
                SeedData.Initialize(conn)
            End Using
        End Sub

        Private Shared Sub CreateTables(conn As SQLiteConnection)
            Dim commands = New List(Of String) From {
                "CREATE TABLE IF NOT EXISTS Users (Id INTEGER PRIMARY KEY AUTOINCREMENT, Username TEXT UNIQUE, PasswordHash TEXT, Role TEXT, DisplayName TEXT, Email TEXT)",
                "CREATE TABLE IF NOT EXISTS Students (Id INTEGER PRIMARY KEY AUTOINCREMENT, StudentId TEXT UNIQUE, FullName TEXT, IndexNumber TEXT, Programme TEXT, Level TEXT, Email TEXT, Phone TEXT)",
                "CREATE TABLE IF NOT EXISTS Lecturers (Id INTEGER PRIMARY KEY AUTOINCREMENT, StaffId TEXT UNIQUE, Name TEXT, Email TEXT, Phone TEXT, Department TEXT)",
                "CREATE TABLE IF NOT EXISTS Computers (Id INTEGER PRIMARY KEY AUTOINCREMENT, ComputerId TEXT UNIQUE, ComputerName TEXT, Processor TEXT, RAM TEXT, Storage TEXT, OperatingSystem TEXT, LabLocation TEXT, Status TEXT)",
                "CREATE TABLE IF NOT EXISTS Laboratories (Id INTEGER PRIMARY KEY AUTOINCREMENT, LabName TEXT UNIQUE, Building TEXT, RoomNumber TEXT, Capacity INTEGER, ComputerCount INTEGER, Availability TEXT)",
                "CREATE TABLE IF NOT EXISTS LabSessions (Id INTEGER PRIMARY KEY AUTOINCREMENT, Course TEXT, Lecturer TEXT, Laboratory TEXT, SessionDate TEXT, StartTime TEXT, EndTime TEXT, StudentCount INTEGER, Status TEXT)",
                "CREATE TABLE IF NOT EXISTS Reservations (Id INTEGER PRIMARY KEY AUTOINCREMENT, ReservationId TEXT UNIQUE, Lecturer TEXT, Course TEXT, Laboratory TEXT, Date TEXT, StartTime TEXT, EndTime TEXT, Status TEXT)",
                "CREATE TABLE IF NOT EXISTS Maintenance (Id INTEGER PRIMARY KEY AUTOINCREMENT, ComputerId TEXT, ProblemDescription TEXT, ReportedDate TEXT, Technician TEXT, Status TEXT)",
                "CREATE TABLE IF NOT EXISTS Inventory (Id INTEGER PRIMARY KEY AUTOINCREMENT, ItemName TEXT, Category TEXT, Quantity INTEGER, Location TEXT, Notes TEXT)"
            }

            For Each sql In commands
                Using cmd = New SQLiteCommand(sql, conn)
                    cmd.ExecuteNonQuery()
                End Using
            Next
        End Sub

        Public Shared Function GetConnection() As SQLiteConnection
            Dim conn = New SQLiteConnection(ConnectionString)
            conn.Open()
            Return conn
        End Function

        Public Shared Function ExecuteScalar(query As String, ParamArray parameters As SQLiteParameter()) As Object
            Using conn = GetConnection()
                Using cmd = New SQLiteCommand(query, conn)
                    cmd.Parameters.AddRange(parameters)
                    Return cmd.ExecuteScalar()
                End Using
            End Using
        End Function

        Public Shared Function ExecuteNonQuery(query As String, ParamArray parameters As SQLiteParameter()) As Integer
            Using conn = GetConnection()
                Using cmd = New SQLiteCommand(query, conn)
                    cmd.Parameters.AddRange(parameters)
                    Return cmd.ExecuteNonQuery()
                End Using
            End Using
        End Function
    End Class
End Namespace
