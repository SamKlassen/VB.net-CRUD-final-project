Public Class frmBookFlight
    Dim dblSubtotal As Double
    Dim dblReservedSubtotal As Double
    Private Sub frmBookFlight_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim strSelect As String = ""
        Dim cmdSelect As OleDb.OleDbCommand
        Dim drSourceTable As OleDb.OleDbDataReader
        Dim dtff As DataTable = New DataTable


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

            strSelect = "SELECT intFlightID, 
                                 TfA.strAirportCode + ' to ' + ToA.strAirportCode + ' on ' + CAST(CAST(dtmFlightDate as DATE) AS VARCHAR(50)) strFlightString 
                        FROM TFlights JOIN TAirports as TfA
                             on TFlights.intFromAirportID = TfA.intAirportID

	                         JOIN TAirports as ToA
	                         on TFlights.intToAirportID = ToA.intAirportID

                        WHERE CAST(TFlights.dtmFlightDate AS DATETIME) > cast(GETDATE() as DATETIME)"

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader
            dtff.Load(drSourceTable)

            cboFutureFlights.ValueMember = "intFlightID"
            cboFutureFlights.DisplayMember = "strFlightString"
            cboFutureFlights.DataSource = dtff


            drSourceTable.Close()
            CloseDatabaseConnection()

        Catch excError As Exception

            MessageBox.Show(excError.Message)

        End Try

        cboSeatChoice.SelectedIndex = 0
        gbxFlightCosts.Visible = False

    End Sub

    Private Sub btnBook_Click(sender As Object, e As EventArgs) Handles btnBook.Click
        Dim strSelect As String
        Dim strInsert As String
        Dim intFlightID As Integer
        intFlightID = cboFutureFlights.SelectedValue
        Dim strSeat As String
        strSeat = cboSeatChoice.Text
        Dim result As DialogResult
        Dim dblFlightCost As Double

        If RadDesignatedSeat.Checked = True Then
            dblFlightCost = dblSubtotal
        ElseIf RadReservedSeat.Checked = True Then
            dblFlightCost = dblReservedSubtotal
        End If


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

            result = MessageBox.Show("Are you sure you want to Book Flight: " & cboFutureFlights.Text & "?", "Confirm Booking", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)

            ' this will figure out which button was selected. Cancel and No does nothing, Yes will allow deletion
            Select Case result
                Case DialogResult.Cancel
                    MessageBox.Show("Action Canceled")
                Case DialogResult.No
                    MessageBox.Show("Action Canceled")
                Case DialogResult.Yes
                    strSelect = "SELECT MAX(intFlightPassengerID) + 1 as intNextPrimaryKey " &
                         " FROM TFlightPassengers"

                    cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
                    drSourceTable = cmdSelect.ExecuteReader
                    drSourceTable.Read()
                    If drSourceTable.IsDBNull(0) = True Then
                        intNextPrimaryKey = 1
                    Else
                        intNextPrimaryKey = CInt(drSourceTable("intNextPrimaryKey"))
                    End If

                    strInsert = "INSERT INTO TFlightPassengers ( intFlightPassengerID, intFlightID, intPassengerID, strSeat, decFlightCost)" &
                                " VALUES (" & intNextPrimaryKey & "," & intFlightID & "," & intCustomerID & ",'" & strSeat & "','" & dblFlightCost & "')"

                    MessageBox.Show(strInsert)

                    cmdInsert = New OleDb.OleDbCommand(strInsert, m_conAdministrator)
                    intRowsAffected = cmdInsert.ExecuteNonQuery()

                    If intRowsAffected > 0 Then
                        MessageBox.Show("Flight Booked!")
                    End If
            End Select


            CloseDatabaseConnection()
            Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub cboFutureFlights_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFutureFlights.SelectedIndexChanged
        Dim strSelect As String = ""
        Dim cmdSelect As OleDb.OleDbCommand
        Dim drSourceTable As OleDb.OleDbDataReader
        Dim dtff As DataTable = New DataTable
        Dim dtP As DataTable = New DataTable
        Dim dtPC As DataTable = New DataTable
        Dim objParam As OleDb.OleDbParameter

        Dim intFlightID As Integer
        Dim intMilesFlown As Integer
        Dim intPassengerCount As Integer
        Dim strPlaneType As String
        Dim intToAirportID As Integer
        Dim intFlightCount As Integer
        Dim dtmPassengerDateOfBirth As Date

        Dim blnReCalculate As Boolean = True

        intFlightID = cboFutureFlights.SelectedValue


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

            cmdSelect = New OleDb.OleDbCommand("uspFlightPassengerCount", m_conAdministrator)
            cmdSelect.CommandType = CommandType.StoredProcedure

            objParam = cmdSelect.Parameters.Add("@intFlightID", OleDb.OleDbType.Integer)
            objParam.Direction = ParameterDirection.Input
            objParam.Value = intFlightID

            drSourceTable = cmdSelect.ExecuteReader

            drSourceTable.Read()

            intPassengerCount = drSourceTable("PassengerCount")

            drSourceTable.Close()


            cmdSelect = New OleDb.OleDbCommand("uspFlightInfo", m_conAdministrator)
            cmdSelect.CommandType = CommandType.StoredProcedure

            objParam = cmdSelect.Parameters.Add("@intFlightID", OleDb.OleDbType.Integer)
            objParam.Direction = ParameterDirection.Input
            objParam.Value = intFlightID

            drSourceTable = cmdSelect.ExecuteReader

            drSourceTable.Read()

            intMilesFlown = drSourceTable("intMilesFlown")
            strPlaneType = drSourceTable("strPlaneType")
            intToAirportID = drSourceTable("intToAirportID")

            drSourceTable.Close()


            cmdSelect = New OleDb.OleDbCommand("uspPassengerPastFlightCount", m_conAdministrator)
            cmdSelect.CommandType = CommandType.StoredProcedure

            objParam = cmdSelect.Parameters.Add("@intPassengerID", OleDb.OleDbType.Integer)
            objParam.Direction = ParameterDirection.Input
            objParam.Value = intCustomerID

            drSourceTable = cmdSelect.ExecuteReader

            drSourceTable.Read()

            intFlightCount = drSourceTable("FlightCount")

            drSourceTable.Close()

            cmdSelect = New OleDb.OleDbCommand("uspPassengerBDay", m_conAdministrator)
            cmdSelect.CommandType = CommandType.StoredProcedure

            objParam = cmdSelect.Parameters.Add("@intPassengerID", OleDb.OleDbType.Integer)
            objParam.Direction = ParameterDirection.Input
            objParam.Value = intCustomerID

            drSourceTable = cmdSelect.ExecuteReader

            drSourceTable.Read()

            dtmPassengerDateOfBirth = drSourceTable("dtmPassengerDateOfBirth")


            drSourceTable.Close()

            CloseDatabaseConnection()

            blnReCalculate = False
        Catch excError As Exception

            MessageBox.Show(excError.Message)

        End Try

        If blnReCalculate = False Then
            Calculate_Flight_Cost(intMilesFlown, intPassengerCount, strPlaneType, intToAirportID, intFlightCount, dtmPassengerDateOfBirth)
        End If

        gbxFlightCosts.Visible = True

    End Sub

    Private Sub Calculate_Flight_Cost(ByVal intMilesFlown As Integer, ByVal intPassengerCount As Integer, ByVal strPlaneType As String, ByVal intToAirportID As Integer, ByVal intFlightCount As Integer, ByVal dtmPassengerDateOfBirth As Date)
        Dim date1 As Date
        Dim date2 As Date
        Dim datet As TimeSpan
        Dim diff As Double
        Dim intAge As Integer

        dblSubtotal = 250.0
        dblReservedSubtotal = 250.0


        If intMilesFlown > 750 Then
            dblSubtotal += 50.0
        End If

        If intPassengerCount < 4 Then
            dblSubtotal -= 50
        ElseIf intPassengerCount > 8 Then
            dblSubtotal += 100
        End If

        If strPlaneType = "Airbus A350" Then
            dblSubtotal += 35
        ElseIf strPlaneType = "Boeing 747-8" Then
            dblSubtotal -= 25
        End If

        If intToAirportID = 2 Then
            dblSubtotal += 15
        End If

        dblReservedSubtotal = dblSubtotal + 125

        date1 = Today
        date2 = dtmPassengerDateOfBirth
        datet = date1 - date2
        diff = datet.Days
        intAge = Int(diff / 365)

        If intAge >= 65 Then
            dblSubtotal = dblSubtotal - (dblSubtotal * 0.2)
            dblReservedSubtotal = dblReservedSubtotal - (dblReservedSubtotal * 0.2)
        ElseIf intAge <= 5 Then
            dblSubtotal = dblSubtotal - (dblSubtotal * 0.65)
            dblReservedSubtotal = dblReservedSubtotal - (dblReservedSubtotal * 0.65)
        End If

        If intFlightCount > 10 Then
            dblSubtotal = dblSubtotal - (dblSubtotal * 0.1)
            dblReservedSubtotal = dblReservedSubtotal - (dblReservedSubtotal * 0.1)
        ElseIf intFlightCount > 5 Then
            dblSubtotal = dblSubtotal - (dblSubtotal * 0.1)
            dblReservedSubtotal = dblReservedSubtotal - (dblReservedSubtotal * 0.1)
        End If

        lblDesignatedCost.Text = FormatCurrency(dblSubtotal)
        lblReservedCost.Text = FormatCurrency(dblReservedSubtotal)



    End Sub

    Private Sub RadDesignatedSeat_CheckedChanged(sender As Object, e As EventArgs) Handles RadDesignatedSeat.CheckedChanged
        If RadDesignatedSeat.Checked = True Then
            cboSeatChoice.SelectedIndex = 9
            cboSeatChoice.Enabled = False
        End If
    End Sub

    Private Sub RadReservedSeat_CheckedChanged(sender As Object, e As EventArgs) Handles RadReservedSeat.CheckedChanged
        If RadDesignatedSeat.Checked = False Then
            cboSeatChoice.Enabled = True
        End If
    End Sub

    Private Sub cboSeatChoice_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSeatChoice.SelectedIndexChanged
        If cboSeatChoice.Text = "DESIGNATED" Then
            RadDesignatedSeat.Checked = True
        End If
    End Sub
End Class