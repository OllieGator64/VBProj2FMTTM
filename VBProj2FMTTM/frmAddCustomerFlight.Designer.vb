<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAddCustomerFlight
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
        Me.cboFlights = New System.Windows.Forms.ComboBox()
        Me.txtSeat = New System.Windows.Forms.TextBox()
        Me.btnSubmit = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.radDesign = New System.Windows.Forms.RadioButton()
        Me.radReserved = New System.Windows.Forms.RadioButton()
        Me.grpAge = New System.Windows.Forms.GroupBox()
        Me.rad5 = New System.Windows.Forms.RadioButton()
        Me.rad565 = New System.Windows.Forms.RadioButton()
        Me.rad65 = New System.Windows.Forms.RadioButton()
        Me.GroupBox1.SuspendLayout()
        Me.grpAge.SuspendLayout()
        Me.SuspendLayout()
        '
        'cboFlights
        '
        Me.cboFlights.FormattingEnabled = True
        Me.cboFlights.Location = New System.Drawing.Point(12, 208)
        Me.cboFlights.Name = "cboFlights"
        Me.cboFlights.Size = New System.Drawing.Size(270, 24)
        Me.cboFlights.TabIndex = 0
        '
        'txtSeat
        '
        Me.txtSeat.Location = New System.Drawing.Point(56, 251)
        Me.txtSeat.Name = "txtSeat"
        Me.txtSeat.Size = New System.Drawing.Size(226, 22)
        Me.txtSeat.TabIndex = 1
        '
        'btnSubmit
        '
        Me.btnSubmit.Location = New System.Drawing.Point(12, 299)
        Me.btnSubmit.Name = "btnSubmit"
        Me.btnSubmit.Size = New System.Drawing.Size(270, 23)
        Me.btnSubmit.TabIndex = 2
        Me.btnSubmit.Text = "Submit"
        Me.btnSubmit.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 257)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(38, 16)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Seat:"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.radDesign)
        Me.GroupBox1.Controls.Add(Me.radReserved)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(270, 79)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "grpReserved"
        '
        'radDesign
        '
        Me.radDesign.AutoSize = True
        Me.radDesign.Enabled = False
        Me.radDesign.Location = New System.Drawing.Point(7, 49)
        Me.radDesign.Name = "radDesign"
        Me.radDesign.Size = New System.Drawing.Size(198, 20)
        Me.radDesign.TabIndex = 1
        Me.radDesign.TabStop = True
        Me.radDesign.Text = "Designated Seat at Check-in"
        Me.radDesign.UseVisualStyleBackColor = True
        '
        'radReserved
        '
        Me.radReserved.AutoSize = True
        Me.radReserved.Enabled = False
        Me.radReserved.Location = New System.Drawing.Point(7, 22)
        Me.radReserved.Name = "radReserved"
        Me.radReserved.Size = New System.Drawing.Size(217, 20)
        Me.radReserved.TabIndex = 0
        Me.radReserved.TabStop = True
        Me.radReserved.Text = "Reserved - (Adds $125 to Price)"
        Me.radReserved.UseVisualStyleBackColor = True
        '
        'grpAge
        '
        Me.grpAge.Controls.Add(Me.rad5)
        Me.grpAge.Controls.Add(Me.rad565)
        Me.grpAge.Controls.Add(Me.rad65)
        Me.grpAge.Location = New System.Drawing.Point(12, 97)
        Me.grpAge.Name = "grpAge"
        Me.grpAge.Size = New System.Drawing.Size(270, 105)
        Me.grpAge.TabIndex = 5
        Me.grpAge.TabStop = False
        Me.grpAge.Text = "grpAge"
        '
        'rad5
        '
        Me.rad5.AutoSize = True
        Me.rad5.Enabled = False
        Me.rad5.Location = New System.Drawing.Point(7, 75)
        Me.rad5.Name = "rad5"
        Me.rad5.Size = New System.Drawing.Size(218, 20)
        Me.rad5.TabIndex = 2
        Me.rad5.TabStop = True
        Me.rad5.Text = "Age is 5- (Deducts 65% of Price)"
        Me.rad5.UseVisualStyleBackColor = True
        '
        'rad565
        '
        Me.rad565.AutoSize = True
        Me.rad565.Enabled = False
        Me.rad565.Location = New System.Drawing.Point(7, 49)
        Me.rad565.Name = "rad565"
        Me.rad565.Size = New System.Drawing.Size(112, 20)
        Me.rad565.TabIndex = 1
        Me.rad565.TabStop = True
        Me.rad565.Text = "Age is Neither"
        Me.rad565.UseVisualStyleBackColor = True
        '
        'rad65
        '
        Me.rad65.AutoSize = True
        Me.rad65.Enabled = False
        Me.rad65.Location = New System.Drawing.Point(7, 22)
        Me.rad65.Name = "rad65"
        Me.rad65.Size = New System.Drawing.Size(228, 20)
        Me.rad65.TabIndex = 0
        Me.rad65.TabStop = True
        Me.rad65.Text = "Age is 65+ (Deducts 20% of Price)"
        Me.rad65.UseVisualStyleBackColor = True
        '
        'frmAddCustomerFlight
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(307, 331)
        Me.Controls.Add(Me.grpAge)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnSubmit)
        Me.Controls.Add(Me.txtSeat)
        Me.Controls.Add(Me.cboFlights)
        Me.Name = "frmAddCustomerFlight"
        Me.Text = "frmAddCustomerFlight"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.grpAge.ResumeLayout(False)
        Me.grpAge.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cboFlights As ComboBox
    Friend WithEvents txtSeat As TextBox
    Friend WithEvents btnSubmit As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents radDesign As RadioButton
    Friend WithEvents radReserved As RadioButton
    Friend WithEvents grpAge As GroupBox
    Friend WithEvents rad565 As RadioButton
    Friend WithEvents rad65 As RadioButton
    Friend WithEvents rad5 As RadioButton
End Class
