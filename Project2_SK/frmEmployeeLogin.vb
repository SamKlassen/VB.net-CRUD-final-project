Public Class frmEmployeeLogin

    Private Sub btnEmployeeLogin_Click(sender As Object, e As EventArgs) Handles btnEmployeeLogin.Click
        Dim strSelect As String = ""
        Dim cmdSelect As OleDb.OleDbCommand
        Dim drSourceTable As OleDb.OleDbDataReader
        Dim dtC As DataTable = New DataTable
        Dim frmCustomerMain As New frmCustomerMain
        Dim intRowsAffected As Integer
        Dim intEmployeeRoleID As Integer
        Dim frmAdministrationMain As New frmAdministrationMain
        Dim frmPilotsMain As New frmPilotsMain
        Dim frmAttendantsMain As New frmAttendantsMain


        Try
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show(Me, "Database connection error." & vbNewLine &
                                "The application will now close.", Me.Text + " Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()

            End If

            strSelect = "SELECT
                        TEmployees.intEmployeeID,
                        strEmployeeLoginID,
                        strEmployeePassword,
                        intEmployeeRoleID,
                        intPilotID,
                        intAttendantID
                        FROM 
                        TEmployees LEFT JOIN TPilots
                        on TPilots.intEmployeeID = TEmployees.intEmployeeID

                        LEFT JOIN TAttendants
                        on TAttendants.intEmployeeID = TEmployees.intEmployeeID
                        WHERE
                        strEmployeeLoginID = '" & txtUserID.Text & "' AND strEmployeePassword = '" & txtPassword.Text & "'"

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader
            Try
                drSourceTable.Read()


                If drSourceTable.IsDBNull(0) = False Then

                    intEmployeeRoleID = drSourceTable("intEmployeeRoleID")

                    Select Case intEmployeeRoleID
                        Case 1
                            MessageBox.Show("login Successful!")
                            frmAdministrationMain.ShowDialog()
                        Case 2
                            intAttendantID = drSourceTable("intAttendantID")
                            MessageBox.Show("login Successful!")
                            frmAttendantsMain.ShowDialog()
                        Case 3
                            intPilotID = drSourceTable("intPilotID")
                            MessageBox.Show("login Successful!")
                            frmPilotsMain.ShowDialog()
                    End Select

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