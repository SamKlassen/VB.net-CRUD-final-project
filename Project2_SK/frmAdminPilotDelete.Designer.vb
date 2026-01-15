<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdminPilotDelete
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
        Me.cboPilots = New System.Windows.Forms.ComboBox()
        Me.lblPilotDelete = New System.Windows.Forms.Label()
        Me.btnDeletePilot = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'cboPilots
        '
        Me.cboPilots.FormattingEnabled = True
        Me.cboPilots.Location = New System.Drawing.Point(197, 54)
        Me.cboPilots.Name = "cboPilots"
        Me.cboPilots.Size = New System.Drawing.Size(175, 28)
        Me.cboPilots.TabIndex = 0
        '
        'lblPilotDelete
        '
        Me.lblPilotDelete.AutoSize = True
        Me.lblPilotDelete.Location = New System.Drawing.Point(33, 57)
        Me.lblPilotDelete.Name = "lblPilotDelete"
        Me.lblPilotDelete.Size = New System.Drawing.Size(116, 20)
        Me.lblPilotDelete.TabIndex = 1
        Me.lblPilotDelete.Text = "Pilot to Delete: "
        '
        'btnDeletePilot
        '
        Me.btnDeletePilot.Location = New System.Drawing.Point(151, 168)
        Me.btnDeletePilot.Name = "btnDeletePilot"
        Me.btnDeletePilot.Size = New System.Drawing.Size(125, 39)
        Me.btnDeletePilot.TabIndex = 2
        Me.btnDeletePilot.Text = "Delete Pilot"
        Me.btnDeletePilot.UseVisualStyleBackColor = True
        '
        'frmAdminPilotDelete
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(441, 252)
        Me.Controls.Add(Me.btnDeletePilot)
        Me.Controls.Add(Me.lblPilotDelete)
        Me.Controls.Add(Me.cboPilots)
        Me.Name = "frmAdminPilotDelete"
        Me.Text = "Admin Delete Pilot"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cboPilots As ComboBox
    Friend WithEvents lblPilotDelete As Label
    Friend WithEvents btnDeletePilot As Button
End Class
