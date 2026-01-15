<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUpdateCustomer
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
        Me.gbxPassengerInfo = New System.Windows.Forms.GroupBox()
        Me.lblLastName = New System.Windows.Forms.Label()
        Me.txtFirstName = New System.Windows.Forms.TextBox()
        Me.txtLastName = New System.Windows.Forms.TextBox()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.lblFirstName = New System.Windows.Forms.Label()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.txtPhoneNumber = New System.Windows.Forms.TextBox()
        Me.lblAddress = New System.Windows.Forms.Label()
        Me.lblPhone = New System.Windows.Forms.Label()
        Me.lblCity = New System.Windows.Forms.Label()
        Me.txtZip = New System.Windows.Forms.TextBox()
        Me.txtCity = New System.Windows.Forms.TextBox()
        Me.lblZip = New System.Windows.Forms.Label()
        Me.cboStates = New System.Windows.Forms.ComboBox()
        Me.lblState = New System.Windows.Forms.Label()
        Me.txtPassengerDoB = New System.Windows.Forms.TextBox()
        Me.DoB = New System.Windows.Forms.Label()
        Me.txtPassengerPassword = New System.Windows.Forms.TextBox()
        Me.txtPassengerLoginID = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.gbxPassengerInfo.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnAddExit
        '
        Me.btnAddExit.Location = New System.Drawing.Point(398, 994)
        Me.btnAddExit.Name = "btnAddExit"
        Me.btnAddExit.Size = New System.Drawing.Size(111, 39)
        Me.btnAddExit.TabIndex = 38
        Me.btnAddExit.Text = "Exit"
        Me.btnAddExit.UseVisualStyleBackColor = True
        '
        'btnUpdateSubmit
        '
        Me.btnUpdateSubmit.Location = New System.Drawing.Point(141, 994)
        Me.btnUpdateSubmit.Name = "btnUpdateSubmit"
        Me.btnUpdateSubmit.Size = New System.Drawing.Size(111, 39)
        Me.btnUpdateSubmit.TabIndex = 37
        Me.btnUpdateSubmit.Text = "Update"
        Me.btnUpdateSubmit.UseVisualStyleBackColor = True
        '
        'gbxPassengerInfo
        '
        Me.gbxPassengerInfo.Controls.Add(Me.txtPassengerDoB)
        Me.gbxPassengerInfo.Controls.Add(Me.DoB)
        Me.gbxPassengerInfo.Controls.Add(Me.txtPassengerPassword)
        Me.gbxPassengerInfo.Controls.Add(Me.txtPassengerLoginID)
        Me.gbxPassengerInfo.Controls.Add(Me.Label2)
        Me.gbxPassengerInfo.Controls.Add(Me.Label1)
        Me.gbxPassengerInfo.Controls.Add(Me.lblLastName)
        Me.gbxPassengerInfo.Controls.Add(Me.txtFirstName)
        Me.gbxPassengerInfo.Controls.Add(Me.txtLastName)
        Me.gbxPassengerInfo.Controls.Add(Me.txtEmail)
        Me.gbxPassengerInfo.Controls.Add(Me.lblFirstName)
        Me.gbxPassengerInfo.Controls.Add(Me.lblEmail)
        Me.gbxPassengerInfo.Controls.Add(Me.txtAddress)
        Me.gbxPassengerInfo.Controls.Add(Me.txtPhoneNumber)
        Me.gbxPassengerInfo.Controls.Add(Me.lblAddress)
        Me.gbxPassengerInfo.Controls.Add(Me.lblPhone)
        Me.gbxPassengerInfo.Controls.Add(Me.lblCity)
        Me.gbxPassengerInfo.Controls.Add(Me.txtZip)
        Me.gbxPassengerInfo.Controls.Add(Me.txtCity)
        Me.gbxPassengerInfo.Controls.Add(Me.lblZip)
        Me.gbxPassengerInfo.Controls.Add(Me.cboStates)
        Me.gbxPassengerInfo.Controls.Add(Me.lblState)
        Me.gbxPassengerInfo.Location = New System.Drawing.Point(54, 55)
        Me.gbxPassengerInfo.Name = "gbxPassengerInfo"
        Me.gbxPassengerInfo.Size = New System.Drawing.Size(557, 911)
        Me.gbxPassengerInfo.TabIndex = 39
        Me.gbxPassengerInfo.TabStop = False
        Me.gbxPassengerInfo.Text = "Passenger Info"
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
        'txtEmail
        '
        Me.txtEmail.Location = New System.Drawing.Point(261, 626)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(194, 26)
        Me.txtEmail.TabIndex = 33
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
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Location = New System.Drawing.Point(144, 626)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(52, 20)
        Me.lblEmail.TabIndex = 32
        Me.lblEmail.Text = "Email:"
        '
        'txtAddress
        '
        Me.txtAddress.Location = New System.Drawing.Point(261, 225)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(194, 26)
        Me.txtAddress.TabIndex = 22
        '
        'txtPhoneNumber
        '
        Me.txtPhoneNumber.Location = New System.Drawing.Point(261, 546)
        Me.txtPhoneNumber.Name = "txtPhoneNumber"
        Me.txtPhoneNumber.Size = New System.Drawing.Size(124, 26)
        Me.txtPhoneNumber.TabIndex = 31
        '
        'lblAddress
        '
        Me.lblAddress.AutoSize = True
        Me.lblAddress.Location = New System.Drawing.Point(126, 225)
        Me.lblAddress.Name = "lblAddress"
        Me.lblAddress.Size = New System.Drawing.Size(72, 20)
        Me.lblAddress.TabIndex = 23
        Me.lblAddress.Text = "Address:"
        '
        'lblPhone
        '
        Me.lblPhone.AutoSize = True
        Me.lblPhone.Location = New System.Drawing.Point(79, 546)
        Me.lblPhone.Name = "lblPhone"
        Me.lblPhone.Size = New System.Drawing.Size(119, 20)
        Me.lblPhone.TabIndex = 30
        Me.lblPhone.Text = "Phone Number:"
        '
        'lblCity
        '
        Me.lblCity.AutoSize = True
        Me.lblCity.Location = New System.Drawing.Point(157, 305)
        Me.lblCity.Name = "lblCity"
        Me.lblCity.Size = New System.Drawing.Size(39, 20)
        Me.lblCity.TabIndex = 24
        Me.lblCity.Text = "City:"
        '
        'txtZip
        '
        Me.txtZip.Location = New System.Drawing.Point(261, 467)
        Me.txtZip.Name = "txtZip"
        Me.txtZip.Size = New System.Drawing.Size(124, 26)
        Me.txtZip.TabIndex = 29
        '
        'txtCity
        '
        Me.txtCity.Location = New System.Drawing.Point(259, 305)
        Me.txtCity.Name = "txtCity"
        Me.txtCity.Size = New System.Drawing.Size(174, 26)
        Me.txtCity.TabIndex = 25
        '
        'lblZip
        '
        Me.lblZip.AutoSize = True
        Me.lblZip.Location = New System.Drawing.Point(119, 467)
        Me.lblZip.Name = "lblZip"
        Me.lblZip.Size = New System.Drawing.Size(77, 20)
        Me.lblZip.TabIndex = 28
        Me.lblZip.Text = "Zip Code:"
        '
        'cboStates
        '
        Me.cboStates.FormattingEnabled = True
        Me.cboStates.Location = New System.Drawing.Point(259, 379)
        Me.cboStates.Name = "cboStates"
        Me.cboStates.Size = New System.Drawing.Size(174, 28)
        Me.cboStates.TabIndex = 26
        '
        'lblState
        '
        Me.lblState.AutoSize = True
        Me.lblState.Location = New System.Drawing.Point(146, 386)
        Me.lblState.Name = "lblState"
        Me.lblState.Size = New System.Drawing.Size(52, 20)
        Me.lblState.TabIndex = 27
        Me.lblState.Text = "State:"
        '
        'txtPassengerDoB
        '
        Me.txtPassengerDoB.Location = New System.Drawing.Point(261, 705)
        Me.txtPassengerDoB.Name = "txtPassengerDoB"
        Me.txtPassengerDoB.Size = New System.Drawing.Size(196, 26)
        Me.txtPassengerDoB.TabIndex = 47
        '
        'DoB
        '
        Me.DoB.AutoSize = True
        Me.DoB.Location = New System.Drawing.Point(92, 705)
        Me.DoB.Name = "DoB"
        Me.DoB.Size = New System.Drawing.Size(106, 20)
        Me.DoB.TabIndex = 46
        Me.DoB.Text = "Date Of Birth:"
        '
        'txtPassengerPassword
        '
        Me.txtPassengerPassword.Location = New System.Drawing.Point(263, 847)
        Me.txtPassengerPassword.Name = "txtPassengerPassword"
        Me.txtPassengerPassword.Size = New System.Drawing.Size(194, 26)
        Me.txtPassengerPassword.TabIndex = 45
        '
        'txtPassengerLoginID
        '
        Me.txtPassengerLoginID.Location = New System.Drawing.Point(261, 771)
        Me.txtPassengerLoginID.Name = "txtPassengerLoginID"
        Me.txtPassengerLoginID.Size = New System.Drawing.Size(196, 26)
        Me.txtPassengerLoginID.TabIndex = 44
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(38, 847)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(162, 20)
        Me.Label2.TabIndex = 43
        Me.Label2.Text = "Passenger Password:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(47, 771)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(153, 20)
        Me.Label1.TabIndex = 42
        Me.Label1.Text = "Passenger Login ID:"
        '
        'frmUpdateCustomer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(674, 1064)
        Me.Controls.Add(Me.btnAddExit)
        Me.Controls.Add(Me.btnUpdateSubmit)
        Me.Controls.Add(Me.gbxPassengerInfo)
        Me.Name = "frmUpdateCustomer"
        Me.Text = "Update Customer"
        Me.gbxPassengerInfo.ResumeLayout(False)
        Me.gbxPassengerInfo.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnAddExit As Button
    Friend WithEvents btnUpdateSubmit As Button
    Friend WithEvents gbxPassengerInfo As GroupBox
    Friend WithEvents lblLastName As Label
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lblFirstName As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtPhoneNumber As TextBox
    Friend WithEvents lblAddress As Label
    Friend WithEvents lblPhone As Label
    Friend WithEvents lblCity As Label
    Friend WithEvents txtZip As TextBox
    Friend WithEvents txtCity As TextBox
    Friend WithEvents lblZip As Label
    Friend WithEvents cboStates As ComboBox
    Friend WithEvents lblState As Label
    Friend WithEvents txtPassengerDoB As TextBox
    Friend WithEvents DoB As Label
    Friend WithEvents txtPassengerPassword As TextBox
    Friend WithEvents txtPassengerLoginID As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
End Class
