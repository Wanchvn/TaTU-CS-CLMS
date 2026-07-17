Imports System.Drawing
Imports System.Windows.Forms
Imports TaTU_CS_CLMS.Controls

Namespace TaTU_CS_CLMS.Forms
    Partial Public Class MainForm
        Private components As System.ComponentModel.IContainer = Nothing
        Private panelSidebar As Panel
        Private panelTop As Panel
        Private panelFooter As Panel
        Private panelDashboardContent As Panel
        Private lblHeaderTitle As Label
        Private lblHeaderSubtitle As Label
        Private lblFooter As Label
        Private lblUserName As Label
        Private lblUserRole As Label
        Private WithEvents btnDashboard As SidebarButton
        Private WithEvents btnUsers As SidebarButton
        Private WithEvents btnComputers As SidebarButton
        Private WithEvents btnMaintenance As SidebarButton
        Private WithEvents btnInventory As SidebarButton
        Private WithEvents btnReports As SidebarButton
        Private WithEvents btnSettings As SidebarButton
        Private WithEvents btnLogout As SidebarButton
        Private WithEvents btnLecturers As SidebarButton
        Private WithEvents btnLabs As SidebarButton
        Private WithEvents btnSessions As SidebarButton
        Private WithEvents btnReservations As SidebarButton
        Private WithEvents btnNotifications As SidebarButton

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        Private Sub InitializeComponent()
            Me.panelSidebar = New Panel()
            Me.btnLogout = New TaTU_CS_CLMS.Controls.SidebarButton()
            Me.btnSettings = New TaTU_CS_CLMS.Controls.SidebarButton()
            Me.btnReports = New TaTU_CS_CLMS.Controls.SidebarButton()
            Me.btnInventory = New TaTU_CS_CLMS.Controls.SidebarButton()
            Me.btnMaintenance = New TaTU_CS_CLMS.Controls.SidebarButton()
            Me.btnReservations = New TaTU_CS_CLMS.Controls.SidebarButton()
            Me.btnSessions = New TaTU_CS_CLMS.Controls.SidebarButton()
            Me.btnLabs = New TaTU_CS_CLMS.Controls.SidebarButton()
            Me.btnComputers = New TaTU_CS_CLMS.Controls.SidebarButton()
            Me.btnLecturers = New TaTU_CS_CLMS.Controls.SidebarButton()
            Me.btnUsers = New TaTU_CS_CLMS.Controls.SidebarButton()
            Me.btnDashboard = New TaTU_CS_CLMS.Controls.SidebarButton()
            Me.btnNotifications = New TaTU_CS_CLMS.Controls.SidebarButton()
            Me.lblUserRole = New Label()
            Me.lblUserName = New Label()
            Me.panelTop = New Panel()
            Me.lblHeaderTitle = New Label()
            Me.lblHeaderSubtitle = New Label()
            Me.panelDashboardContent = New Panel()
            Me.panelFooter = New Panel()
            Me.lblFooter = New Label()
            Me.panelSidebar.SuspendLayout()
            Me.panelTop.SuspendLayout()
            Me.panelFooter.SuspendLayout()
            Me.SuspendLayout()
            ' 
            ' panelSidebar
            ' 
            Me.panelSidebar.BackColor = System.Drawing.Color.FromArgb(15, 23, 42)
            Me.panelSidebar.Controls.Add(Me.btnNotifications)
            Me.panelSidebar.Controls.Add(Me.btnLogout)
            Me.panelSidebar.Controls.Add(Me.btnSettings)
            Me.panelSidebar.Controls.Add(Me.btnReports)
            Me.panelSidebar.Controls.Add(Me.btnInventory)
            Me.panelSidebar.Controls.Add(Me.btnMaintenance)
            Me.panelSidebar.Controls.Add(Me.btnReservations)
            Me.panelSidebar.Controls.Add(Me.btnSessions)
            Me.panelSidebar.Controls.Add(Me.btnLabs)
            Me.panelSidebar.Controls.Add(Me.btnComputers)
            Me.panelSidebar.Controls.Add(Me.btnLecturers)
            Me.panelSidebar.Controls.Add(Me.btnUsers)
            Me.panelSidebar.Controls.Add(Me.btnDashboard)
            Me.panelSidebar.Controls.Add(Me.lblUserRole)
            Me.panelSidebar.Controls.Add(Me.lblUserName)
            Me.panelSidebar.Dock = DockStyle.Left
            Me.panelSidebar.Location = New System.Drawing.Point(0, 0)
            Me.panelSidebar.Name = "panelSidebar"
            Me.panelSidebar.Padding = New Padding(0, 24, 0, 24)
            Me.panelSidebar.Size = New System.Drawing.Size(240, 760)
            Me.panelSidebar.TabIndex = 0
            ' 
            ' btnLogout
            ' 
            Me.btnLogout.Anchor = CType((AnchorStyles.Bottom Or AnchorStyles.Left), AnchorStyles)
            Me.btnLogout.FlatAppearance.BorderSize = 0
            Me.btnLogout.Location = New System.Drawing.Point(12, 700)
            Me.btnLogout.Name = "btnLogout"
            Me.btnLogout.Size = New System.Drawing.Size(216, 50)
            Me.btnLogout.TabIndex = 12
            Me.btnLogout.Text = "🚪 Logout"
            Me.btnLogout.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' btnSettings
            ' 
            Me.btnSettings.FlatAppearance.BorderSize = 0
            Me.btnSettings.Location = New System.Drawing.Point(12, 636)
            Me.btnSettings.Name = "btnSettings"
            Me.btnSettings.Size = New System.Drawing.Size(216, 50)
            Me.btnSettings.TabIndex = 11
            Me.btnSettings.Text = "⚙ Settings"
            Me.btnSettings.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' btnReports
            ' 
            Me.btnReports.FlatAppearance.BorderSize = 0
            Me.btnReports.Location = New System.Drawing.Point(12, 572)
            Me.btnReports.Name = "btnReports"
            Me.btnReports.Size = New System.Drawing.Size(216, 50)
            Me.btnReports.TabIndex = 10
            Me.btnReports.Text = "📊 Reports"
            Me.btnReports.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' btnInventory
            ' 
            Me.btnInventory.FlatAppearance.BorderSize = 0
            Me.btnInventory.Location = New System.Drawing.Point(12, 508)
            Me.btnInventory.Name = "btnInventory"
            Me.btnInventory.Size = New System.Drawing.Size(216, 50)
            Me.btnInventory.TabIndex = 9
            Me.btnInventory.Text = "📦 Inventory"
            Me.btnInventory.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' btnMaintenance
            ' 
            Me.btnMaintenance.FlatAppearance.BorderSize = 0
            Me.btnMaintenance.Location = New System.Drawing.Point(12, 444)
            Me.btnMaintenance.Name = "btnMaintenance"
            Me.btnMaintenance.Size = New System.Drawing.Size(216, 50)
            Me.btnMaintenance.TabIndex = 8
            Me.btnMaintenance.Text = "🔧 Maintenance"
            Me.btnMaintenance.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' btnReservations
            ' 
            Me.btnReservations.FlatAppearance.BorderSize = 0
            Me.btnReservations.Location = New System.Drawing.Point(12, 380)
            Me.btnReservations.Name = "btnReservations"
            Me.btnReservations.Size = New System.Drawing.Size(216, 50)
            Me.btnReservations.TabIndex = 7
            Me.btnReservations.Text = "📖 Reservations"
            Me.btnReservations.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' btnSessions
            ' 
            Me.btnSessions.FlatAppearance.BorderSize = 0
            Me.btnSessions.Location = New System.Drawing.Point(12, 316)
            Me.btnSessions.Name = "btnSessions"
            Me.btnSessions.Size = New System.Drawing.Size(216, 50)
            Me.btnSessions.TabIndex = 6
            Me.btnSessions.Text = "📅 Lab Sessions"
            Me.btnSessions.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' btnLabs
            ' 
            Me.btnLabs.FlatAppearance.BorderSize = 0
            Me.btnLabs.Location = New System.Drawing.Point(12, 252)
            Me.btnLabs.Name = "btnLabs"
            Me.btnLabs.Size = New System.Drawing.Size(216, 50)
            Me.btnLabs.TabIndex = 5
            Me.btnLabs.Text = "🏢 Laboratories"
            Me.btnLabs.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' btnComputers
            ' 
            Me.btnComputers.FlatAppearance.BorderSize = 0
            Me.btnComputers.Location = New System.Drawing.Point(12, 188)
            Me.btnComputers.Name = "btnComputers"
            Me.btnComputers.Size = New System.Drawing.Size(216, 50)
            Me.btnComputers.TabIndex = 4
            Me.btnComputers.Text = "💻 Computers"
            Me.btnComputers.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' btnLecturers
            ' 
            Me.btnLecturers.FlatAppearance.BorderSize = 0
            Me.btnLecturers.Location = New System.Drawing.Point(12, 124)
            Me.btnLecturers.Name = "btnLecturers"
            Me.btnLecturers.Size = New System.Drawing.Size(216, 50)
            Me.btnLecturers.TabIndex = 3
            Me.btnLecturers.Text = "👨‍🏫 Lecturers"
            Me.btnLecturers.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' btnUsers
            ' 
            Me.btnUsers.FlatAppearance.BorderSize = 0
            Me.btnUsers.Location = New System.Drawing.Point(12, 60)
            Me.btnUsers.Name = "btnUsers"
            Me.btnUsers.Size = New System.Drawing.Size(216, 50)
            Me.btnUsers.TabIndex = 2
            Me.btnUsers.Text = "👨‍🎓 Students"
            Me.btnUsers.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' btnDashboard
            ' 
            Me.btnDashboard.FlatAppearance.BorderSize = 0
            Me.btnDashboard.Location = New System.Drawing.Point(12, 0)
            Me.btnDashboard.Name = "btnDashboard"
            Me.btnDashboard.Size = New System.Drawing.Size(216, 50)
            Me.btnDashboard.TabIndex = 1
            Me.btnDashboard.Text = "🏠 Dashboard"
            Me.btnDashboard.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' btnNotifications
            ' 
            Me.btnNotifications.FlatAppearance.BorderSize = 0
            Me.btnNotifications.Location = New System.Drawing.Point(12, 568)
            Me.btnNotifications.Name = "btnNotifications"
            Me.btnNotifications.Size = New System.Drawing.Size(216, 50)
            Me.btnNotifications.TabIndex = 13
            Me.btnNotifications.Text = "🔔 Notifications"
            Me.btnNotifications.TextAlign = ContentAlignment.MiddleLeft
            Me.btnNotifications.Visible = False
            ' 
            ' lblUserRole
            ' 
            Me.lblUserRole.AutoSize = True
            Me.lblUserRole.Font = New System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184)
            Me.lblUserRole.Location = New System.Drawing.Point(16, 672)
            Me.lblUserRole.Name = "lblUserRole"
            Me.lblUserRole.Size = New System.Drawing.Size(75, 19)
            Me.lblUserRole.TabIndex = 14
            Me.lblUserRole.Text = "User Role"
            ' 
            ' lblUserName
            ' 
            Me.lblUserName.AutoSize = True
            Me.lblUserName.Font = New System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
            Me.lblUserName.ForeColor = System.Drawing.Color.White
            Me.lblUserName.Location = New System.Drawing.Point(16, 640)
            Me.lblUserName.Name = "lblUserName"
            Me.lblUserName.Size = New System.Drawing.Size(111, 23)
            Me.lblUserName.TabIndex = 15
            Me.lblUserName.Text = "Welcome, User"
            ' 
            ' panelTop
            ' 
            Me.panelTop.BackColor = System.Drawing.Color.White
            Me.panelTop.Controls.Add(Me.lblHeaderSubtitle)
            Me.panelTop.Controls.Add(Me.lblHeaderTitle)
            Me.panelTop.Dock = DockStyle.Top
            Me.panelTop.Location = New System.Drawing.Point(240, 0)
            Me.panelTop.Name = "panelTop"
            Me.panelTop.Padding = New Padding(24)
            Me.panelTop.Size = New System.Drawing.Size(1120, 124)
            Me.panelTop.TabIndex = 1
            ' 
            ' lblHeaderTitle
            ' 
            Me.lblHeaderTitle.AutoSize = True
            Me.lblHeaderTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
            Me.lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39)
            Me.lblHeaderTitle.Location = New System.Drawing.Point(24, 24)
            Me.lblHeaderTitle.Name = "lblHeaderTitle"
            Me.lblHeaderTitle.Size = New System.Drawing.Size(314, 41)
            Me.lblHeaderTitle.TabIndex = 0
            Me.lblHeaderTitle.Text = "Computer Lab Management"
            ' 
            ' lblHeaderSubtitle
            ' 
            Me.lblHeaderSubtitle.AutoSize = True
            Me.lblHeaderSubtitle.Font = New System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99)
            Me.lblHeaderSubtitle.Location = New System.Drawing.Point(24, 72)
            Me.lblHeaderSubtitle.Name = "lblHeaderSubtitle"
            Me.lblHeaderSubtitle.Size = New System.Drawing.Size(443, 23)
            Me.lblHeaderSubtitle.TabIndex = 1
            Me.lblHeaderSubtitle.Text = "Dashboard overview for the Computer Science Department"
            ' 
            ' panelDashboardContent
            ' 
            Me.panelDashboardContent.AutoScroll = True
            Me.panelDashboardContent.BackColor = System.Drawing.Color.FromArgb(248, 250, 252)
            Me.panelDashboardContent.Dock = DockStyle.Fill
            Me.panelDashboardContent.Location = New System.Drawing.Point(240, 124)
            Me.panelDashboardContent.Name = "panelDashboardContent"
            Me.panelDashboardContent.Padding = New Padding(24)
            Me.panelDashboardContent.Size = New System.Drawing.Size(1120, 616)
            Me.panelDashboardContent.TabIndex = 2
            ' 
            ' panelFooter
            ' 
            Me.panelFooter.BackColor = System.Drawing.Color.FromArgb(249, 250, 251)
            Me.panelFooter.Controls.Add(Me.lblFooter)
            Me.panelFooter.Dock = DockStyle.Bottom
            Me.panelFooter.Location = New System.Drawing.Point(240, 740)
            Me.panelFooter.Name = "panelFooter"
            Me.panelFooter.Padding = New Padding(24)
            Me.panelFooter.Size = New System.Drawing.Size(1120, 40)
            Me.panelFooter.TabIndex = 3
            ' 
            ' lblFooter
            ' 
            Me.lblFooter.AutoSize = True
            Me.lblFooter.Font = New System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblFooter.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128)
            Me.lblFooter.Location = New System.Drawing.Point(24, 12)
            Me.lblFooter.Name = "lblFooter"
            Me.lblFooter.Size = New System.Drawing.Size(294, 19)
            Me.lblFooter.TabIndex = 0
            Me.lblFooter.Text = "Tamale Technical University - Computer Science Department"
            ' 
            ' MainForm
            ' 
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8F, 20F)
            Me.AutoScaleMode = AutoScaleMode.Font
            Me.ClientSize = New System.Drawing.Size(1360, 780)
            Me.Controls.Add(Me.panelDashboardContent)
            Me.Controls.Add(Me.panelFooter)
            Me.Controls.Add(Me.panelTop)
            Me.Controls.Add(Me.panelSidebar)
            Me.FormBorderStyle = FormBorderStyle.Sizable
            Me.MaximizeBox = True
            Me.KeyPreview = True
            Me.Name = "MainForm"
            Me.StartPosition = FormStartPosition.CenterScreen
            Me.Text = "TaTU-CS CLMS"
            Me.panelSidebar.ResumeLayout(False)
            Me.panelSidebar.PerformLayout()
            Me.panelTop.ResumeLayout(False)
            Me.panelTop.PerformLayout()
            Me.panelFooter.ResumeLayout(False)
            Me.panelFooter.PerformLayout()
            Me.ResumeLayout(False)
        End Sub
    End Class
End Namespace
