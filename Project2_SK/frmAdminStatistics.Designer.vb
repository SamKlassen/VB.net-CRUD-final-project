<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdminStatistics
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblTotalCustomers = New System.Windows.Forms.Label()
        Me.lblTotalFlights = New System.Windows.Forms.Label()
        Me.lblAvgCustomerMiles = New System.Windows.Forms.Label()
        Me.FlightsTaken = New System.Windows.Forms.Label()
        Me.AverageMileage = New System.Windows.Forms.Label()
        Me.lstPilotMiles = New System.Windows.Forms.ListBox()
        Me.lstAttendantMiles = New System.Windows.Forms.ListBox()
        Me.lblpilotmi = New System.Windows.Forms.Label()
        Me.lblAttendantmi = New System.Windows.Forms.Label()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(96, 56)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(129, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Total Customers:"
        '
        'lblTotalCustomers
        '
        Me.lblTotalCustomers.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblTotalCustomers.Location = New System.Drawing.Point(240, 55)
        Me.lblTotalCustomers.Name = "lblTotalCustomers"
        Me.lblTotalCustomers.Size = New System.Drawing.Size(100, 23)
        Me.lblTotalCustomers.TabIndex = 1
        '
        'lblTotalFlights
        '
        Me.lblTotalFlights.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblTotalFlights.Location = New System.Drawing.Point(240, 121)
        Me.lblTotalFlights.Name = "lblTotalFlights"
        Me.lblTotalFlights.Size = New System.Drawing.Size(100, 23)
        Me.lblTotalFlights.TabIndex = 2
        '
        'lblAvgCustomerMiles
        '
        Me.lblAvgCustomerMiles.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblAvgCustomerMiles.Location = New System.Drawing.Point(240, 186)
        Me.lblAvgCustomerMiles.Name = "lblAvgCustomerMiles"
        Me.lblAvgCustomerMiles.Size = New System.Drawing.Size(100, 23)
        Me.lblAvgCustomerMiles.TabIndex = 3
        '
        'FlightsTaken
        '
        Me.FlightsTaken.AutoSize = True
        Me.FlightsTaken.Location = New System.Drawing.Point(78, 122)
        Me.FlightsTaken.Name = "FlightsTaken"
        Me.FlightsTaken.Size = New System.Drawing.Size(147, 20)
        Me.FlightsTaken.TabIndex = 4
        Me.FlightsTaken.Text = "Total Flights Taken:"
        '
        'AverageMileage
        '
        Me.AverageMileage.AutoSize = True
        Me.AverageMileage.Location = New System.Drawing.Point(12, 187)
        Me.AverageMileage.Name = "AverageMileage"
        Me.AverageMileage.Size = New System.Drawing.Size(213, 20)
        Me.AverageMileage.TabIndex = 5
        Me.AverageMileage.Text = "Average Miles Per Customer:"
        '
        'lstPilotMiles
        '
        Me.lstPilotMiles.FormattingEnabled = True
        Me.lstPilotMiles.ItemHeight = 20
        Me.lstPilotMiles.Location = New System.Drawing.Point(377, 56)
        Me.lstPilotMiles.Name = "lstPilotMiles"
        Me.lstPilotMiles.Size = New System.Drawing.Size(317, 284)
        Me.lstPilotMiles.TabIndex = 6
        '
        'lstAttendantMiles
        '
        Me.lstAttendantMiles.FormattingEnabled = True
        Me.lstAttendantMiles.ItemHeight = 20
        Me.lstAttendantMiles.Location = New System.Drawing.Point(754, 56)
        Me.lstAttendantMiles.Name = "lstAttendantMiles"
        Me.lstAttendantMiles.Size = New System.Drawing.Size(317, 284)
        Me.lstAttendantMiles.TabIndex = 7
        '
        'lblpilotmi
        '
        Me.lblpilotmi.AutoSize = True
        Me.lblpilotmi.Location = New System.Drawing.Point(373, 28)
        Me.lblpilotmi.Name = "lblpilotmi"
        Me.lblpilotmi.Size = New System.Drawing.Size(126, 20)
        Me.lblpilotmi.TabIndex = 8
        Me.lblpilotmi.Text = "Pilot Flight Miles:"
        '
        'lblAttendantmi
        '
        Me.lblAttendantmi.AutoSize = True
        Me.lblAttendantmi.Location = New System.Drawing.Point(750, 28)
        Me.lblAttendantmi.Name = "lblAttendantmi"
        Me.lblAttendantmi.Size = New System.Drawing.Size(167, 20)
        Me.lblAttendantmi.TabIndex = 9
        Me.lblAttendantmi.Text = "Attendant Flight Miles:"
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(265, 306)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(75, 34)
        Me.btnExit.TabIndex = 10
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'frmAdminStatistics
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1107, 382)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.lblAttendantmi)
        Me.Controls.Add(Me.lblpilotmi)
        Me.Controls.Add(Me.lstAttendantMiles)
        Me.Controls.Add(Me.lstPilotMiles)
        Me.Controls.Add(Me.AverageMileage)
        Me.Controls.Add(Me.FlightsTaken)
        Me.Controls.Add(Me.lblAvgCustomerMiles)
        Me.Controls.Add(Me.lblTotalFlights)
        Me.Controls.Add(Me.lblTotalCustomers)
        Me.Controls.Add(Me.Label1)
        Me.Name = "frmAdminStatistics"
        Me.Text = "FlyMe2TheMoon Statistics"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents lblTotalCustomers As Label
    Friend WithEvents lblTotalFlights As Label
    Friend WithEvents lblAvgCustomerMiles As Label
    Friend WithEvents FlightsTaken As Label
    Friend WithEvents AverageMileage As Label
    Friend WithEvents lstPilotMiles As ListBox
    Friend WithEvents lstAttendantMiles As ListBox
    Friend WithEvents lblpilotmi As Label
    Friend WithEvents lblAttendantmi As Label
    Friend WithEvents btnExit As Button
End Class
