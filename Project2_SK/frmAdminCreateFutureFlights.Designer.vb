<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdminCreateFutureFlights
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
        Me.btnAddFlight = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.txtFlightDate = New System.Windows.Forms.TextBox()
        Me.lblFlightDate = New System.Windows.Forms.Label()
        Me.txtFlightNumber = New System.Windows.Forms.TextBox()
        Me.lblflightnumber = New System.Windows.Forms.Label()
        Me.lblTimeOfDeparture = New System.Windows.Forms.Label()
        Me.cboDepartureTimes = New System.Windows.Forms.ComboBox()
        Me.lbllandingtime = New System.Windows.Forms.Label()
        Me.cboLandingTimes = New System.Windows.Forms.ComboBox()
        Me.lblToAirport = New System.Windows.Forms.Label()
        Me.lblFromAirport = New System.Windows.Forms.Label()
        Me.cboFromAirport = New System.Windows.Forms.ComboBox()
        Me.cboToAirport = New System.Windows.Forms.ComboBox()
        Me.lblMiles = New System.Windows.Forms.Label()
        Me.txtFlightMiles = New System.Windows.Forms.TextBox()
        Me.lblPlaneID = New System.Windows.Forms.Label()
        Me.cboPlanes = New System.Windows.Forms.ComboBox()
        Me.SuspendLayout()
        '
        'btnAddFlight
        '
        Me.btnAddFlight.Location = New System.Drawing.Point(133, 562)
        Me.btnAddFlight.Name = "btnAddFlight"
        Me.btnAddFlight.Size = New System.Drawing.Size(132, 69)
        Me.btnAddFlight.TabIndex = 0
        Me.btnAddFlight.Text = "Add Future Flight"
        Me.btnAddFlight.UseVisualStyleBackColor = True
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(162, 675)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(75, 36)
        Me.btnExit.TabIndex = 1
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'txtFlightDate
        '
        Me.txtFlightDate.Location = New System.Drawing.Point(198, 26)
        Me.txtFlightDate.Name = "txtFlightDate"
        Me.txtFlightDate.Size = New System.Drawing.Size(133, 26)
        Me.txtFlightDate.TabIndex = 2
        '
        'lblFlightDate
        '
        Me.lblFlightDate.AutoSize = True
        Me.lblFlightDate.Location = New System.Drawing.Point(71, 29)
        Me.lblFlightDate.Name = "lblFlightDate"
        Me.lblFlightDate.Size = New System.Drawing.Size(91, 20)
        Me.lblFlightDate.TabIndex = 3
        Me.lblFlightDate.Text = "Flight Date:"
        '
        'txtFlightNumber
        '
        Me.txtFlightNumber.Location = New System.Drawing.Point(198, 89)
        Me.txtFlightNumber.Name = "txtFlightNumber"
        Me.txtFlightNumber.Size = New System.Drawing.Size(100, 26)
        Me.txtFlightNumber.TabIndex = 4
        '
        'lblflightnumber
        '
        Me.lblflightnumber.AutoSize = True
        Me.lblflightnumber.Location = New System.Drawing.Point(50, 92)
        Me.lblflightnumber.Name = "lblflightnumber"
        Me.lblflightnumber.Size = New System.Drawing.Size(112, 20)
        Me.lblflightnumber.TabIndex = 5
        Me.lblflightnumber.Text = "Flight Number:"
        '
        'lblTimeOfDeparture
        '
        Me.lblTimeOfDeparture.AutoSize = True
        Me.lblTimeOfDeparture.Location = New System.Drawing.Point(21, 154)
        Me.lblTimeOfDeparture.Name = "lblTimeOfDeparture"
        Me.lblTimeOfDeparture.Size = New System.Drawing.Size(141, 20)
        Me.lblTimeOfDeparture.TabIndex = 6
        Me.lblTimeOfDeparture.Text = "Time of Departure:"
        '
        'cboDepartureTimes
        '
        Me.cboDepartureTimes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDepartureTimes.FormattingEnabled = True
        Me.cboDepartureTimes.Items.AddRange(New Object() {"01:00:00", "02:00:00", "03:00:00", "04:00:00", "05:00:00", "06:00:00", "07:00:00", "08:00:00", "09:00:00", "10:00:00", "11:00:00", "12:00:00", "13:00:00", "14:00:00", "15:00:00", "16:00:00", "17:00:00", "18:00:00", "19:00:00", "20:00:00", "21:00:00", "22:00:00", "23:00:00"})
        Me.cboDepartureTimes.Location = New System.Drawing.Point(198, 154)
        Me.cboDepartureTimes.Name = "cboDepartureTimes"
        Me.cboDepartureTimes.Size = New System.Drawing.Size(121, 28)
        Me.cboDepartureTimes.TabIndex = 7
        '
        'lbllandingtime
        '
        Me.lbllandingtime.AutoSize = True
        Me.lbllandingtime.Location = New System.Drawing.Point(36, 222)
        Me.lbllandingtime.Name = "lbllandingtime"
        Me.lbllandingtime.Size = New System.Drawing.Size(126, 20)
        Me.lbllandingtime.TabIndex = 8
        Me.lbllandingtime.Text = "Time of Landing:"
        '
        'cboLandingTimes
        '
        Me.cboLandingTimes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboLandingTimes.FormattingEnabled = True
        Me.cboLandingTimes.Items.AddRange(New Object() {"01:00:00", "02:00:00", "03:00:00", "04:00:00", "05:00:00", "06:00:00", "07:00:00", "08:00:00", "09:00:00", "10:00:00", "11:00:00", "12:00:00", "13:00:00", "14:00:00", "15:00:00", "16:00:00", "17:00:00", "18:00:00", "19:00:00", "20:00:00", "21:00:00", "22:00:00", "23:00:00"})
        Me.cboLandingTimes.Location = New System.Drawing.Point(198, 219)
        Me.cboLandingTimes.Name = "cboLandingTimes"
        Me.cboLandingTimes.Size = New System.Drawing.Size(121, 28)
        Me.cboLandingTimes.TabIndex = 9
        '
        'lblToAirport
        '
        Me.lblToAirport.AutoSize = True
        Me.lblToAirport.Location = New System.Drawing.Point(80, 345)
        Me.lblToAirport.Name = "lblToAirport"
        Me.lblToAirport.Size = New System.Drawing.Size(82, 20)
        Me.lblToAirport.TabIndex = 10
        Me.lblToAirport.Text = "To Airport:"
        '
        'lblFromAirport
        '
        Me.lblFromAirport.AutoSize = True
        Me.lblFromAirport.Location = New System.Drawing.Point(61, 287)
        Me.lblFromAirport.Name = "lblFromAirport"
        Me.lblFromAirport.Size = New System.Drawing.Size(101, 20)
        Me.lblFromAirport.TabIndex = 11
        Me.lblFromAirport.Text = "From Airport:"
        '
        'cboFromAirport
        '
        Me.cboFromAirport.FormattingEnabled = True
        Me.cboFromAirport.Location = New System.Drawing.Point(198, 284)
        Me.cboFromAirport.Name = "cboFromAirport"
        Me.cboFromAirport.Size = New System.Drawing.Size(121, 28)
        Me.cboFromAirport.TabIndex = 12
        '
        'cboToAirport
        '
        Me.cboToAirport.FormattingEnabled = True
        Me.cboToAirport.Location = New System.Drawing.Point(198, 342)
        Me.cboToAirport.Name = "cboToAirport"
        Me.cboToAirport.Size = New System.Drawing.Size(121, 28)
        Me.cboToAirport.TabIndex = 13
        '
        'lblMiles
        '
        Me.lblMiles.AutoSize = True
        Me.lblMiles.Location = New System.Drawing.Point(70, 407)
        Me.lblMiles.Name = "lblMiles"
        Me.lblMiles.Size = New System.Drawing.Size(92, 20)
        Me.lblMiles.TabIndex = 14
        Me.lblMiles.Text = "Flight Miles:"
        '
        'txtFlightMiles
        '
        Me.txtFlightMiles.Location = New System.Drawing.Point(198, 404)
        Me.txtFlightMiles.Name = "txtFlightMiles"
        Me.txtFlightMiles.Size = New System.Drawing.Size(100, 26)
        Me.txtFlightMiles.TabIndex = 15
        '
        'lblPlaneID
        '
        Me.lblPlaneID.AutoSize = True
        Me.lblPlaneID.Location = New System.Drawing.Point(88, 474)
        Me.lblPlaneID.Name = "lblPlaneID"
        Me.lblPlaneID.Size = New System.Drawing.Size(74, 20)
        Me.lblPlaneID.TabIndex = 16
        Me.lblPlaneID.Text = "Plane ID:"
        '
        'cboPlanes
        '
        Me.cboPlanes.FormattingEnabled = True
        Me.cboPlanes.Location = New System.Drawing.Point(198, 474)
        Me.cboPlanes.Name = "cboPlanes"
        Me.cboPlanes.Size = New System.Drawing.Size(121, 28)
        Me.cboPlanes.TabIndex = 17
        '
        'frmAdminCreateFutureFlights
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(371, 742)
        Me.Controls.Add(Me.cboPlanes)
        Me.Controls.Add(Me.lblPlaneID)
        Me.Controls.Add(Me.txtFlightMiles)
        Me.Controls.Add(Me.lblMiles)
        Me.Controls.Add(Me.cboToAirport)
        Me.Controls.Add(Me.cboFromAirport)
        Me.Controls.Add(Me.lblFromAirport)
        Me.Controls.Add(Me.lblToAirport)
        Me.Controls.Add(Me.cboLandingTimes)
        Me.Controls.Add(Me.lbllandingtime)
        Me.Controls.Add(Me.cboDepartureTimes)
        Me.Controls.Add(Me.lblTimeOfDeparture)
        Me.Controls.Add(Me.lblflightnumber)
        Me.Controls.Add(Me.txtFlightNumber)
        Me.Controls.Add(Me.lblFlightDate)
        Me.Controls.Add(Me.txtFlightDate)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnAddFlight)
        Me.Name = "frmAdminCreateFutureFlights"
        Me.Text = "Create Future Flights"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnAddFlight As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents txtFlightDate As TextBox
    Friend WithEvents lblFlightDate As Label
    Friend WithEvents txtFlightNumber As TextBox
    Friend WithEvents lblflightnumber As Label
    Friend WithEvents lblTimeOfDeparture As Label
    Friend WithEvents cboDepartureTimes As ComboBox
    Friend WithEvents lbllandingtime As Label
    Friend WithEvents cboLandingTimes As ComboBox
    Friend WithEvents lblToAirport As Label
    Friend WithEvents lblFromAirport As Label
    Friend WithEvents cboFromAirport As ComboBox
    Friend WithEvents cboToAirport As ComboBox
    Friend WithEvents lblMiles As Label
    Friend WithEvents txtFlightMiles As TextBox
    Friend WithEvents lblPlaneID As Label
    Friend WithEvents cboPlanes As ComboBox
End Class
