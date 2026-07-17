Imports System.Drawing
Imports System.Windows.Forms

Namespace TaTU_CS_CLMS.Forms
    Public Class AddRecordForm
        Inherits Form

        Private ReadOnly fieldNames As List(Of String)
        Private ReadOnly textBoxes As New Dictionary(Of String, TextBox)()
        Public ReadOnly Property Values As Dictionary(Of String, String)

        Public Sub New(title As String, fieldNames As List(Of String))
            Me.fieldNames = fieldNames
            Values = New Dictionary(Of String, String)()
            InitializeComponent(title)
        End Sub

        Private Sub InitializeComponent(title As String)
            Text = title
            Size = New Size(420, 80 + fieldNames.Count * 44)
            MinimumSize = New Size(420, 80 + fieldNames.Count * 44)
            StartPosition = FormStartPosition.CenterParent
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            ShowInTaskbar = False
            BackColor = Color.White

            Dim y = 16
            For Each fieldName In fieldNames
                Dim label = New Label() With {
                    .Text = fieldName,
                    .Font = New Font("Segoe UI", 9F, FontStyle.Regular),
                    .ForeColor = Color.FromArgb(31, 41, 55),
                    .AutoSize = True,
                    .Location = New Point(16, y)
                }
                Controls.Add(label)

                Dim textBox = New TextBox() With {
                    .Size = New Size(360, 28),
                    .Location = New Point(16, y + 20)
                }
                Controls.Add(textBox)
                textBoxes.Add(fieldName, textBox)
                y += 44
            Next

            Dim btnCancel = New Button() With {
                .Text = "Cancel",
                .Size = New Size(100, 32),
                .Location = New Point(200, y),
                .DialogResult = DialogResult.Cancel,
                .FlatStyle = FlatStyle.Flat,
                .BackColor = Color.FromArgb(229, 231, 235),
                .ForeColor = Color.FromArgb(17, 24, 39)
            }
            btnCancel.FlatAppearance.BorderSize = 0
            Controls.Add(btnCancel)

            Dim btnOk = New Button() With {
                .Text = "Save",
                .Size = New Size(100, 32),
                .Location = New Point(320, y),
                .DialogResult = DialogResult.OK,
                .FlatStyle = FlatStyle.Flat,
                .BackColor = Color.FromArgb(37, 99, 235),
                .ForeColor = Color.White
            }
            btnOk.FlatAppearance.BorderSize = 0
            AddHandler btnOk.Click, AddressOf OnOkClicked
            Controls.Add(btnOk)

            AcceptButton = btnOk
            CancelButton = btnCancel
        End Sub

        Private Sub OnOkClicked(sender As Object, e As EventArgs)
            Values.Clear()
            For Each pair In textBoxes
                Values(pair.Key) = pair.Value.Text.Trim()
            Next
            DialogResult = DialogResult.OK
            Close()
        End Sub
    End Class
End Namespace