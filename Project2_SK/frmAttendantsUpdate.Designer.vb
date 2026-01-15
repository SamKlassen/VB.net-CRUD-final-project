<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAttendantsUpdate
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
        Me.gbxAttendantInfo = New System.Windows.Forms.GroupBox()
        Me.txtDateOfTermination = New System.Windows.Forms.TextBox()
        Me.txtDateOfHire = New System.Windows.Forms.TextBox()
        Me.lblLastName = New System.Windows.Forms.Label()
        Me.txtFirstName = New System.Windows.Forms.TextBox()
        Me.txtLastName = New System.Windows.Forms.TextBox()
        Me.lblFirstName = New System.Windows.Forms.Label()
        Me.txtEmployeeID = New System.Windows.Forms.TextBox()
        Me.lblEmployeeID = New System.Windows.Forms.Label()
        Me.lbldtmOfHire = New System.Windows.Forms.Label()
        Me.lblDateOfTermination = New System.Windows.Forms.Label()
        Me.txtEmployeePassword = New System.Windows.Forms.TextBox()
        Me.txtEmployeeLoginID = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.gbxAttendantInfo.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnAddExit
        '
        Me.btnAddExit.Location = New System.Drawing.Point(406, 732)
        Me.btnAddExit.Name = "btnAddExit"
        Me.btnAddExit.Size = New System.Drawing.Size(111, 39)
        Me.btnAddExit.TabIndex = 41
        Me.btnAddExit.Text = "Exit"
        Me.btnAddExit.UseVisualStyleBackColor = True
        '
        'btnUpdateSubmit
        '
        Me.btnUpdateSubmit.Location = New System.Drawing.Point(149, 732)
        Me.btnUpdateSubmit.Name = "btnUpdateSubmit"
        Me.btnUpdateSubmit.Size = New System.Drawing.Size(111, 39)
        Me.btnUpdateSubmit.TabIndex = 40
        Me.btnUpdateSubmit.Text = "Update"
        Me.btnUpdateSubmit.UseVisualStyleBackColor = True
        '
        'gbxAttendantInfo
        '
        Me.gbxAttendantInfo.Controls.Add(Me.txtEmployeePassword)
        Me.gbxAttendantInfo.Controls.Add(Me.txtEmployeeLoginID)
        Me.gbxAttendantInfo.Controls.Add(Me.Label2)
        Me.gbxAttendantInfo.Controls.Add(Me.Label1)
        Me.gbxAttendantInfo.Controls.Add(Me.txtDateOfTermination)
        Me.gbxAttendantInfo.Controls.Add(Me.txtDateOfHire)
        Me.gbxAttendantInfo.Controls.Add(Me.lblLastName)
        Me.gbxAttendantInfo.Controls.Add(Me.txtFirstName)
        Me.gbxAttendantInfo.Controls.Add(Me.txtLastName)
        Me.gbxAttendantInfo.Controls.Add(Me.lblFirstName)
        Me.gbxAttendantInfo.Controls.Add(Me.txtEmployeeID)
        Me.gbxAttendantInfo.Controls.Add(Me.lblEmployeeID)
        Me.gbxAttendantInfo.Controls.Add(Me.lbldtmOfHire)
        Me.gbxAttendantInfo.Controls.Add(Me.lblDateOfTermination)
        Me.gbxAttendantInfo.Location = New System.Drawing.Point(62, 66)
        Me.gbxAttendantInfo.Name = "gbxAttendantInfo"
        Me.gbxAttendantInfo.Size = New System.Drawing.Size(597, 591)
        Me.gbxAttendantInfo.TabIndex = 42
        Me.gbxAttendantInfo.TabStop = False
        Me.gbxAttendantInfo.Text = "Attendant Info"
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
        'lbldtmOfHire
        '
        Me.lbldtmOfHire.AutoSize = True
        Me.lbldtmOfHire.Location = New System.Drawing.Point(86, 311)
        Me.lbldtmOfHire.Name = "lbldtmOfHire"
        Me.lbldtmOfHire.Size = New System.Drawing.Size(99, 20)
        Me.lbldtmOfHire.TabIndex = 24
        Me.lbldtmOfHire.Text = "Date of Hire:"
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
        Me.txtEmployeePassword.Location = New System.Drawing.Point(263, 531)
        Me.txtEmployeePassword.Name = "txtEmployeePassword"
        Me.txtEmployeePassword.Size = New System.Drawing.Size(194, 26)
        Me.txtEmployeePassword.TabIndex = 47
        '
        'txtEmployeeLoginID
        '
        Me.txtEmployeeLoginID.Location = New System.Drawing.Point(261, 455)
        Me.txtEmployeeLoginID.Name = "txtEmployeeLoginID"
        Me.txtEmployeeLoginID.Size = New System.Drawing.Size(196, 26)
        Me.txtEmployeeLoginID.TabIndex = 46
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(29, 534)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(156, 20)
        Me.Label2.TabIndex = 45
        Me.Label2.Text = "Employee Password:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(38, 461)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(147, 20)
        Me.Label1.TabIndex = 44
        Me.Label1.Text = "Employee Login ID:"
        '
        'frmAttendantsUpdate
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(725, 840)
        Me.Controls.Add(Me.btnAddExit)
        Me.Controls.Add(Me.btnUpdateSubmit)
        Me.Controls.Add(Me.gbxAttendantInfo)
        Me.Name = "frmAttendantsUpdate"
        Me.Text = "Update Attendant"
        Me.gbxAttendantInfo.ResumeLayout(False)
        Me.gbxAttendantInfo.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnAddExit As Button
    Friend WithEvents btnUpdateSubmit As Button
    Friend WithEvents gbxAttendantInfo As GroupBox
    Friend WithEvents txtDateOfTermination As TextBox
    Friend WithEvents txtDateOfHire As TextBox
    Friend WithEvents lblLastName As Label
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents lblFirstName As Label
    Friend WithEvents txtEmployeeID As TextBox
    Friend WithEvents lblEmployeeID As Label
    Friend WithEvents lbldtmOfHire As Label
    Friend WithEvents lblDateOfTermination As Label
    Friend WithEvents txtEmployeePassword As TextBox
    Friend WithEvents txtEmployeeLoginID As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
End Class
