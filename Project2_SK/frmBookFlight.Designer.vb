<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBookFlight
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
        Me.cboFutureFlights = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cboSeatChoice = New System.Windows.Forms.ComboBox()
        Me.btnBook = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.gbxFlightCosts = New System.Windows.Forms.GroupBox()
        Me.lblDesignatedCost = New System.Windows.Forms.Label()
        Me.lblReservedCost = New System.Windows.Forms.Label()
        Me.RadDesignatedSeat = New System.Windows.Forms.RadioButton()
        Me.RadReservedSeat = New System.Windows.Forms.RadioButton()
        Me.gbxFlightCosts.SuspendLayout()
        Me.SuspendLayout()
        '
        'cboFutureFlights
        '
        Me.cboFutureFlights.FormattingEnabled = True
        Me.cboFutureFlights.Location = New System.Drawing.Point(65, 58)
        Me.cboFutureFlights.Name = "cboFutureFlights"
        Me.cboFutureFlights.Size = New System.Drawing.Size(356, 28)
        Me.cboFutureFlights.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(90, 297)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(100, 20)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Seat Choice:"
        '
        'cboSeatChoice
        '
        Me.cboSeatChoice.FormattingEnabled = True
        Me.cboSeatChoice.Items.AddRange(New Object() {"3A", "3B", "3C", "4A", "4B", "4C", "5A", "5B", "5C", "DESIGNATED"})
        Me.cboSeatChoice.Location = New System.Drawing.Point(236, 297)
        Me.cboSeatChoice.Name = "cboSeatChoice"
        Me.cboSeatChoice.Size = New System.Drawing.Size(112, 28)
        Me.cboSeatChoice.TabIndex = 2
        '
        'btnBook
        '
        Me.btnBook.Location = New System.Drawing.Point(105, 380)
        Me.btnBook.Name = "btnBook"
        Me.btnBook.Size = New System.Drawing.Size(115, 43)
        Me.btnBook.TabIndex = 3
        Me.btnBook.Text = "Book Flight"
        Me.btnBook.UseVisualStyleBackColor = True
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(291, 380)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(115, 43)
        Me.btnExit.TabIndex = 4
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'gbxFlightCosts
        '
        Me.gbxFlightCosts.Controls.Add(Me.lblDesignatedCost)
        Me.gbxFlightCosts.Controls.Add(Me.lblReservedCost)
        Me.gbxFlightCosts.Controls.Add(Me.RadDesignatedSeat)
        Me.gbxFlightCosts.Controls.Add(Me.RadReservedSeat)
        Me.gbxFlightCosts.Location = New System.Drawing.Point(27, 125)
        Me.gbxFlightCosts.Name = "gbxFlightCosts"
        Me.gbxFlightCosts.Size = New System.Drawing.Size(458, 143)
        Me.gbxFlightCosts.TabIndex = 5
        Me.gbxFlightCosts.TabStop = False
        Me.gbxFlightCosts.Text = "Flight Costs"
        Me.gbxFlightCosts.Visible = False
        '
        'lblDesignatedCost
        '
        Me.lblDesignatedCost.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblDesignatedCost.Location = New System.Drawing.Point(317, 93)
        Me.lblDesignatedCost.Name = "lblDesignatedCost"
        Me.lblDesignatedCost.Size = New System.Drawing.Size(100, 23)
        Me.lblDesignatedCost.TabIndex = 3
        '
        'lblReservedCost
        '
        Me.lblReservedCost.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblReservedCost.Location = New System.Drawing.Point(317, 43)
        Me.lblReservedCost.Name = "lblReservedCost"
        Me.lblReservedCost.Size = New System.Drawing.Size(100, 23)
        Me.lblReservedCost.TabIndex = 2
        '
        'RadDesignatedSeat
        '
        Me.RadDesignatedSeat.AutoSize = True
        Me.RadDesignatedSeat.Location = New System.Drawing.Point(31, 93)
        Me.RadDesignatedSeat.Name = "RadDesignatedSeat"
        Me.RadDesignatedSeat.Size = New System.Drawing.Size(239, 24)
        Me.RadDesignatedSeat.TabIndex = 1
        Me.RadDesignatedSeat.TabStop = True
        Me.RadDesignatedSeat.Text = "Designated Seat at Check In"
        Me.RadDesignatedSeat.UseVisualStyleBackColor = True
        '
        'RadReservedSeat
        '
        Me.RadReservedSeat.AutoSize = True
        Me.RadReservedSeat.Checked = True
        Me.RadReservedSeat.Location = New System.Drawing.Point(31, 43)
        Me.RadReservedSeat.Name = "RadReservedSeat"
        Me.RadReservedSeat.Size = New System.Drawing.Size(140, 24)
        Me.RadReservedSeat.TabIndex = 0
        Me.RadReservedSeat.TabStop = True
        Me.RadReservedSeat.Text = "Reserved Seat"
        Me.RadReservedSeat.UseVisualStyleBackColor = True
        '
        'frmBookFlight
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(497, 479)
        Me.Controls.Add(Me.gbxFlightCosts)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnBook)
        Me.Controls.Add(Me.cboSeatChoice)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cboFutureFlights)
        Me.Name = "frmBookFlight"
        Me.Text = "Book Flight"
        Me.gbxFlightCosts.ResumeLayout(False)
        Me.gbxFlightCosts.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cboFutureFlights As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents cboSeatChoice As ComboBox
    Friend WithEvents btnBook As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents gbxFlightCosts As GroupBox
    Friend WithEvents lblDesignatedCost As Label
    Friend WithEvents lblReservedCost As Label
    Friend WithEvents RadDesignatedSeat As RadioButton
    Friend WithEvents RadReservedSeat As RadioButton
End Class
