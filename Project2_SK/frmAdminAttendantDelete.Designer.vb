<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdminAttendantDelete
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
        Me.btnDeleteAttendant = New System.Windows.Forms.Button()
        Me.lblAttendantDelete = New System.Windows.Forms.Label()
        Me.cboAttendants = New System.Windows.Forms.ComboBox()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnDeleteAttendant
        '
        Me.btnDeleteAttendant.Location = New System.Drawing.Point(70, 123)
        Me.btnDeleteAttendant.Name = "btnDeleteAttendant"
        Me.btnDeleteAttendant.Size = New System.Drawing.Size(125, 31)
        Me.btnDeleteAttendant.TabIndex = 5
        Me.btnDeleteAttendant.Text = "Delete Attendant"
        Me.btnDeleteAttendant.UseVisualStyleBackColor = True
        '
        'lblAttendantDelete
        '
        Me.lblAttendantDelete.AutoSize = True
        Me.lblAttendantDelete.Location = New System.Drawing.Point(38, 40)
        Me.lblAttendantDelete.Name = "lblAttendantDelete"
        Me.lblAttendantDelete.Size = New System.Drawing.Size(157, 20)
        Me.lblAttendantDelete.TabIndex = 4
        Me.lblAttendantDelete.Text = "Attendant to Delete: "
        '
        'cboAttendants
        '
        Me.cboAttendants.FormattingEnabled = True
        Me.cboAttendants.Location = New System.Drawing.Point(202, 37)
        Me.cboAttendants.Name = "cboAttendants"
        Me.cboAttendants.Size = New System.Drawing.Size(175, 28)
        Me.cboAttendants.TabIndex = 3
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(238, 123)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(125, 31)
        Me.btnExit.TabIndex = 6
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'frmAdminAttendantDelete
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(441, 203)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnDeleteAttendant)
        Me.Controls.Add(Me.lblAttendantDelete)
        Me.Controls.Add(Me.cboAttendants)
        Me.Name = "frmAdminAttendantDelete"
        Me.Text = "Admin Delete Attendant"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnDeleteAttendant As Button
    Friend WithEvents lblAttendantDelete As Label
    Friend WithEvents cboAttendants As ComboBox
    Friend WithEvents btnExit As Button
End Class
