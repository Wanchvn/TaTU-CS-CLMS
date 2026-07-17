Imports System.Data.SQLite

Namespace TaTU_CS_CLMS.Services
    Public Class SeedData
        Public Shared Sub Initialize(conn As SQLiteConnection)
            SeedUsers(conn)
            SeedLabs(conn)
            SeedComputers(conn)
        End Sub

        Private Shared Sub SeedUsers(conn As SQLiteConnection)
            Const query = "INSERT OR IGNORE INTO Users (Username, PasswordHash, Role, DisplayName, Email) VALUES (@username, @passwordHash, @role, @displayName, @email)"
            Dim defaultUsers = New List(Of (String, String, String, String, String)) From {
                ("admin", UserService.HashPassword("Password123"), "Administrator", "TaTU Admin", "admin@tatu.edu.gh"),
                ("tech", UserService.HashPassword("Tech1234"), "Lab Technician", "Lab Technician", "tech@tatu.edu.gh"),
                ("staff", UserService.HashPassword("Staff123"), "Staff", "Laboratory Staff", "staff@tatu.edu.gh"),
                ("director", UserService.HashPassword("Director123"), "Director", "Lab Director", "director@tatu.edu.gh"),
                ("lecturer", UserService.HashPassword("Lecture123"), "Lecturer", "Computer Science Lecturer", "lecturer@tatu.edu.gh"),
                ("student", UserService.HashPassword("Student123"), "Student", "Computer Science Student", "student@tatu.edu.gh")
            }

            For Each user In defaultUsers
                Using cmd = New SQLiteCommand(query, conn)
                    cmd.Parameters.AddWithValue("@username", user.Item1)
                    cmd.Parameters.AddWithValue("@passwordHash", user.Item2)
                    cmd.Parameters.AddWithValue("@role", user.Item3)
                    cmd.Parameters.AddWithValue("@displayName", user.Item4)
                    cmd.Parameters.AddWithValue("@email", user.Item5)
                    cmd.ExecuteNonQuery()
                End Using
            Next
        End Sub

        Private Shared Sub SeedLabs(conn As SQLiteConnection)
            Const query = "INSERT OR IGNORE INTO Laboratories (LabName, Building, RoomNumber, Capacity, ComputerCount, Availability) VALUES (@labName, @building, @room, @capacity, @count, @availability)"
            Dim labs = New List(Of (String, String, String, Integer, Integer, String)) From {
                ("Computer Laboratory A", "Main Building", "A101", 100, 100, "Available"),
                ("Computer Laboratory B", "Main Building", "B203", 80, 80, "In Use"),
                ("Computer Laboratory C", "Science Block", "C305", 120, 120, "Maintenance")
            }

            For Each lab In labs
                Using cmd = New SQLiteCommand(query, conn)
                    cmd.Parameters.AddWithValue("@labName", lab.Item1)
                    cmd.Parameters.AddWithValue("@building", lab.Item2)
                    cmd.Parameters.AddWithValue("@room", lab.Item3)
                    cmd.Parameters.AddWithValue("@capacity", lab.Item4)
                    cmd.Parameters.AddWithValue("@count", lab.Item5)
                    cmd.Parameters.AddWithValue("@availability", lab.Item6)
                    cmd.ExecuteNonQuery()
                End Using
            Next
        End Sub

        Private Shared Sub SeedComputers(conn As SQLiteConnection)
            Const query = "INSERT OR IGNORE INTO Computers (ComputerId, ComputerName, Processor, RAM, Storage, OperatingSystem, LabLocation, Status) VALUES (@computerId, @computerName, @processor, @ram, @storage, @os, @location, @status)"
            For i As Integer = 1 To 12
                Using cmd = New SQLiteCommand(query, conn)
                    cmd.Parameters.AddWithValue("@computerId", $"PC-{i:000}")
                    cmd.Parameters.AddWithValue("@computerName", $"TaTU-PC-{i:000}")
                    cmd.Parameters.AddWithValue("@processor", "Intel Core i5")
                    cmd.Parameters.AddWithValue("@ram", "8 GB")
                    cmd.Parameters.AddWithValue("@storage", "256 GB SSD")
                    cmd.Parameters.AddWithValue("@os", "Windows 11")
                    cmd.Parameters.AddWithValue("@location", If(i <= 4, "Computer Laboratory A", If(i <= 8, "Computer Laboratory B", "Computer Laboratory C")))
                    cmd.Parameters.AddWithValue("@status", If(i Mod 7 = 0, "Maintenance", "Available"))
                    cmd.ExecuteNonQuery()
                End Using
            Next
        End Sub
    End Class
End Namespace
