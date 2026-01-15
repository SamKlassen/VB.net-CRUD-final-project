<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAttendantsPastFlights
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
        Me.btnExit = New System.Windows.Forms.Button()
        Me.lstPastFlights = New System.Windows.Forms.ListBox()
        Me.lblFlightMiles = New System.Windows.Forms.Label()
        Me.FlightMiles = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(180, 446)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(75, 29)
        Me.btnExit.TabIndex = 11
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'lstPastFlights
        '
        Me.lstPastFlights.FormattingEnabled = True
        Me.lstPastFlights.ItemHeight = 20
        Me.lstPastFlights.Location = New System.Drawing.Point(38, 51)
        Me.lstPastFlights.Name = "lstPastFlights"
        Me.lstPastFlights.Size = New System.Drawing.Size(408, 284)
        Me.lstPastFlights.TabIndex = 10
        '
        'lblFlightMiles
        '
        Me.lblFlightMiles.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblFlightMiles.Location = New System.Drawing.Point(180, 382)
        Me.lblFlightMiles.Name = "lblFlightMiles"
        Me.lblFlightMiles.Size = New System.Drawing.Size(100, 25)
        Me.lblFlightMiles.TabIndex = 9
        '
        'FlightMiles
        '
        Me.FlightMiles.AutoSize = True
        Me.FlightMiles.Location = New System.Drawing.Point(53, 383)
        Me.FlightMiles.Name = "FlightMiles"
        Me.FlightMiles.Size = New System.Drawing.Size(92, 20)
        Me.FlightMiles.TabIndex = 8
        Me.FlightMiles.Text = "Flight Miles:"
        '
        'frmAttendantsPastFlights
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(500, 533)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.lstPastFlights)
        Me.Controls.Add(Me.lblFlightMiles)
        Me.Controls.Add(Me.FlightMiles)
        Me.Name = "frmAttendantsPastFlights"
        Me.Text = "Attendant Past Flights"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnExit As Button
    Friend WithEvents lstPastFlights As ListBox
    Friend WithEvents lblFlightMiles As Label
    Friend WithEvents FlightMiles As Label
End Class
