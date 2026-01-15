<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAddCustomer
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
        Me.btnSubmit = New System.Windows.Forms.Button()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.txtPhoneNumber = New System.Windows.Forms.TextBox()
        Me.lblPhone = New System.Windows.Forms.Label()
        Me.txtZip = New System.Windows.Forms.TextBox()
        Me.lblZip = New System.Windows.Forms.Label()
        Me.lblState = New System.Windows.Forms.Label()
        Me.cboStates = New System.Windows.Forms.ComboBox()
        Me.txtCity = New System.Windows.Forms.TextBox()
        Me.lblCity = New System.Windows.Forms.Label()
        Me.lblAddress = New System.Windows.Forms.Label()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.lblLastName = New System.Windows.Forms.Label()
        Me.lblFirstName = New System.Windows.Forms.Label()
        Me.txtLastName = New System.Windows.Forms.TextBox()
        Me.txtFirstName = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtPassengerLoginID = New System.Windows.Forms.TextBox()
        Me.txtPassengerPassword = New System.Windows.Forms.TextBox()
        Me.DoB = New System.Windows.Forms.Label()
        Me.txtPassengerDoB = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'btnAddExit
        '
        Me.btnAddExit.Location = New System.Drawing.Point(308, 904)
        Me.btnAddExit.Name = "btnAddExit"
        Me.btnAddExit.Size = New System.Drawing.Size(111, 39)
        Me.btnAddExit.TabIndex = 35
        Me.btnAddExit.Text = "Exit"
        Me.btnAddExit.UseVisualStyleBackColor = True
        '
        'btnSubmit
        '
        Me.btnSubmit.Location = New System.Drawing.Point(51, 904)
        Me.btnSubmit.Name = "btnSubmit"
        Me.btnSubmit.Size = New System.Drawing.Size(111, 39)
        Me.btnSubmit.TabIndex = 34
        Me.btnSubmit.Text = "Submit"
        Me.btnSubmit.UseVisualStyleBackColor = True
        '
        'txtEmail
        '
        Me.txtEmail.Location = New System.Drawing.Point(259, 605)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(194, 26)
        Me.txtEmail.TabIndex = 33
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Location = New System.Drawing.Point(142, 605)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(52, 20)
        Me.lblEmail.TabIndex = 32
        Me.lblEmail.Text = "Email:"
        '
        'txtPhoneNumber
        '
        Me.txtPhoneNumber.Location = New System.Drawing.Point(259, 525)
        Me.txtPhoneNumber.Name = "txtPhoneNumber"
        Me.txtPhoneNumber.Size = New System.Drawing.Size(124, 26)
        Me.txtPhoneNumber.TabIndex = 31
        '
        'lblPhone
        '
        Me.lblPhone.AutoSize = True
        Me.lblPhone.Location = New System.Drawing.Point(77, 525)
        Me.lblPhone.Name = "lblPhone"
        Me.lblPhone.Size = New System.Drawing.Size(119, 20)
        Me.lblPhone.TabIndex = 30
        Me.lblPhone.Text = "Phone Number:"
        '
        'txtZip
        '
        Me.txtZip.Location = New System.Drawing.Point(259, 446)
        Me.txtZip.Name = "txtZip"
        Me.txtZip.Size = New System.Drawing.Size(124, 26)
        Me.txtZip.TabIndex = 29
        '
        'lblZip
        '
        Me.lblZip.AutoSize = True
        Me.lblZip.Location = New System.Drawing.Point(117, 446)
        Me.lblZip.Name = "lblZip"
        Me.lblZip.Size = New System.Drawing.Size(77, 20)
        Me.lblZip.TabIndex = 28
        Me.lblZip.Text = "Zip Code:"
        '
        'lblState
        '
        Me.lblState.AutoSize = True
        Me.lblState.Location = New System.Drawing.Point(144, 365)
        Me.lblState.Name = "lblState"
        Me.lblState.Size = New System.Drawing.Size(52, 20)
        Me.lblState.TabIndex = 27
        Me.lblState.Text = "State:"
        '
        'cboStates
        '
        Me.cboStates.FormattingEnabled = True
        Me.cboStates.Location = New System.Drawing.Point(257, 358)
        Me.cboStates.Name = "cboStates"
        Me.cboStates.Size = New System.Drawing.Size(174, 28)
        Me.cboStates.TabIndex = 26
        '
        'txtCity
        '
        Me.txtCity.Location = New System.Drawing.Point(257, 284)
        Me.txtCity.Name = "txtCity"
        Me.txtCity.Size = New System.Drawing.Size(174, 26)
        Me.txtCity.TabIndex = 25
        '
        'lblCity
        '
        Me.lblCity.AutoSize = True
        Me.lblCity.Location = New System.Drawing.Point(155, 284)
        Me.lblCity.Name = "lblCity"
        Me.lblCity.Size = New System.Drawing.Size(39, 20)
        Me.lblCity.TabIndex = 24
        Me.lblCity.Text = "City:"
        '
        'lblAddress
        '
        Me.lblAddress.AutoSize = True
        Me.lblAddress.Location = New System.Drawing.Point(124, 204)
        Me.lblAddress.Name = "lblAddress"
        Me.lblAddress.Size = New System.Drawing.Size(72, 20)
        Me.lblAddress.TabIndex = 23
        Me.lblAddress.Text = "Address:"
        '
        'txtAddress
        '
        Me.txtAddress.Location = New System.Drawing.Point(259, 204)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(194, 26)
        Me.txtAddress.TabIndex = 22
        '
        'lblLastName
        '
        Me.lblLastName.AutoSize = True
        Me.lblLastName.Location = New System.Drawing.Point(106, 124)
        Me.lblLastName.Name = "lblLastName"
        Me.lblLastName.Size = New System.Drawing.Size(90, 20)
        Me.lblLastName.TabIndex = 21
        Me.lblLastName.Text = "Last Name:"
        '
        'lblFirstName
        '
        Me.lblFirstName.AutoSize = True
        Me.lblFirstName.Location = New System.Drawing.Point(106, 42)
        Me.lblFirstName.Name = "lblFirstName"
        Me.lblFirstName.Size = New System.Drawing.Size(90, 20)
        Me.lblFirstName.TabIndex = 20
        Me.lblFirstName.Text = "First Name:"
        '
        'txtLastName
        '
        Me.txtLastName.Location = New System.Drawing.Point(259, 124)
        Me.txtLastName.Name = "txtLastName"
        Me.txtLastName.Size = New System.Drawing.Size(144, 26)
        Me.txtLastName.TabIndex = 19
        '
        'txtFirstName
        '
        Me.txtFirstName.Location = New System.Drawing.Point(259, 42)
        Me.txtFirstName.Name = "txtFirstName"
        Me.txtFirstName.Size = New System.Drawing.Size(144, 26)
        Me.txtFirstName.TabIndex = 18
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(43, 743)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(153, 20)
        Me.Label1.TabIndex = 36
        Me.Label1.Text = "Passenger Login ID:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(34, 819)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(162, 20)
        Me.Label2.TabIndex = 37
        Me.Label2.Text = "Passenger Password:"
        '
        'txtPassengerLoginID
        '
        Me.txtPassengerLoginID.Location = New System.Drawing.Point(257, 743)
        Me.txtPassengerLoginID.Name = "txtPassengerLoginID"
        Me.txtPassengerLoginID.Size = New System.Drawing.Size(196, 26)
        Me.txtPassengerLoginID.TabIndex = 38
        '
        'txtPassengerPassword
        '
        Me.txtPassengerPassword.Location = New System.Drawing.Point(259, 819)
        Me.txtPassengerPassword.Name = "txtPassengerPassword"
        Me.txtPassengerPassword.Size = New System.Drawing.Size(194, 26)
        Me.txtPassengerPassword.TabIndex = 39
        '
        'DoB
        '
        Me.DoB.AutoSize = True
        Me.DoB.Location = New System.Drawing.Point(88, 677)
        Me.DoB.Name = "DoB"
        Me.DoB.Size = New System.Drawing.Size(106, 20)
        Me.DoB.TabIndex = 40
        Me.DoB.Text = "Date Of Birth:"
        '
        'txtPassengerDoB
        '
        Me.txtPassengerDoB.Location = New System.Drawing.Point(257, 677)
        Me.txtPassengerDoB.Name = "txtPassengerDoB"
        Me.txtPassengerDoB.Size = New System.Drawing.Size(196, 26)
        Me.txtPassengerDoB.TabIndex = 41
        '
        'frmAddCustomer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(515, 986)
        Me.Controls.Add(Me.txtPassengerDoB)
        Me.Controls.Add(Me.DoB)
        Me.Controls.Add(Me.txtPassengerPassword)
        Me.Controls.Add(Me.txtPassengerLoginID)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnAddExit)
        Me.Controls.Add(Me.btnSubmit)
        Me.Controls.Add(Me.txtEmail)
        Me.Controls.Add(Me.lblEmail)
        Me.Controls.Add(Me.txtPhoneNumber)
        Me.Controls.Add(Me.lblPhone)
        Me.Controls.Add(Me.txtZip)
        Me.Controls.Add(Me.lblZip)
        Me.Controls.Add(Me.lblState)
        Me.Controls.Add(Me.cboStates)
        Me.Controls.Add(Me.txtCity)
        Me.Controls.Add(Me.lblCity)
        Me.Controls.Add(Me.lblAddress)
        Me.Controls.Add(Me.txtAddress)
        Me.Controls.Add(Me.lblLastName)
        Me.Controls.Add(Me.lblFirstName)
        Me.Controls.Add(Me.txtLastName)
        Me.Controls.Add(Me.txtFirstName)
        Me.Name = "frmAddCustomer"
        Me.Text = "Add Customer"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnAddExit As Button
    Friend WithEvents btnSubmit As Button
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtPhoneNumber As TextBox
    Friend WithEvents lblPhone As Label
    Friend WithEvents txtZip As TextBox
    Friend WithEvents lblZip As Label
    Friend WithEvents lblState As Label
    Friend WithEvents cboStates As ComboBox
    Friend WithEvents txtCity As TextBox
    Friend WithEvents lblCity As Label
    Friend WithEvents lblAddress As Label
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents lblLastName As Label
    Friend WithEvents lblFirstName As Label
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtPassengerLoginID As TextBox
    Friend WithEvents txtPassengerPassword As TextBox
    Friend WithEvents DoB As Label
    Friend WithEvents txtPassengerDoB As TextBox
End Class
