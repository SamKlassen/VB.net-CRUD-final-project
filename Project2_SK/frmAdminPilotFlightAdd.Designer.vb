<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdminPilotFlightAdd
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
        Me.cboPilots = New System.Windows.Forms.ComboBox()
        Me.cboFlights = New System.Windows.Forms.ComboBox()
        Me.lblAttendant = New System.Windows.Forms.Label()
        Me.lblFlight = New System.Windows.Forms.Label()
        Me.btnAssign = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'cboPilots
        '
        Me.cboPilots.FormattingEnabled = True
        Me.cboPilots.Location = New System.Drawing.Point(178, 60)
        Me.cboPilots.Name = "cboPilots"
        Me.cboPilots.Size = New System.Drawing.Size(296, 28)
        Me.cboPilots.TabIndex = 0
        '
        'cboFlights
        '
        Me.cboFlights.FormattingEnabled = True
        Me.cboFlights.Location = New System.Drawing.Point(178, 123)
        Me.cboFlights.Name = "cboFlights"
        Me.cboFlights.Size = New System.Drawing.Size(296, 28)
        Me.cboFlights.TabIndex = 1
        '
        'lblAttendant
        '
        Me.lblAttendant.AutoSize = True
        Me.lblAttendant.Location = New System.Drawing.Point(75, 63)
        Me.lblAttendant.Name = "lblAttendant"
        Me.lblAttendant.Size = New System.Drawing.Size(43, 20)
        Me.lblAttendant.TabIndex = 2
        Me.lblAttendant.Text = "Pilot:"
        '
        'lblFlight
        '
        Me.lblFlight.AutoSize = True
        Me.lblFlight.Location = New System.Drawing.Point(66, 126)
        Me.lblFlight.Name = "lblFlight"
        Me.lblFlight.Size = New System.Drawing.Size(52, 20)
        Me.lblFlight.TabIndex = 3
        Me.lblFlight.Text = "Flight:"
        '
        'btnAssign
        '
        Me.btnAssign.Location = New System.Drawing.Point(136, 190)
        Me.btnAssign.Name = "btnAssign"
        Me.btnAssign.Size = New System.Drawing.Size(114, 33)
        Me.btnAssign.TabIndex = 4
        Me.btnAssign.Text = "Assign"
        Me.btnAssign.UseVisualStyleBackColor = True
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(333, 190)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(114, 33)
        Me.btnExit.TabIndex = 5
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'frmAdminPilotFlightAdd
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(595, 278)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnAssign)
        Me.Controls.Add(Me.lblFlight)
        Me.Controls.Add(Me.lblAttendant)
        Me.Controls.Add(Me.cboFlights)
        Me.Controls.Add(Me.cboPilots)
        Me.Name = "frmAdminPilotFlightAdd"
        Me.Text = "Assign Pilot to Flight"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cboPilots As ComboBox
    Friend WithEvents cboFlights As ComboBox
    Friend WithEvents lblAttendant As Label
    Friend WithEvents lblFlight As Label
    Friend WithEvents btnAssign As Button
    Friend WithEvents btnExit As Button
End Class
