Imports System.Drawing
Imports System.Windows.Forms

Namespace TaTU_CS_CLMS.Forms
    Partial Public Class LoginForm
        Private components As System.ComponentModel.IContainer = Nothing
        Private panelOuter As Panel
        Private panelLogin As Panel
        Private lblTitle As Label
        Private lblSubtitle As Label
        Private txtUsername As TextBox
        Private txtPassword As TextBox
        Private WithEvents btnLogin As Button
        Private lblUsername As Label
        Private lblPassword As Label
        Private logoPanel As Panel
        Private lblUniversity As Label
        Private lblSystemName As Label

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        Private Sub InitializeComponent()
            Me.panelOuter = New Panel()
            Me.panelLogin = New Panel()
            Me.lblTitle = New Label()
            Me.lblSubtitle = New Label()
            Me.txtUsername = New TextBox()
            Me.txtPassword = New TextBox()
            Me.btnLogin = New Button()
            Me.lblUsername = New Label()
            Me.lblPassword = New Label()
            Me.logoPanel = New Panel()
            Me.lblUniversity = New Label()
            Me.lblSystemName = New Label()
            Me.panelOuter.SuspendLayout()
            Me.panelLogin.SuspendLayout()
            Me.logoPanel.SuspendLayout()
            Me.SuspendLayout()
            ' 
            ' panelOuter
            ' 
            Me.panelOuter.BackColor = System.Drawing.Color.FromArgb(248, 250, 252)
            Me.panelOuter.Controls.Add(Me.panelLogin)
            Me.panelOuter.Dock = DockStyle.Fill
            Me.panelOuter.Location = New System.Drawing.Point(0, 0)
            Me.panelOuter.Name = "panelOuter"
            Me.panelOuter.Padding = New Padding(48)
            Me.panelOuter.Size = New System.Drawing.Size(900, 620)
            Me.panelOuter.TabIndex = 0
            ' 
            ' panelLogin
            ' 
            Me.panelLogin.BackColor = System.Drawing.Color.White
            Me.panelLogin.BorderStyle = BorderStyle.None
            Me.panelLogin.Controls.Add(Me.lblTitle)
            Me.panelLogin.Controls.Add(Me.lblSubtitle)
            Me.panelLogin.Controls.Add(Me.txtUsername)
            Me.panelLogin.Controls.Add(Me.txtPassword)
            Me.panelLogin.Controls.Add(Me.btnLogin)
            Me.panelLogin.Controls.Add(Me.lblUsername)
            Me.panelLogin.Controls.Add(Me.lblPassword)
            Me.panelLogin.Controls.Add(Me.logoPanel)
            Me.panelLogin.Dock = DockStyle.Fill
            Me.panelLogin.Location = New System.Drawing.Point(48, 48)
            Me.panelLogin.Name = "panelLogin"
            Me.panelLogin.Padding = New Padding(32)
            Me.panelLogin.Size = New System.Drawing.Size(804, 524)
            Me.panelLogin.TabIndex = 0
            ' 
            ' lblTitle
            ' 
            Me.lblTitle.AutoSize = True
            Me.lblTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
            Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39)
            Me.lblTitle.Location = New System.Drawing.Point(38, 240)
            Me.lblTitle.Name = "lblTitle"
            Me.lblTitle.Size = New System.Drawing.Size(497, 41)
            Me.lblTitle.TabIndex = 0
            Me.lblTitle.Text = "Tamale Technical University Login"
            ' 
            ' lblSubtitle
            ' 
            Me.lblSubtitle.AutoSize = True
            Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99)
            Me.lblSubtitle.Location = New System.Drawing.Point(38, 290)
            Me.lblSubtitle.Name = "lblSubtitle"
            Me.lblSubtitle.Size = New System.Drawing.Size(575, 23)
            Me.lblSubtitle.TabIndex = 1
            Me.lblSubtitle.Text = "Computer Science Department Computer Lab Management System"
            ' 
            ' txtUsername
            ' 
            Me.txtUsername.BackColor = System.Drawing.Color.FromArgb(248, 250, 252)
            Me.txtUsername.BorderStyle = BorderStyle.None
            Me.txtUsername.Font = New System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.txtUsername.Location = New System.Drawing.Point(38, 390)
            Me.txtUsername.Name = "txtUsername"
            Me.txtUsername.Size = New System.Drawing.Size(480, 23)
            Me.txtUsername.TabIndex = 2
            ' 
            ' txtPassword
            ' 
            Me.txtPassword.BackColor = System.Drawing.Color.FromArgb(248, 250, 252)
            Me.txtPassword.BorderStyle = BorderStyle.None
            Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.txtPassword.Location = New System.Drawing.Point(38, 457)
            Me.txtPassword.Name = "txtPassword"
            Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(9679)
            Me.txtPassword.Size = New System.Drawing.Size(480, 23)
            Me.txtPassword.TabIndex = 3
            ' 
            ' btnLogin
            ' 
            Me.btnLogin.BackColor = System.Drawing.Color.FromArgb(37, 99, 235)
            Me.btnLogin.FlatAppearance.BorderSize = 0
            Me.btnLogin.FlatStyle = FlatStyle.Flat
            Me.btnLogin.Font = New System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
            Me.btnLogin.ForeColor = System.Drawing.Color.White
            Me.btnLogin.Location = New System.Drawing.Point(38, 500)
            Me.btnLogin.Name = "btnLogin"
            Me.btnLogin.Size = New System.Drawing.Size(480, 42)
            Me.btnLogin.TabIndex = 4
            Me.btnLogin.Text = "Sign In"
            Me.btnLogin.UseVisualStyleBackColor = False
            ' 
            ' lblUsername
            ' 
            Me.lblUsername.AutoSize = True
            Me.lblUsername.Font = New System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblUsername.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99)
            Me.lblUsername.Location = New System.Drawing.Point(38, 366)
            Me.lblUsername.Name = "lblUsername"
            Me.lblUsername.Size = New System.Drawing.Size(83, 20)
            Me.lblUsername.TabIndex = 5
            Me.lblUsername.Text = "Username"
            ' 
            ' lblPassword
            ' 
            Me.lblPassword.AutoSize = True
            Me.lblPassword.Font = New System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblPassword.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99)
            Me.lblPassword.Location = New System.Drawing.Point(38, 433)
            Me.lblPassword.Name = "lblPassword"
            Me.lblPassword.Size = New System.Drawing.Size(79, 20)
            Me.lblPassword.TabIndex = 6
            Me.lblPassword.Text = "Password"
            ' 
            ' logoPanel
            ' 
            Me.logoPanel.BackColor = System.Drawing.Color.FromArgb(59, 130, 246)
            Me.logoPanel.Controls.Add(Me.lblUniversity)
            Me.logoPanel.Controls.Add(Me.lblSystemName)
            Me.logoPanel.Location = New System.Drawing.Point(38, 32)
            Me.logoPanel.Name = "logoPanel"
            Me.logoPanel.Size = New System.Drawing.Size(728, 184)
            Me.logoPanel.TabIndex = 7
            ' 
            ' lblUniversity
            ' 
            Me.lblUniversity.AutoSize = True
            Me.lblUniversity.Font = New System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
            Me.lblUniversity.ForeColor = System.Drawing.Color.White
            Me.lblUniversity.Location = New System.Drawing.Point(24, 32)
            Me.lblUniversity.Name = "lblUniversity"
            Me.lblUniversity.Size = New System.Drawing.Size(496, 41)
            Me.lblUniversity.TabIndex = 0
            Me.lblUniversity.Text = "Tamale Technical University"
            ' 
            ' lblSystemName
            ' 
            Me.lblSystemName.AutoSize = True
            Me.lblSystemName.Font = New System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            Me.lblSystemName.ForeColor = System.Drawing.Color.WhiteSmoke
            Me.lblSystemName.Location = New System.Drawing.Point(24, 88)
            Me.lblSystemName.Name = "lblSystemName"
            Me.lblSystemName.Size = New System.Drawing.Size(557, 25)
            Me.lblSystemName.TabIndex = 1
            Me.lblSystemName.Text = "Computer Science Department Computer Lab Management System"
            ' 
            ' LoginForm
            ' 
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8F, 20F)
            Me.AutoScaleMode = AutoScaleMode.Font
            Me.BackColor = System.Drawing.Color.FromArgb(248, 250, 252)
            Me.ClientSize = New System.Drawing.Size(900, 620)
            Me.Controls.Add(Me.panelOuter)
            Me.FormBorderStyle = FormBorderStyle.FixedSingle
            Me.MaximizeBox = True
            Me.MinimizeBox = True
            Me.ControlBox = True
            Me.Name = "LoginForm"
            Me.StartPosition = FormStartPosition.CenterScreen
            Me.Text = "Tamale Technical University - Login"
            Me.panelOuter.ResumeLayout(False)
            Me.panelLogin.ResumeLayout(False)
            Me.panelLogin.PerformLayout()
            Me.logoPanel.ResumeLayout(False)
            Me.logoPanel.PerformLayout()
            Me.ResumeLayout(False)
        End Sub
    End Class
End Namespace
