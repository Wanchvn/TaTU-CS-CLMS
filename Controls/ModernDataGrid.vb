Imports System.Drawing
Imports System.Windows.Forms

Namespace TaTU_CS_CLMS.Controls
    Public Class ModernDataGrid
        Inherits DataGridView

        Public Sub New()
            DoubleBuffered = True
            AllowUserToAddRows = False
            AllowUserToDeleteRows = False
            AllowUserToResizeRows = False
            BackgroundColor = Color.White
            BorderStyle = BorderStyle.None
            CellBorderStyle = DataGridViewCellBorderStyle.None
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            RowHeadersVisible = False
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
            MultiSelect = False
            EnableHeadersVisualStyles = False
            GridColor = Color.FromArgb(229, 231, 235)
            ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252)
            ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(17, 24, 39)
            ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI Semibold", 10F)
            ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
            DefaultCellStyle.BackColor = Color.White
            DefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55)
            DefaultCellStyle.SelectionBackColor = Color.FromArgb(226, 232, 240)
            DefaultCellStyle.SelectionForeColor = Color.FromArgb(17, 24, 39)
            AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252)
            RowTemplate.Height = 38
            Margin = New Padding(0)
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        End Sub
    End Class
End Namespace
