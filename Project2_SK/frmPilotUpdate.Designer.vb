<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPilotUpdate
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
        Me.btnAddExit = New System.Windows.Forms.Button()
        Me.btnUpdateSubmit = New System.Windows.Forms.Button()
        Me.gbxPilotInfo = New System.Windows.Forms.GroupBox()
        Me.txtDateOfLicense = New System.Windows.Forms.TextBox()
        Me.txtDateOfTermination = New System.Windows.Forms.TextBox()
        Me.txtDateOfHire = New System.Windows.Forms.TextBox()
        Me.cboPilotRoles = New System.Windows.Forms.ComboBox()
        Me.lblLastName = New System.Windows.Forms.Label()
        Me.txtFirstName = New System.Windows.Forms.TextBox()
        Me.txtLastName = New System.Windows.Forms.TextBox()
        Me.lblFirstName = New System.Windows.Forms.Label()
        Me.txtEmployeeID = New System.Windows.Forms.TextBox()
        Me.lblEmployeeID = New System.Windows.Forms.Label()
        Me.lblPilotRole = New System.Windows.Forms.Label()
        Me.lbldtmOfHire = New System.Windows.Forms.Label()
        Me.lblDateofLicense = New System.Windows.Forms.Label()
        Me.lblDateOfTermination = New System.Windows.Forms.Label()
        Me.txtEmployeePassword = New System.Windows.Forms.TextBox()
        Me.txtEmployeeLoginID = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.gbxPilotInfo.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnAddExit
        '
        Me.btnAddExit.Location = New System.Drawing.Point(380, 891)
        Me.btnAddExit.Name = "btnAddExit"
        Me.btnAddExit.Size = New System.Drawing.Size(111, 39)
        Me.btnAddExit.TabIndex = 38
        Me.btnAddExit.Text = "Exit"
        Me.btnAddExit.UseVisualStyleBackColor = True
        '
        'btnUpdateSubmit
        '
        Me.btnUpdateSubmit.Location = New System.Drawing.Point(123, 891)
        Me.btnUpdateSubmit.Name = "btnUpdateSubmit"
        Me.btnUpdateSubmit.Size = New System.Drawing.Size(111, 39)
        Me.btnUpdateSubmit.TabIndex = 37
        Me.btnUpdateSubmit.Text = "Update"
        Me.btnUpdateSubmit.UseVisualStyleBackColor = True
        '
        'gbxPilotInfo
        '
        Me.gbxPilotInfo.Controls.Add(Me.txtEmployeePassword)
        Me.gbxPilotInfo.Controls.Add(Me.txtEmployeeLoginID)
        Me.gbxPilotInfo.Controls.Add(Me.Label2)
        Me.gbxPilotInfo.Controls.Add(Me.Label1)
        Me.gbxPilotInfo.Controls.Add(Me.txtDateOfLicense)
        Me.gbxPilotInfo.Controls.Add(Me.txtDateOfTermination)
        Me.gbxPilotInfo.Controls.Add(Me.txtDateOfHire)
        Me.gbxPilotInfo.Controls.Add(Me.cboPilotRoles)
        Me.gbxPilotInfo.Controls.Add(Me.lblLastName)
        Me.gbxPilotInfo.Controls.Add(Me.txtFirstName)
        Me.gbxPilotInfo.Controls.Add(Me.txtLastName)
        Me.gbxPilotInfo.Controls.Add(Me.lblFirstName)
        Me.gbxPilotInfo.Controls.Add(Me.txtEmployeeID)
        Me.gbxPilotInfo.Controls.Add(Me.lblEmployeeID)
        Me.gbxPilotInfo.Controls.Add(Me.lblPilotRole)
        Me.gbxPilotInfo.Controls.Add(Me.lbldtmOfHire)
        Me.gbxPilotInfo.Controls.Add(Me.lblDateofLicense)
        Me.gbxPilotInfo.Controls.Add(Me.lblDateOfTermination)
        Me.gbxPilotInfo.Location = New System.Drawing.Point(36, 36)
        Me.gbxPilotInfo.Name = "gbxPilotInfo"
        Me.gbxPilotInfo.Size = New System.Drawing.Size(597, 779)
        Me.gbxPilotInfo.TabIndex = 39
        Me.gbxPilotInfo.TabStop = False
        Me.gbxPilotInfo.Text = "Pilot Info"
        '
        'txtDateOfLicense
        '
        Me.txtDateOfLicense.Location = New System.Drawing.Point(261, 457)
        Me.txtDateOfLicense.Name = "txtDateOfLicense"
        Me.txtDateOfLicense.Size = New System.Drawing.Size(192, 26)
        Me.txtDateOfLicense.TabIndex = 38
        '
        'txtDateOfTermination
        '
        Me.txtDateOfTermination.Location = New System.Drawing.Point(259, 382)
        Me.txtDateOfTermination.Name = "txtDateOfTermination"
        Me.txtDateOfTermination.Size = New System.Drawing.Size(194, 26)
        Me.txtDateOfTermination.TabIndex = 37
        '
        'txtDateOfHire
        '
        Me.txtDateOfHire.Location = New System.Drawing.Point(259, 311)
        Me.txtDateOfHire.Name = "txtDateOfHire"
        Me.txtDateOfHire.Size = New System.Drawing.Size(196, 26)
        Me.txtDateOfHire.TabIndex = 36
        '
        'cboPilotRoles
        '
        Me.cboPilotRoles.FormattingEnabled = True
        Me.cboPilotRoles.Location = New System.Drawing.Point(259, 537)
        Me.cboPilotRoles.Name = "cboPilotRoles"
        Me.cboPilotRoles.Size = New System.Drawing.Size(174, 28)
        Me.cboPilotRoles.TabIndex = 35
        '
        'lblLastName
        '
        Me.lblLastName.AutoSize = True
        Me.lblLastName.Location = New System.Drawing.Point(108, 145)
        Me.lblLastName.Name = "lblLastName"
        Me.lblLastName.Size = New System.Drawing.Size(90, 20)
        Me.lblLastName.TabIndex = 21
        Me.lblLastName.Text = "Last Name:"
        '
        'txtFirstName
        '
        Me.txtFirstName.Location = New System.Drawing.Point(261, 63)
        Me.txtFirstName.Name = "txtFirstName"
        Me.txtFirstName.Size = New System.Drawing.Size(144, 26)
        Me.txtFirstName.TabIndex = 18
        '
        'txtLastName
        '
        Me.txtLastName.Location = New System.Drawing.Point(261, 145)
        Me.txtLastName.Name = "txtLastName"
        Me.txtLastName.Size = New System.Drawing.Size(144, 26)
        Me.txtLastName.TabIndex = 19
        '
        'lblFirstName
        '
        Me.lblFirstName.AutoSize = True
        Me.lblFirstName.Location = New System.Drawing.Point(108, 63)
        Me.lblFirstName.Name = "lblFirstName"
        Me.lblFirstName.Size = New System.Drawing.Size(90, 20)
        Me.lblFirstName.TabIndex = 20
        Me.lblFirstName.Text = "First Name:"
        '
        'txtEmployeeID
        '
        Me.txtEmployeeID.Location = New System.Drawing.Point(261, 225)
        Me.txtEmployeeID.Name = "txtEmployeeID"
        Me.txtEmployeeID.Size = New System.Drawing.Size(194, 26)
        Me.txtEmployeeID.TabIndex = 22
        '
        'lblEmployeeID
        '
        Me.lblEmployeeID.AutoSize = True
        Me.lblEmployeeID.Location = New System.Drawing.Point(81, 228)
        Me.lblEmployeeID.Name = "lblEmployeeID"
        Me.lblEmployeeID.Size = New System.Drawing.Size(104, 20)
        Me.lblEmployeeID.TabIndex = 23
        Me.lblEmployeeID.Text = "Employee ID:"
        '
        'lblPilotRole
        '
        Me.lblPilotRole.AutoSize = True
        Me.lblPilotRole.Location = New System.Drawing.Point(103, 546)
        Me.lblPilotRole.Name = "lblPilotRole"
        Me.lblPilotRole.Size = New System.Drawing.Size(82, 20)
        Me.lblPilotRole.TabIndex = 30
        Me.lblPilotRole.Text = "PIlot Role:"
        '
        'lbldtmOfHire
        '
        Me.lbldtmOfHire.AutoSize = True
        Me.lbldtmOfHire.Location = New System.Drawing.Point(86, 311)
        Me.lbldtmOfHire.Name = "lbldtmOfHire"
        Me.lbldtmOfHire.Size = New System.Drawing.Size(99, 20)
        Me.lbldtmOfHire.TabIndex = 24
        Me.lbldtmOfHire.Text = "Date of Hire:"
        '
        'lblDateofLicense
        '
        Me.lblDateofLicense.AutoSize = True
        Me.lblDateofLicense.Location = New System.Drawing.Point(60, 457)
        Me.lblDateofLicense.Name = "lblDateofLicense"
        Me.lblDateofLicense.Size = New System.Drawing.Size(125, 20)
        Me.lblDateofLicense.TabIndex = 28
        Me.lblDateofLicense.Text = "Date of License:"
        '
        'lblDateOfTermination
        '
        Me.lblDateOfTermination.AutoSize = True
        Me.lblDateOfTermination.Location = New System.Drawing.Point(32, 382)
        Me.lblDateOfTermination.Name = "lblDateOfTermination"
        Me.lblDateOfTermination.Size = New System.Drawing.Size(153, 20)
        Me.lblDateOfTermination.TabIndex = 27
        Me.lblDateOfTermination.Text = "Date of Termination:"
        '
        'txtEmployeePassword
        '
        Me.txtEmployeePassword.Location = New System.Drawing.Point(261, 693)
        Me.txtEmployeePassword.Name = "txtEmployeePassword"
        Me.txtEmployeePassword.Size = New System.Drawing.Size(194, 26)
        Me.txtEmployeePassword.TabIndex = 47
        '
        'txtEmployeeLoginID
        '
        Me.txtEmployeeLoginID.Location = New System.Drawing.Point(259, 617)
        Me.txtEmployeeLoginID.Name = "txtEmployeeLoginID"
        Me.txtEmployeeLoginID.Size = New System.Drawing.Size(196, 26)
        Me.txtEmployeeLoginID.TabIndex = 46
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(27, 696)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(156, 20)
        Me.Label2.TabIndex = 45
        Me.Label2.Text = "Employee Password:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(36, 623)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(147, 20)
        Me.Label1.TabIndex = 44
        Me.Label1.Text = "Employee Login ID:"
        '
        'frmPilotUpdate
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(669, 1027)
        Me.Controls.Add(Me.btnAddExit)
        Me.Controls.Add(Me.btnUpdateSubmit)
        Me.Controls.Add(Me.gbxPilotInfo)
        Me.Name = "frmPilotUpdate"
        Me.Text = "Update Pilot Profile"
        Me.gbxPilotInfo.ResumeLayout(False)
        Me.gbxPilotInfo.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnAddExit As Button
    Friend WithEvents btnUpdateSubmit As Button
    Friend WithEvents gbxPilotInfo As GroupBox
    Friend WithEvents lblLastName As Label
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents lblFirstName As Label
    Friend WithEvents txtEmployeeID As TextBox
    Friend WithEvents lblEmployeeID As Label
    Friend WithEvents lblPilotRole As Label
    Friend WithEvents lbldtmOfHire As Label
    Friend WithEvents lblDateofLicense As Label
    Friend WithEvents lblDateOfTermination As Label
    Friend WithEvents cboPilotRoles As ComboBox
    Friend WithEvents txtDateOfLicense As TextBox
    Friend WithEvents txtDateOfTermination As TextBox
    Friend WithEvents txtDateOfHire As TextBox
    Friend WithEvents txtEmployeePassword As TextBox
    Friend WithEvents txtEmployeeLoginID As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
End Class
