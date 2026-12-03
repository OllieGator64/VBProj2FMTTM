<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmManageAttendants
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btnAddAttendantFlights = New System.Windows.Forms.Button()
        Me.btnAddAttendant = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnAddAttendantFlights
        '
        Me.btnAddAttendantFlights.Location = New System.Drawing.Point(12, 136)
        Me.btnAddAttendantFlights.Name = "btnAddAttendantFlights"
        Me.btnAddAttendantFlights.Size = New System.Drawing.Size(776, 118)
        Me.btnAddAttendantFlights.TabIndex = 3
        Me.btnAddAttendantFlights.Text = "Add Attendant Flights"
        Me.btnAddAttendantFlights.UseVisualStyleBackColor = True
        '
        'btnAddAttendant
        '
        Me.btnAddAttendant.Location = New System.Drawing.Point(12, 12)
        Me.btnAddAttendant.Name = "btnAddAttendant"
        Me.btnAddAttendant.Size = New System.Drawing.Size(776, 118)
        Me.btnAddAttendant.TabIndex = 2
        Me.btnAddAttendant.Text = "Add Attendant"
        Me.btnAddAttendant.UseVisualStyleBackColor = True
        '
        'frmManageAttendants
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 262)
        Me.Controls.Add(Me.btnAddAttendantFlights)
        Me.Controls.Add(Me.btnAddAttendant)
        Me.Name = "frmManageAttendants"
        Me.Text = "frmManageAttendants"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnAddAttendantFlights As Button
    Friend WithEvents btnAddAttendant As Button
End Class
