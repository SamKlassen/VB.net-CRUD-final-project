Public Class frmCustomerLogin

    Private Sub btnAddCustomer_Click(sender As Object, e As EventArgs) Handles btnNewPassenger.Click
        Dim frmAddCustomer As New frmAddCustomer

        frmAddCustomer.ShowDialog()

    End Sub

    Private Sub btnExisting_Click(sender As Object, e As EventArgs) Handles btnCustomerLogin.Click
        Dim strSelect As String = ""
        Dim cmdSelect As OleDb.OleDbCommand
        Dim drSourceTable As OleDb.OleDbDataReader
        Dim dtC As DataTable = New DataTable
        Dim frmCustomerMain As New frmCustomerMain
        Dim intRowsAffected As Integer

        Try
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show(Me, "Database connection error." & vbNewLine &
                                "The application will now close.", Me.Text + " Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()

            End If

            strSelect = "SELECT intPassengerID, strPassengerLoginID, strPassengerPassword FROM TPassengers WHERE strPassengerLoginID = '" & txtUserID.Text & "' AND strPassengerPassword = '" & txtPassword.Text & "'"

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)


            drSourceTable = cmdSelect.ExecuteReader
            Try
                drSourceTable.Read()


                If drSourceTable.IsDBNull(0) = False Then
                    intCustomerID = drSourceTable("intPassengerID")
                    MessageBox.Show("login Successful!")
                    frmCustomerMain.ShowDialog()
                Else
                    MessageBox.Show("Invalid UserID or Password")
                End If


                drSourceTable.Close()
                CloseDatabaseConnection()

            Catch excError As Exception

                MessageBox.Show("Invalid UserID or Password")

            End Try


        Catch excError As Exception

            MessageBox.Show(excError.Message)

        End Try

    End Sub
End Class