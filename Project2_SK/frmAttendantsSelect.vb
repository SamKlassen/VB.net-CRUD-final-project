Public Class frmAttendantsSelect
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub frmAttendantsSelect_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim strSelect As String = ""
        Dim cmdSelect As OleDb.OleDbCommand
        Dim drSourceTable As OleDb.OleDbDataReader
        Dim dtA As DataTable = New DataTable

        Try
            For Each cntrl As Control In Controls
                If TypeOf cntrl Is TextBox Then
                    cntrl.Text = String.Empty
                End If
            Next

            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show(Me, "Database connection error." & vbNewLine &
                                "The application will now close.", Me.Text + " Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()

            End If

            strSelect = "SELECT intAttendantID, strLastName + ', ' + strFirstName as strAttendantName FROM TAttendants"

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader
            dtA.Load(drSourceTable)

            cboAttendants.ValueMember = "intAttendantID"
            cboAttendants.DisplayMember = "strAttendantName"
            cboAttendants.DataSource = dtA

            drSourceTable.Close()
            CloseDatabaseConnection()

        Catch excError As Exception

            MessageBox.Show(excError.Message)

        End Try
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim frmAttendantsMain As New frmAttendantsMain
        intAttendantID = cboAttendants.SelectedValue

        frmAttendantsMain.ShowDialog()

    End Sub
End Class