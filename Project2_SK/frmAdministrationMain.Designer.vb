<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAdministrationMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.btnFlyMe2TheMoonStats = New System.Windows.Forms.Button()
        Me.btnManagePilots = New System.Windows.Forms.Button()
        Me.btnManageAttendants = New System.Windows.Forms.Button()
        Me.btnCreateFutureFlights = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnFlyMe2TheMoonStats
        '
        Me.btnFlyMe2TheMoonStats.Location = New System.Drawing.Point(734, 34)
        Me.btnFlyMe2TheMoonStats.Name = "btnFlyMe2TheMoonStats"
        Me.btnFlyMe2TheMoonStats.Size = New System.Drawing.Size(168, 84)
        Me.btnFlyMe2TheMoonStats.TabIndex = 2
        Me.btnFlyMe2TheMoonStats.Text = "FlyMe2TheMoon Statistics"
        Me.btnFlyMe2TheMoonStats.UseVisualStyleBackColor = True
        '
        'btnManagePilots
        '
        Me.btnManagePilots.Location = New System.Drawing.Point(270, 34)
        Me.btnManagePilots.Name = "btnManagePilots"
        Me.btnManagePilots.Size = New System.Drawing.Size(168, 84)
        Me.btnManagePilots.TabIndex = 3
        Me.btnManagePilots.Text = "Manage Pilots"
        Me.btnManagePilots.UseVisualStyleBackColor = True
        '
        'btnManageAttendants
        '
        Me.btnManageAttendants.Location = New System.Drawing.Point(34, 34)
        Me.btnManageAttendants.Name = "btnManageAttendants"
        Me.btnManageAttendants.Size = New System.Drawing.Size(168, 84)
        Me.btnManageAttendants.TabIndex = 4
        Me.btnManageAttendants.Text = "Manage Attendants"
        Me.btnManageAttendants.UseVisualStyleBackColor = True
        '
        'btnCreateFutureFlights
        '
        Me.btnCreateFutureFlights.Location = New System.Drawing.Point(504, 34)
        Me.btnCreateFutureFlights.Name = "btnCreateFutureFlights"
        Me.btnCreateFutureFlights.Size = New System.Drawing.Size(168, 84)
        Me.btnCreateFutureFlights.TabIndex = 5
        Me.btnCreateFutureFlights.Text = "Create Future Flights"
        Me.btnCreateFutureFlights.UseVisualStyleBackColor = True
        '
        'frmAdministrationMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(944, 160)
        Me.Controls.Add(Me.btnCreateFutureFlights)
        Me.Controls.Add(Me.btnManageAttendants)
        Me.Controls.Add(Me.btnManagePilots)
        Me.Controls.Add(Me.btnFlyMe2TheMoonStats)
        Me.Name = "frmAdministrationMain"
        Me.Text = "Administration Main Menu"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnFlyMe2TheMoonStats As Button
    Friend WithEvents btnManagePilots As Button
    Friend WithEvents btnManageAttendants As Button
    Friend WithEvents btnCreateFutureFlights As Button
End Class
