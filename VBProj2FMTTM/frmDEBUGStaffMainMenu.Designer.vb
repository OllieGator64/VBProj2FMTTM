<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDEBUGStaffMainMenu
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
        Me.btnPilot = New System.Windows.Forms.Button()
        Me.btnAttendant = New System.Windows.Forms.Button()
        Me.btnAdmin = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnPilot
        '
        Me.btnPilot.Location = New System.Drawing.Point(12, 12)
        Me.btnPilot.Name = "btnPilot"
        Me.btnPilot.Size = New System.Drawing.Size(776, 88)
        Me.btnPilot.TabIndex = 0
        Me.btnPilot.Text = "Pilot"
        Me.btnPilot.UseVisualStyleBackColor = True
        '
        'btnAttendant
        '
        Me.btnAttendant.Location = New System.Drawing.Point(12, 106)
        Me.btnAttendant.Name = "btnAttendant"
        Me.btnAttendant.Size = New System.Drawing.Size(776, 88)
        Me.btnAttendant.TabIndex = 1
        Me.btnAttendant.Text = "Attendant"
        Me.btnAttendant.UseVisualStyleBackColor = True
        '
        'btnAdmin
        '
        Me.btnAdmin.Location = New System.Drawing.Point(12, 200)
        Me.btnAdmin.Name = "btnAdmin"
        Me.btnAdmin.Size = New System.Drawing.Size(776, 88)
        Me.btnAdmin.TabIndex = 2
        Me.btnAdmin.Text = "Admin"
        Me.btnAdmin.UseVisualStyleBackColor = True
        '
        'frmDEBUGStaffMainMenu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 296)
        Me.Controls.Add(Me.btnAdmin)
        Me.Controls.Add(Me.btnAttendant)
        Me.Controls.Add(Me.btnPilot)
        Me.Name = "frmDEBUGStaffMainMenu"
        Me.Text = "frmDEBUGStaffMainMenu"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnPilot As Button
    Friend WithEvents btnAttendant As Button
    Friend WithEvents btnAdmin As Button
End Class
