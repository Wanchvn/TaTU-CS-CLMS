Imports System.Data
Imports System.Data.SQLite
Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms
Imports System.Text.Json
Imports TaTU_CS_CLMS.Controls
Imports TaTU_CS_CLMS.Models
Imports TaTU_CS_CLMS.Services

Namespace TaTU_CS_CLMS.Forms
    Public Partial Class MainForm
        Inherits Form

        Private ReadOnly currentUser As User

        Public Sub New(user As User)
            InitializeComponent()
            AddHandler panelDashboardContent.MouseWheel, AddressOf PanelDashboardContent_MouseWheel
            AddHandler panelDashboardContent.MouseEnter, Sub(s, e) panelDashboardContent.Focus()
            currentUser = user
            Try
                SettingsService.LoadSettings()
                InitializeTheme()
                SetupUserInterface()
                LoadDashboard()
            Catch ex As Exception
                LogException(ex, "MainForm Initialization")
                MessageBox.Show($"An unexpected error occurred while opening the dashboard.\n\n{ex.Message}\n\nSee TaTU_CS_CLMS-error.log for details.", "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub InitializeTheme()
            BackColor = ThemeManager.BackgroundColor
            panelSidebar.BackColor = ThemeManager.SidebarColor
            panelTop.BackColor = Color.White
            panelFooter.BackColor = Color.FromArgb(249, 250, 251)
            lblHeaderTitle.ForeColor = ThemeManager.TextColor
            lblHeaderSubtitle.ForeColor = Color.FromArgb(75, 85, 99)
            lblFooter.Text = "Tamale Technical University - Computer Science Department | Version 1.0"
        End Sub

        Private Sub SetupUserInterface()
            lblUserName.Text = $"Welcome, {currentUser.DisplayName}"
            lblUserRole.Text = currentUser.Role

            If currentUser.Role = "Student" Then
                btnUsers.Enabled = False
                btnComputers.Enabled = False
                btnMaintenance.Enabled = False
                btnInventory.Enabled = False
            ElseIf currentUser.Role = "Lecturer" Then
                btnUsers.Enabled = False
                btnMaintenance.Enabled = False
                btnInventory.Enabled = False
            ElseIf currentUser.Role = "Lab Technician" Then
                btnUsers.Enabled = False
            End If
        End Sub

        Private Sub PanelDashboardContent_MouseWheel(sender As Object, e As MouseEventArgs)
            Dim panel = DirectCast(sender, Panel)
            If panel.HorizontalScroll.Visible AndAlso (Control.ModifierKeys = Keys.Shift OrElse Not panel.VerticalScroll.Visible) Then
                Dim newValue = Math.Max(panel.HorizontalScroll.Minimum, Math.Min(panel.HorizontalScroll.Maximum, panel.HorizontalScroll.Value - e.Delta))
                panel.HorizontalScroll.Value = newValue
            ElseIf panel.VerticalScroll.Visible Then
                Dim newValue = Math.Max(panel.VerticalScroll.Minimum, Math.Min(panel.VerticalScroll.Maximum, panel.VerticalScroll.Value - e.Delta))
                panel.VerticalScroll.Value = newValue
            End If
        End Sub

        Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
            If panelDashboardContent IsNot Nothing Then
                Select Case keyData
                    Case Keys.Right
                        ScrollPanelHorizontal(panelDashboardContent, 40)
                        Return True
                    Case Keys.Left
                        ScrollPanelHorizontal(panelDashboardContent, -40)
                        Return True
                    Case Keys.PageDown
                        ScrollPanelVertical(panelDashboardContent, 120)
                        Return True
                    Case Keys.PageUp
                        ScrollPanelVertical(panelDashboardContent, -120)
                        Return True
                    Case Keys.Home
                        panelDashboardContent.AutoScrollPosition = New Point(0, 0)
                        Return True
                    Case Keys.End
                        panelDashboardContent.AutoScrollPosition = New Point(panelDashboardContent.HorizontalScroll.Maximum, panelDashboardContent.VerticalScroll.Maximum)
                        Return True
                End Select
            End If
            Return MyBase.ProcessCmdKey(msg, keyData)
        End Function

        Private Sub ScrollPanelHorizontal(panel As Panel, delta As Integer)
            If panel.HorizontalScroll.Visible Then
                panel.HorizontalScroll.Value = Math.Max(panel.HorizontalScroll.Minimum, Math.Min(panel.HorizontalScroll.Maximum, panel.HorizontalScroll.Value + delta))
            End If
        End Sub

        Private Sub ScrollPanelVertical(panel As Panel, delta As Integer)
            If panel.VerticalScroll.Visible Then
                panel.VerticalScroll.Value = Math.Max(panel.VerticalScroll.Minimum, Math.Min(panel.VerticalScroll.Maximum, panel.VerticalScroll.Value + delta))
            End If
        End Sub

        Private Sub LoadDashboard()
            panelDashboardContent.Controls.Clear()
            Dim cards = New List(Of DashboardCard) From {
                CreateCard("Total Students", GetScalar("SELECT COUNT(*) FROM Students"), "Manage student records", IconFactory.CreateIcon("students")),
                CreateCard("Total Computers", GetScalar("SELECT COUNT(*) FROM Computers"), "Registered lab computers", IconFactory.CreateIcon("computer")),
                CreateCard("Available Computers", GetScalar("SELECT COUNT(*) FROM Computers WHERE Status = 'Available'"), "Ready for sessions", IconFactory.CreateIcon("network")),
                CreateCard("Active Lab Sessions", GetScalar("SELECT COUNT(*) FROM LabSessions WHERE Status = 'Active'"), "Ongoing practical sessions", IconFactory.CreateIcon("reports"))
            }

            Dim cardPanel = New FlowLayoutPanel() With {
                .Dock = DockStyle.Top,
                .AutoSize = True,
                .FlowDirection = FlowDirection.LeftToRight,
                .WrapContents = True,
                .Padding = New Padding(0, 0, 0, 16)
            }

            For Each card In cards
                cardPanel.Controls.Add(card)
            Next

            panelDashboardContent.Controls.Add(CreateBannerPanel())
            panelDashboardContent.Controls.Add(cardPanel)
            panelDashboardContent.Controls.Add(CreateSectionTitle("Laboratory Information"))
            panelDashboardContent.Controls.Add(CreateLabInfoPanel())
            panelDashboardContent.Controls.Add(CreateSectionTitle("Today's Practical Sessions"))
            panelDashboardContent.Controls.Add(CreateSessionPanel())
        End Sub

        Private Function CreateBannerPanel() As Panel
            Dim banner = New Panel() With {
                .Dock = DockStyle.Top,
                .Height = 120,
                .BackColor = Color.White
            }

            Dim pic = New PictureBox() With {
                .Size = New Size(96, 96),
                .Location = New Point(24, 12),
                .SizeMode = PictureBoxSizeMode.Zoom,
                .Image = IconFactory.CreateIcon("university", 96)
            }
            Dim title = New Label() With {
                .Text = "Computer Lab Management",
                .Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold),
                .ForeColor = ThemeManager.TextColor,
                .AutoSize = True,
                .Location = New Point(pic.Right + 18, 24)
            }
            Dim subtitle = New Label() With {
                .Text = "Tamale Technical University",
                .Font = New Font("Segoe UI", 10F, FontStyle.Regular),
                .ForeColor = Color.FromArgb(107, 114, 128),
                .AutoSize = True,
                .Location = New Point(pic.Right + 18, title.Bottom + 8)
            }

            banner.Controls.Add(pic)
            banner.Controls.Add(title)
            banner.Controls.Add(subtitle)
            Return banner
        End Function

        Private Function CreateCard(title As String, value As Integer, description As String, icon As Image) As DashboardCard
            Dim card = New DashboardCard() With {
                .Title = title,
                .ValueText = value.ToString("N0"),
                .DescriptionText = description,
                .Icon = icon,
                .Size = New Size(250, 140)
            }
            Return card
        End Function

        Private Function CreateSectionTitle(text As String) As Label
            Return New Label() With {
                .Text = text,
                .Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold),
                .ForeColor = ThemeManager.TextColor,
                .AutoSize = True,
                .Padding = New Padding(0, 16, 0, 8)
            }
        End Function

        Private Function CreateLabInfoPanel() As Panel
            Dim labPanel = New FlowLayoutPanel() With {
                .Dock = DockStyle.Top,
                .AutoSize = True,
                .FlowDirection = FlowDirection.LeftToRight,
                .WrapContents = True,
                .Padding = New Padding(0, 0, 0, 16)
            }
            Dim labs = GetLabInformation()
            For Each lab In labs
                Dim card = New Panel() With {
                    .Size = New Size(250, 120),
                    .BackColor = Color.White,
                    .Margin = New Padding(0, 0, 16, 16)
                }
                AddHandler card.Paint, Sub(sender, e)
                                           e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
                                           Using brush = New SolidBrush(Color.White)
                                               e.Graphics.FillRoundedRectangle(brush, card.ClientRectangle, 18)
                                           End Using
                                       End Sub

                Dim title = New Label() With {
                    .Text = lab.LabName,
                    .Font = New Font("Segoe UI Semibold", 11F, FontStyle.Bold),
                    .ForeColor = ThemeManager.TextColor,
                    .AutoSize = True,
                    .Location = New Point(16, 16)
                }
                Dim capacity = New Label() With {
                    .Text = $"Capacity: {lab.Capacity} Computers",
                    .Font = New Font("Segoe UI", 9F, FontStyle.Regular),
                    .ForeColor = Color.FromArgb(75, 85, 99),
                    .AutoSize = True,
                    .Location = New Point(16, title.Bottom + 8)
                }
                Dim status = New Label() With {
                    .Text = $"Status: {lab.Availability}",
                    .Font = New Font("Segoe UI", 9F, FontStyle.Regular),
                    .ForeColor = If(lab.Availability = "Available", Color.FromArgb(16, 185, 129), If(lab.Availability = "In Use", Color.FromArgb(59, 130, 246), Color.FromArgb(249, 115, 22))),
                    .AutoSize = True,
                    .Location = New Point(16, capacity.Bottom + 8)
                }
                card.Controls.Add(title)
                card.Controls.Add(capacity)
                card.Controls.Add(status)
                labPanel.Controls.Add(card)
            Next
            Return labPanel
        End Function

        Private Function CreateSessionPanel() As Panel
            Dim panel = New Panel() With {
                .Dock = DockStyle.Top,
                .Height = 260,
                .BackColor = Color.Transparent
            }

            Dim grid = New ModernDataGrid() With {
                .Dock = DockStyle.Fill
            }
            grid.Columns.Add("Course", "Course")
            grid.Columns.Add("Lecturer", "Lecturer")
            grid.Columns.Add("Laboratory", "Laboratory")
            grid.Columns.Add("Time", "Time")
            grid.Columns.Add("Students", "Students")
            grid.Columns.Add("Status", "Status")

            Dim sessions = GetSessions()
            For Each session In sessions
                grid.Rows.Add(session.Course, session.Lecturer, session.Laboratory, $"{session.StartTime} - {session.EndTime}", $"{session.StudentCount} Students", session.Status)
            Next

            panel.Controls.Add(grid)
            Return panel
        End Function

        Private Function GetScalar(query As String) As Integer
            Dim result = DatabaseHelper.ExecuteScalar(query)
            Return If(result IsNot Nothing AndAlso Integer.TryParse(result.ToString(), Nothing), Convert.ToInt32(result), 0)
        End Function

        Private Function GetLabInformation() As List(Of Laboratory)
            Dim labs = New List(Of Laboratory)()
            Const query = "SELECT LabName, Building, RoomNumber, Capacity, ComputerCount, Availability FROM Laboratories"
            Using conn = DatabaseHelper.GetConnection()
                Using cmd = New SQLiteCommand(query, conn)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            labs.Add(New Laboratory() With {
                                .LabName = reader.GetString(0),
                                .Building = reader.GetString(1),
                                .RoomNumber = reader.GetString(2),
                                .Capacity = reader.GetInt32(3),
                                .ComputerCount = reader.GetInt32(4),
                                .Availability = reader.GetString(5)
                            })
                        End While
                    End Using
                End Using
            End Using
            Return labs
        End Function

        Private Function GetSessions() As List(Of LabSession)
            Dim sessions = New List(Of LabSession)()
            Const query = "SELECT Course, Lecturer, Laboratory, StartTime, EndTime, StudentCount, Status FROM LabSessions LIMIT 6"
            Using conn = DatabaseHelper.GetConnection()
                Using cmd = New SQLiteCommand(query, conn)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            sessions.Add(New LabSession() With {
                                .Course = reader.GetString(0),
                                .Lecturer = reader.GetString(1),
                                .Laboratory = reader.GetString(2),
                                .StartTime = reader.GetString(3),
                                .EndTime = reader.GetString(4),
                                .StudentCount = reader.GetInt32(5),
                                .Status = reader.GetString(6)
                            })
                        End While
                    End Using
                End Using
            End Using
            If sessions.Count = 0 Then
                sessions.Add(New LabSession() With {.Course = "CSC301", .Lecturer = "Dr. A. Mensah", .Laboratory = "Lab 1", .StartTime = "10:00 AM", .EndTime = "12:00 PM", .StudentCount = 80, .Status = "Active"})
            End If
            Return sessions
        End Function

        Private Function LoadData(query As String) As DataTable
            Dim table = New DataTable()
            Using conn = DatabaseHelper.GetConnection()
                Using cmd = New SQLiteCommand(query, conn)
                    Using adapter = New SQLiteDataAdapter(cmd)
                        adapter.Fill(table)
                    End Using
                End Using
            End Using
            Return table
        End Function

        Private Function PromptForValues(title As String, fields As List(Of String)) As Dictionary(Of String, String)
            Using prompt = New Form()
                prompt.Text = title
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog
                prompt.StartPosition = FormStartPosition.CenterParent
                prompt.AutoSize = True
                prompt.AutoSizeMode = AutoSizeMode.GrowAndShrink
                prompt.MaximizeBox = False
                prompt.MinimizeBox = False
                prompt.ShowInTaskbar = False

                Dim controlTop = 10
                Dim textBoxes = New Dictionary(Of String, TextBox)()

                For Each field In fields
                    Dim label = New Label() With {
                        .Text = field,
                        .AutoSize = True,
                        .Location = New Point(10, controlTop),
                        .Font = New Font("Segoe UI", 9F, FontStyle.Regular)
                    }
                    prompt.Controls.Add(label)
                    controlTop += 20

                    Dim textBox = New TextBox() With {
                        .Width = 280,
                        .Location = New Point(10, controlTop)
                    }
                    prompt.Controls.Add(textBox)
                    textBoxes(field) = textBox
                    controlTop += 30
                Next

                Dim btnOk = New Button() With {
                    .Text = "OK",
                    .DialogResult = DialogResult.OK,
                    .Location = New Point(70, controlTop),
                    .Size = New Size(80, 30)
                }
                Dim btnCancel = New Button() With {
                    .Text = "Cancel",
                    .DialogResult = DialogResult.Cancel,
                    .Location = New Point(170, controlTop),
                    .Size = New Size(80, 30)
                }
                prompt.Controls.Add(btnOk)
                prompt.Controls.Add(btnCancel)
                prompt.AcceptButton = btnOk
                prompt.CancelButton = btnCancel
                prompt.ClientSize = New Size(310, controlTop + 50)

                If prompt.ShowDialog(Me) = DialogResult.OK Then
                    Dim result = New Dictionary(Of String, String)()
                    For Each kvp In textBoxes
                        result(kvp.Key) = kvp.Value.Text.Trim()
                    Next
                    Return result
                End If

                Return Nothing
            End Using
        End Function

        Private Function CreateModulePanel(title As String, subtitle As String, data As DataTable, Optional icon As Image = Nothing, Optional addButtonText As String = Nothing, Optional addHandlerAction As Action = Nothing) As Panel
            Dim panel = New Panel() With {
                .Dock = DockStyle.Fill,
                .BackColor = Color.Transparent
            }

            Dim headerPanel = New Panel() With {
                .Dock = DockStyle.Top,
                .Height = 80,
                .BackColor = Color.Transparent
            }

            Dim header = New Label() With {
                .Text = title,
                .Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold),
                .ForeColor = ThemeManager.TextColor,
                .AutoSize = True,
                .Location = New Point(0, 0)
            }

            Dim subHeader = New Label() With {
                .Text = subtitle,
                .Font = New Font("Segoe UI", 10F, FontStyle.Regular),
                .ForeColor = Color.FromArgb(75, 85, 99),
                .AutoSize = True,
                .Location = New Point(0, header.Bottom + 8)
            }

            headerPanel.Controls.Add(header)
            headerPanel.Controls.Add(subHeader)

            If addHandlerAction IsNot Nothing AndAlso Not String.IsNullOrEmpty(addButtonText) Then
                Dim btnAdd = New Button() With {
                    .Text = addButtonText,
                    .BackColor = ThemeManager.PrimaryColor,
                    .ForeColor = Color.White,
                    .FlatStyle = FlatStyle.Flat,
                    .Size = New Size(140, 36),
                    .Location = New Point(900, 22)
                }
                btnAdd.FlatAppearance.BorderSize = 0
                AddHandler btnAdd.Click, Sub(s, e)
                                            addHandlerAction()
                                        End Sub
                headerPanel.Controls.Add(btnAdd)
            End If

            If icon IsNot Nothing Then
                Dim iconBox = New PictureBox() With {
                    .Size = New Size(48, 48),
                    .SizeMode = PictureBoxSizeMode.Zoom,
                    .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
                    .Location = New Point(900 - 56, 16),
                    .Image = icon
                }
                headerPanel.Controls.Add(iconBox)
            End If

            panel.Controls.Add(headerPanel)

            Dim grid = New ModernDataGrid() With {
                .Dock = DockStyle.Fill
            }

            ' Populate columns from DataTable
            For Each col As DataColumn In data.Columns
                grid.Columns.Add(col.ColumnName, col.ColumnName)
            Next

            ' Populate rows
            For Each row As DataRow In data.Rows
                Dim vals(data.Columns.Count - 1) As Object
                For i = 0 To data.Columns.Count - 1
                    vals(i) = row(i)
                Next
                grid.Rows.Add(vals)
            Next

            panel.Controls.Add(grid)
            Return panel
        End Function

        Private Sub AddStudentRecord()
            Dim values = PromptForValues("Add Student", New List(Of String) From {"StudentId", "FullName", "IndexNumber", "Programme", "Level", "Email", "Phone"})
            If values Is Nothing Then Return
            DatabaseHelper.ExecuteNonQuery("INSERT INTO Students (StudentId, FullName, IndexNumber, Programme, Level, Email, Phone) VALUES (@studentId, @fullName, @indexNumber, @programme, @level, @email, @phone)",
                                           New SQLiteParameter("@studentId", values("StudentId")),
                                           New SQLiteParameter("@fullName", values("FullName")),
                                           New SQLiteParameter("@indexNumber", values("IndexNumber")),
                                           New SQLiteParameter("@programme", values("Programme")),
                                           New SQLiteParameter("@level", values("Level")),
                                           New SQLiteParameter("@email", values("Email")),
                                           New SQLiteParameter("@phone", values("Phone")))
            ShowUsersModule()
        End Sub

            Private Sub AddComputerRecord()
                Dim values = PromptForValues("Add Computer", New List(Of String) From {"ComputerId", "ComputerName", "Processor", "RAM", "Storage", "OperatingSystem", "LabLocation", "Status"})
                If values Is Nothing Then Return
                DatabaseHelper.ExecuteNonQuery("INSERT INTO Computers (ComputerId, ComputerName, Processor, RAM, Storage, OperatingSystem, LabLocation, Status) VALUES (@computerId, @computerName, @processor, @ram, @storage, @os, @location, @status)",
                                               New SQLiteParameter("@computerId", values("ComputerId")),
                                               New SQLiteParameter("@computerName", values("ComputerName")),
                                               New SQLiteParameter("@processor", values("Processor")),
                                               New SQLiteParameter("@ram", values("RAM")),
                                               New SQLiteParameter("@storage", values("Storage")),
                                               New SQLiteParameter("@os", values("OperatingSystem")),
                                               New SQLiteParameter("@location", values("LabLocation")),
                                               New SQLiteParameter("@status", values("Status")))
                ShowComputersModule()
            End Sub

            Private Sub AddMaintenanceRecord()
                Dim values = PromptForValues("Add Maintenance Record", New List(Of String) From {"ComputerId", "ProblemDescription", "ReportedDate", "Technician", "Status"})
                If values Is Nothing Then Return
                DatabaseHelper.ExecuteNonQuery("INSERT INTO Maintenance (ComputerId, ProblemDescription, ReportedDate, Technician, Status) VALUES (@computerId, @problemDescription, @reportedDate, @technician, @status)",
                                               New SQLiteParameter("@computerId", values("ComputerId")),
                                               New SQLiteParameter("@problemDescription", values("ProblemDescription")),
                                               New SQLiteParameter("@reportedDate", values("ReportedDate")),
                                               New SQLiteParameter("@technician", values("Technician")),
                                               New SQLiteParameter("@status", values("Status")))
                ShowMaintenanceModule()
            End Sub

            Private Sub AddInventoryRecord()
                Dim values = PromptForValues("Add Inventory Item", New List(Of String) From {"ItemName", "Category", "Quantity", "Location", "Notes"})
                If values Is Nothing Then Return
                DatabaseHelper.ExecuteNonQuery("INSERT INTO Inventory (ItemName, Category, Quantity, Location, Notes) VALUES (@itemName, @category, @quantity, @location, @notes)",
                                               New SQLiteParameter("@itemName", values("ItemName")),
                                               New SQLiteParameter("@category", values("Category")),
                                               New SQLiteParameter("@quantity", values("Quantity")),
                                               New SQLiteParameter("@location", values("Location")),
                                               New SQLiteParameter("@notes", values("Notes")))
                ShowInventoryModule()
            End Sub

            Private Sub AddReservationRecord()
                Dim values = PromptForValues("Add Reservation", New List(Of String) From {"ReservationId", "Lecturer", "Course", "Laboratory", "Date", "StartTime", "EndTime", "Status"})
                If values Is Nothing Then Return
                DatabaseHelper.ExecuteNonQuery("INSERT INTO Reservations (ReservationId, Lecturer, Course, Laboratory, Date, StartTime, EndTime, Status) VALUES (@reservationId, @lecturer, @course, @laboratory, @date, @startTime, @endTime, @status)",
                                               New SQLiteParameter("@reservationId", values("ReservationId")),
                                               New SQLiteParameter("@lecturer", values("Lecturer")),
                                               New SQLiteParameter("@course", values("Course")),
                                               New SQLiteParameter("@laboratory", values("Laboratory")),
                                               New SQLiteParameter("@date", values("Date")),
                                               New SQLiteParameter("@startTime", values("StartTime")),
                                               New SQLiteParameter("@endTime", values("EndTime")),
                                               New SQLiteParameter("@status", values("Status")))
                ShowReservationsModule()
            End Sub

            Private Sub AddSessionRecord()
                Dim values = PromptForValues("Add Lab Session", New List(Of String) From {"Course", "Lecturer", "Laboratory", "SessionDate", "StartTime", "EndTime", "StudentCount", "Status"})
                If values Is Nothing Then Return
                DatabaseHelper.ExecuteNonQuery("INSERT INTO LabSessions (Course, Lecturer, Laboratory, SessionDate, StartTime, EndTime, StudentCount, Status) VALUES (@course, @lecturer, @laboratory, @sessionDate, @startTime, @endTime, @studentCount, @status)",
                                               New SQLiteParameter("@course", values("Course")),
                                               New SQLiteParameter("@lecturer", values("Lecturer")),
                                               New SQLiteParameter("@laboratory", values("Laboratory")),
                                               New SQLiteParameter("@sessionDate", values("SessionDate")),
                                               New SQLiteParameter("@startTime", values("StartTime")),
                                               New SQLiteParameter("@endTime", values("EndTime")),
                                               New SQLiteParameter("@studentCount", values("StudentCount")),
                                               New SQLiteParameter("@status", values("Status")))
                ShowSessionsModule()
            End Sub

            Private Sub AddLaboratoryRecord()
                Dim values = PromptForValues("Add Laboratory", New List(Of String) From {"LabName", "Building", "RoomNumber", "Capacity", "ComputerCount", "Availability"})
                If values Is Nothing Then Return
                DatabaseHelper.ExecuteNonQuery("INSERT INTO Laboratories (LabName, Building, RoomNumber, Capacity, ComputerCount, Availability) VALUES (@labName, @building, @roomNumber, @capacity, @computerCount, @availability)",
                                               New SQLiteParameter("@labName", values("LabName")),
                                               New SQLiteParameter("@building", values("Building")),
                                               New SQLiteParameter("@roomNumber", values("RoomNumber")),
                                               New SQLiteParameter("@capacity", values("Capacity")),
                                               New SQLiteParameter("@computerCount", values("ComputerCount")),
                                               New SQLiteParameter("@availability", values("Availability")))
                ShowLabsModule()
            End Sub

            Private Sub AddLecturerRecord()
                Dim values = PromptForValues("Add Lecturer", New List(Of String) From {"StaffId", "Name", "Email", "Phone", "Department"})
                If values Is Nothing Then Return
                DatabaseHelper.ExecuteNonQuery("INSERT INTO Lecturers (StaffId, Name, Email, Phone, Department) VALUES (@staffId, @name, @email, @phone, @department)",
                                               New SQLiteParameter("@staffId", values("StaffId")),
                                               New SQLiteParameter("@name", values("Name")),
                                               New SQLiteParameter("@email", values("Email")),
                                               New SQLiteParameter("@phone", values("Phone")),
                                               New SQLiteParameter("@department", values("Department")))
                ShowLecturersModule()
            End Sub

            Private Sub ShowSettingsModule()
                SelectModule("Settings", "Update profile and application preferences.")
                Dim panel = New Panel() With {
                    .Dock = DockStyle.Fill,
                    .BackColor = Color.Transparent
                }

                Dim labelTop = New Label() With {
                    .Text = "Profile Settings",
                    .Font = New Font("Segoe UI Semibold", 16F, FontStyle.Bold),
                    .ForeColor = ThemeManager.TextColor,
                    .AutoSize = True,
                    .Location = New Point(0, 0)
                }

                Dim displayNameLabel = New Label() With {
                    .Text = "Display Name",
                    .Font = New Font("Segoe UI", 9F, FontStyle.Regular),
                    .ForeColor = Color.FromArgb(75, 85, 99),
                    .AutoSize = True,
                    .Location = New Point(0, 48)
                }
                Dim displayNameText = New TextBox() With {
                    .Text = currentUser.DisplayName,
                    .Width = 360,
                    .Location = New Point(0, displayNameLabel.Bottom + 4)
                }

                Dim emailLabel = New Label() With {
                    .Text = "Email",
                    .Font = New Font("Segoe UI", 9F, FontStyle.Regular),
                    .ForeColor = Color.FromArgb(75, 85, 99),
                    .AutoSize = True,
                    .Location = New Point(0, displayNameText.Bottom + 16)
                }
                Dim emailText = New TextBox() With {
                    .Text = currentUser.Email,
                    .Width = 360,
                    .Location = New Point(0, emailLabel.Bottom + 4)
                }

                Dim currentPasswordLabel = New Label() With {
                    .Text = "Current Password",
                    .Font = New Font("Segoe UI", 9F, FontStyle.Regular),
                    .ForeColor = Color.FromArgb(75, 85, 99),
                    .AutoSize = True,
                    .Location = New Point(0, emailText.Bottom + 16)
                }
                Dim currentPasswordText = New TextBox() With {
                    .UseSystemPasswordChar = True,
                    .Width = 360,
                    .Location = New Point(0, currentPasswordLabel.Bottom + 4)
                }

                Dim newPasswordLabel = New Label() With {
                    .Text = "New Password",
                    .Font = New Font("Segoe UI", 9F, FontStyle.Regular),
                    .ForeColor = Color.FromArgb(75, 85, 99),
                    .AutoSize = True,
                    .Location = New Point(0, currentPasswordText.Bottom + 16)
                }
                Dim newPasswordText = New TextBox() With {
                    .UseSystemPasswordChar = True,
                    .Width = 360,
                    .Location = New Point(0, newPasswordLabel.Bottom + 4)
                }

                Dim themeLabel = New Label() With {
                    .Text = "Theme",
                    .Font = New Font("Segoe UI", 9F, FontStyle.Regular),
                    .ForeColor = Color.FromArgb(75, 85, 99),
                    .AutoSize = True,
                    .Location = New Point(0, newPasswordText.Bottom + 16)
                }
                Dim themeSelector = New ComboBox() With {
                    .DropDownStyle = ComboBoxStyle.DropDownList,
                    .Width = 180,
                    .Location = New Point(0, themeLabel.Bottom + 4)
                }
                themeSelector.Items.AddRange(New String() {TaTU_CS_CLMS.Controls.ThemeMode.Light.ToString(), TaTU_CS_CLMS.Controls.ThemeMode.Dark.ToString()})
                themeSelector.SelectedItem = SettingsService.CurrentTheme.ToString()

                Dim btnSave = New Button() With {
                    .Text = "Save Settings",
                    .BackColor = ThemeManager.PrimaryColor,
                    .ForeColor = Color.White,
                    .FlatStyle = FlatStyle.Flat,
                    .Size = New Size(120, 38),
                    .Location = New Point(0, themeSelector.Bottom + 24)
                }
                btnSave.FlatAppearance.BorderSize = 0
                AddHandler btnSave.Click, Sub(sender, e)
                                              Dim newName = displayNameText.Text.Trim()
                                              Dim newEmail = emailText.Text.Trim()
                                              If String.IsNullOrWhiteSpace(newName) OrElse String.IsNullOrWhiteSpace(newEmail) Then
                                                  MessageBox.Show("Display name and email cannot be empty.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                                  Return
                                              End If
                                              If Not UserService.UpdateProfile(currentUser.Id, newName, newEmail) Then
                                                  MessageBox.Show("Unable to update profile.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                                  Return
                                              End If
                                              currentUser.DisplayName = newName
                                              currentUser.Email = newEmail
                                              lblUserName.Text = $"Welcome, {currentUser.DisplayName}"

                                              If Not String.IsNullOrWhiteSpace(newPasswordText.Text) Then
                                                  If Not UserService.ChangePassword(currentUser.Id, currentPasswordText.Text, newPasswordText.Text) Then
                                                      MessageBox.Show("Current password is incorrect or password update failed.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                                      Return
                                                  End If
                                              End If

                                              If themeSelector.SelectedItem IsNot Nothing Then
                                                  Dim selectedTheme As TaTU_CS_CLMS.Controls.ThemeMode
                                                  If [Enum].TryParse(Of TaTU_CS_CLMS.Controls.ThemeMode)(themeSelector.SelectedItem.ToString(), True, selectedTheme) Then
                                                      SettingsService.CurrentTheme = selectedTheme
                                                      SettingsService.SaveSettings()
                                                      InitializeTheme()
                                                  End If
                                              End If

                                              MessageBox.Show("Settings saved successfully.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                          End Sub

                panel.Controls.Add(labelTop)
                panel.Controls.Add(displayNameLabel)
                panel.Controls.Add(displayNameText)
                panel.Controls.Add(emailLabel)
                panel.Controls.Add(emailText)
                panel.Controls.Add(currentPasswordLabel)
                panel.Controls.Add(currentPasswordText)
                panel.Controls.Add(newPasswordLabel)
                panel.Controls.Add(newPasswordText)
                panel.Controls.Add(themeLabel)
                panel.Controls.Add(themeSelector)
                panel.Controls.Add(btnSave)

                DisplayModulePanel(panel)
            End Sub

        Private Sub ShowUsersModule()
            SelectModule("Students", "Manage registered students.")
            Dim table = LoadData("SELECT StudentId, FullName, IndexNumber, Programme, Level, Email, Phone FROM Students ORDER BY FullName")
            DisplayModulePanel(CreateModulePanel("Students", "Registered students and contact information.", table, IconFactory.CreateIcon("students"), "Add Student", AddressOf AddStudentRecord))
        End Sub

        Private Sub ShowComputersModule()
            SelectModule("Computers", "Manage computer inventory and status.")
            Dim table = LoadData("SELECT ComputerId, ComputerName, Processor, RAM, Storage, OperatingSystem, LabLocation, Status FROM Computers ORDER BY LabLocation, ComputerName")
            DisplayModulePanel(CreateModulePanel("Computers", "Lab computer inventory.", table, IconFactory.CreateIcon("computer"), "Add Computer", AddressOf AddComputerRecord))
        End Sub

        Private Sub ShowMaintenanceModule()
            SelectModule("Maintenance", "Track maintenance requests and statuses.")
            Dim table = LoadData("SELECT ComputerId, ProblemDescription, ReportedDate, Technician, Status FROM Maintenance ORDER BY ReportedDate DESC")
            DisplayModulePanel(CreateModulePanel("Maintenance", "Computer maintenance records.", table, IconFactory.CreateIcon("maintenance"), "Add Record", AddressOf AddMaintenanceRecord))
        End Sub

        Private Sub ShowInventoryModule()
            SelectModule("Inventory", "Track lab inventory items and quantities.")
            Dim table = LoadData("SELECT ItemName, Category, Quantity, Location, Notes FROM Inventory ORDER BY Category, ItemName")
            DisplayModulePanel(CreateModulePanel("Inventory", "Inventory items available in the lab.", table, IconFactory.CreateIcon("computer"), "Add Item", AddressOf AddInventoryRecord))
        End Sub

        Private Sub ShowReservationsModule()
            SelectModule("Reservations", "Manage lab reservation requests.")
            Dim table = LoadData("SELECT ReservationId, Lecturer, Course, Laboratory, Date, StartTime, EndTime, Status FROM Reservations ORDER BY Date DESC")
            DisplayModulePanel(CreateModulePanel("Reservations", "Laboratory reservation schedule.", table, IconFactory.CreateIcon("reservation"), "Add Reservation", AddressOf AddReservationRecord))
        End Sub

        Private Sub ShowSessionsModule()
            SelectModule("Lab Sessions", "View active and scheduled laboratory sessions.")
            Dim table = LoadData("SELECT Course, Lecturer, Laboratory, SessionDate, StartTime, EndTime, StudentCount, Status FROM LabSessions ORDER BY SessionDate DESC")
            DisplayModulePanel(CreateModulePanel("Lab Sessions", "Scheduled practical sessions.", table, IconFactory.CreateIcon("reports"), "Add Session", AddressOf AddSessionRecord))
        End Sub

        Private Sub ShowLabsModule()
            SelectModule("Laboratories", "View laboratory capacity and availability.")
            Dim table = LoadData("SELECT LabName, Building, RoomNumber, Capacity, ComputerCount, Availability FROM Laboratories ORDER BY LabName")
            DisplayModulePanel(CreateModulePanel("Laboratories", "Registered computer laboratories.", table, IconFactory.CreateIcon("computer"), "Add Lab", AddressOf AddLaboratoryRecord))
        End Sub

        Private Sub ShowLecturersModule()
            SelectModule("Lecturers", "View lecturer records and contact details.")
            Dim table = LoadData("SELECT StaffId, Name, Email, Phone, Department FROM Lecturers ORDER BY Name")
            DisplayModulePanel(CreateModulePanel("Lecturers", "Registered teaching staff.", table, IconFactory.CreateIcon("students"), "Add Lecturer", AddressOf AddLecturerRecord))
        End Sub

        Private Sub ShowReportsModule()
            SelectModule("Reports", "Quick system summary.")
            Dim table = New DataTable()
            table.Columns.Add("Metric", GetType(String))
            table.Columns.Add("Total", GetType(Integer))
            table.Rows.Add("Users", GetScalar("SELECT COUNT(*) FROM Users"))
            table.Rows.Add("Students", GetScalar("SELECT COUNT(*) FROM Students"))
            table.Rows.Add("Computers", GetScalar("SELECT COUNT(*) FROM Computers"))
            table.Rows.Add("Available Computers", GetScalar("SELECT COUNT(*) FROM Computers WHERE Status = 'Available'"))
            table.Rows.Add("Active Lab Sessions", GetScalar("SELECT COUNT(*) FROM LabSessions WHERE Status = 'Active'"))
            DisplayModulePanel(CreateModulePanel("Reports", "System summary and key totals.", table, IconFactory.CreateIcon("reports"), Nothing, Nothing))
        End Sub

        Private Sub ShowNotificationsModule()
            SelectModule("Notifications", "Important lab alerts and upcoming events.")
            Dim table = New DataTable()
            table.Columns.Add("Notification", GetType(String))
            table.Columns.Add("Details", GetType(String))
            table.Rows.Add("Seed Data", "Default data is loaded at first run.")
            table.Rows.Add("Dashboard", "Click Dashboard to return to overview.")
            DisplayModulePanel(CreateModulePanel("Notifications", "System notifications.", table, IconFactory.CreateIcon("network"), Nothing, Nothing))
        End Sub

        Private Sub DisplayModulePanel(panel As Panel)
            panelDashboardContent.Controls.Clear()
            panelDashboardContent.Controls.Add(panel)
        End Sub

        Private Sub SelectModule(title As String, subtitle As String)
            lblHeaderTitle.Text = title
            lblHeaderSubtitle.Text = subtitle
        End Sub

        Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
            LoadDashboard()
        End Sub

        Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
            Close()
        End Sub

        Private Sub btnSettings_Click(sender As Object, e As EventArgs) Handles btnSettings.Click
            ShowSettingsModule()
        End Sub

        Private Sub btnUsers_Click(sender As Object, e As EventArgs) Handles btnUsers.Click
            ShowUsersModule()
        End Sub

        Private Sub btnComputers_Click(sender As Object, e As EventArgs) Handles btnComputers.Click
            ShowComputersModule()
        End Sub

        Private Sub btnMaintenance_Click(sender As Object, e As EventArgs) Handles btnMaintenance.Click
            ShowMaintenanceModule()
        End Sub

        Private Sub btnInventory_Click(sender As Object, e As EventArgs) Handles btnInventory.Click
            ShowInventoryModule()
        End Sub

        Private Sub btnLecturers_Click(sender As Object, e As EventArgs) Handles btnLecturers.Click
            ShowLecturersModule()
        End Sub

        Private Sub btnLabs_Click(sender As Object, e As EventArgs) Handles btnLabs.Click
            ShowLabsModule()
        End Sub

        Private Sub btnSessions_Click(sender As Object, e As EventArgs) Handles btnSessions.Click
            ShowSessionsModule()
        End Sub

        Private Sub btnReservations_Click(sender As Object, e As EventArgs) Handles btnReservations.Click
            ShowReservationsModule()
        End Sub

        Private Sub btnReports_Click(sender As Object, e As EventArgs) Handles btnReports.Click
            ShowReportsModule()
        End Sub

        Private Sub btnNotifications_Click(sender As Object, e As EventArgs) Handles btnNotifications.Click
            ShowNotificationsModule()
        End Sub

        Private Sub LogException(ex As Exception, context As String)
            Try
                Dim logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TaTU_CS_CLMS-error.log")
                Dim text = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {context}{Environment.NewLine}{ex}{Environment.NewLine}{Environment.NewLine}"
                File.AppendAllText(logPath, text)
            Catch
            End Try
        End Sub
    End Class
End Namespace