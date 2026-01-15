Public Class frmAdminAttendantFlightAdd
    Private Sub frmAdminAttendantFlightAdd_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim strSelect As String = ""
        Dim cmdSelect As OleDb.OleDbCommand
        Dim drSourceTable As OleDb.OleDbDataReader
        Dim dtA As DataTable = New DataTable
        Dim dtF As DataTable = New DataTable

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

            strSelect = "SELECT intFlightID, 
                                 TfA.strAirportCode + ' to ' + ToA.strAirportCode + ' on ' + CAST(CAST(dtmFlightDate as DATE) AS VARCHAR(50)) strFlightString 
                        FROM TFlights JOIN TAirports as TfA
                             on TFlights.intFromAirportID = TfA.intAirportID

	                         JOIN TAirports as ToA
	                         on TFlights.intToAirportID = ToA.intAirportID

                        WHERE CAST(TFlights.dtmFlightDate AS DATETIME) > cast(GETDATE() as DATETIME)"

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader
            dtF.Load(drSourceTable)

            cboFlights.ValueMember = "intFlightID"
            cboFlights.DisplayMember = "strFlightString"
            cboFlights.DataSource = dtF

            drSourceTable.Close()

            CloseDatabaseConnection()

        Catch excError As Exception

            MessageBox.Show(excError.Message)

        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub btnAssign_Click(sender As Object, e As EventArgs) Handles btnAssign.Click
        Dim strSelect As String
        Dim strInsert As String
        Dim Result As DialogResult
        Dim intAttendantID As Integer
        Dim intFlightID As Integer

        intAttendantID = cboAttendants.SelectedValue
        intFlightID = cboFlights.SelectedValue


        Dim cmdSelect As OleDb.OleDbCommand ' select command object
        Dim cmdInsert As OleDb.OleDbCommand ' insert command object
        Dim drSourceTable As OleDb.OleDbDataReader ' data reader for pulling info
        Dim intNextPrimaryKey As Integer ' holds next highest PK value
        Dim intRowsAffected As Integer  ' how many rows were affected when sql executed

        Try
            If OpenDatabaseConnectionSQLServer() = False Then

                MessageBox.Show(Me, "Database Connection Error." & vbNewLine &
                                "The application will now close.", Me.Text + " Error",
                                 MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()

            End If

            Result = MessageBox.Show("Are you sure you want to Add " & cboAttendants.Text & " to Flight: " & cboFlights.Text & "?", "Confirm Insert", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)

            Select Case Result
                Case DialogResult.Cancel
                    MessageBox.Show("Action Canceled")
                Case DialogResult.No
                    MessageBox.Show("Action Canceled")
                Case DialogResult.Yes
                    strSelect = "SELECT MAX(intAttendantFlightID) + 1 as intNextPrimaryKey " &
                          " FROM TAttendantFlights"

                    cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
                    drSourceTable = cmdSelect.ExecuteReader
                    drSourceTable.Read()
                    If drSourceTable.IsDBNull(0) = True Then
                        intNextPrimaryKey = 1
                    Else
                        intNextPrimaryKey = CInt(drSourceTable("intNextPrimaryKey"))
                    End If

                    strInsert = "INSERT INTO TAttendantFlights (intAttendantFlightID, intAttendantID, intFlightID)" &
                                " VALUES (" & intNextPrimaryKey & "," & intAttendantID & "," & intFlightID & ")"

                    MessageBox.Show(strInsert)

                    cmdInsert = New OleDb.OleDbCommand(strInsert, m_conAdministrator)
                    intRowsAffected = cmdInsert.ExecuteNonQuery()

                    If intRowsAffected > 0 Then
                        MessageBox.Show("Attendant has been added")
                    End If
            End Select


            CloseDatabaseConnection()
            Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
End Class