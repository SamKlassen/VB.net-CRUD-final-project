<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCustomerLogin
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
        Me.btnNewPassenger = New System.Windows.Forms.Button()
        Me.btnCustomerLogin = New System.Windows.Forms.Button()
        Me.txtUserID = New System.Windows.Forms.TextBox()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.username = New System.Windows.Forms.Label()
        Me.password = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'btnNewPassenger
        '
        Me.btnNewPassenger.Location = New System.Drawing.Point(90, 191)
        Me.btnNewPassenger.Name = "btnNewPassenger"
        Me.btnNewPassenger.Size = New System.Drawing.Size(108, 54)
        Me.btnNewPassenger.TabIndex = 1
        Me.btnNewPassenger.Text = "New Customer"
        Me.btnNewPassenger.UseVisualStyleBackColor = True
        '
        'btnCustomerLogin
        '
        Me.btnCustomerLogin.Location = New System.Drawing.Point(312, 191)
        Me.btnCustomerLogin.Name = "btnCustomerLogin"
        Me.btnCustomerLogin.Size = New System.Drawing.Size(108, 54)
        Me.btnCustomerLogin.TabIndex = 2
        Me.btnCustomerLogin.Text = "Log In"
        Me.btnCustomerLogin.UseVisualStyleBackColor = True
        '
        'txtUserID
        '
        Me.txtUserID.Location = New System.Drawing.Point(212, 49)
        Me.txtUserID.Name = "txtUserID"
        Me.txtUserID.Size = New System.Drawing.Size(138, 26)
        Me.txtUserID.TabIndex = 3
        '
        'txtPassword
        '
        Me.txtPassword.Location = New System.Drawing.Point(212, 101)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Size = New System.Drawing.Size(138, 26)
        Me.txtPassword.TabIndex = 4
        '
        'username
        '
        Me.username.AutoSize = True
        Me.username.Location = New System.Drawing.Point(130, 55)
        Me.username.Name = "username"
        Me.username.Size = New System.Drawing.Size(68, 20)
        Me.username.TabIndex = 5
        Me.username.Text = "User ID:"
        '
        'password
        '
        Me.password.AutoSize = True
        Me.password.Location = New System.Drawing.Point(116, 106)
        Me.password.Name = "password"
        Me.password.Size = New System.Drawing.Size(82, 20)
        Me.password.TabIndex = 6
        Me.password.Text = "Password:"
        '
        'frmCustomerLogin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(523, 313)
        Me.Controls.Add(Me.password)
        Me.Controls.Add(Me.username)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.txtUserID)
        Me.Controls.Add(Me.btnCustomerLogin)
        Me.Controls.Add(Me.btnNewPassenger)
        Me.Name = "frmCustomerLogin"
        Me.Text = "Passenger Log In"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnNewPassenger As Button
    Friend WithEvents btnCustomerLogin As Button
    Friend WithEvents txtUserID As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents username As Label
    Friend WithEvents password As Label
End Class
