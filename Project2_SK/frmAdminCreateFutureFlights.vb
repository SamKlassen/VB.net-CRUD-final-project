Public Class frmAdminCreateFutureFlights
    Private Sub frmAdminCreateFutureFlights_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim strSelect As String = ""
        Dim cmdSelect As OleDb.OleDbCommand
        Dim drSourceTable As OleDb.OleDbDataReader
        Dim dtT As DataTable = New DataTable
        Dim dtF As DataTable = New DataTable
        Dim dtP As DataTable = New DataTable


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

            strSelect = "SELECT
                            intAirportID,
                            strAirportCity
                         FROM
                             TAirports"


            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader
            dtF.Load(drSourceTable)

            cboFromAirport.ValueMember = "intAirportID"
            cboFromAirport.DisplayMember = "strAirportCity"
            cboFromAirport.DataSource = dtF

            strSelect = "SELECT
                            intAirportID,
                            strAirportCity
                         FROM
                             TAirports"


            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader
            dtT.Load(drSourceTable)

            cboToAirport.ValueMember = "intAirportID"
            cboToAirport.DisplayMember = "strAirportCity"

            cboToAirport.DataSource = dtT

            strSelect = "SELECT
                        intPlaneID,
                        strPlaneNumber
                        from 
                        TPlanes"


            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader
            dtP.Load(drSourceTable)

            cboPlanes.ValueMember = "intPlaneID"
            cboPlanes.DisplayMember = "strPlaneNumber"
            cboPlanes.DataSource = dtP

            drSourceTable.Close()
            CloseDatabaseConnection()

        Catch excError As Exception

            MessageBox.Show(excError.Message)

        End Try

        If cboDepartureTimes.Items.Count > 0 Then
            cboDepartureTimes.SelectedIndex = 0
        End If

        If cboLandingTimes.Items.Count > 0 Then
            cboLandingTimes.SelectedIndex = 0
        End If

    End Sub

    Private Sub btnAddFlight_Click(sender As Object, e As EventArgs) Handles btnAddFlight.Click
        Dim dtmFlightDate As Date
        Dim intFlightNumber As Integer
        Dim strTimeOfLanding As String
        Dim strTimeOfDeparture As String
        Dim intFromAirport As Integer
        Dim intToAirport As Integer
        Dim intFlightMiles As Integer
        Dim intPlaneID As String
        Dim strFlightNumber As String



        Dim blnValidated As Boolean = False

        strTimeOfLanding = cboLandingTimes.Text
        strTimeOfDeparture = cboDepartureTimes.Text


        intFromAirport = cboFromAirport.SelectedValue
        intToAirport = cboToAirport.SelectedValue
        intPlaneID = cboPlanes.SelectedValue

        Validate_Flight_Info(blnValidated, dtmFlightDate, intFlightNumber, intFlightMiles, strFlightNumber)
        If blnValidated = True Then
            Add_Future_Flight(dtmFlightDate, strFlightNumber, strTimeOfLanding, strTimeOfDeparture, intFromAirport, intToAirport, intFlightMiles, intPlaneID)
        End If

    End Sub

    Private Sub Validate_Flight_Info(ByRef blnValidated As Boolean, ByRef dtmFlightDate As Date, ByRef intFlightNumber As Integer, ByRef intFlightMiles As Integer, ByRef strFlightNumber As String)
        Validate_Flight_Date(blnValidated, dtmFlightDate)
        If blnValidated = True Then
            Validate_Flight_Number(blnValidated, intFlightNumber, strFlightNumber)
            If blnValidated = True Then
                Validate_Flight_Miles(blnValidated, intFlightMiles)
            End If
        End If
    End Sub

    Private Sub Validate_Flight_Date(ByRef blnValidated As Boolean, ByRef dtmFlightDate As Date)
        If Date.TryParse(txtFlightDate.Text, dtmFlightDate) = True Then
            If dtmFlightDate.Date < Today.Date Then
                MessageBox.Show("Please enter a valid future Flight date. Format: dd/mm/yyyy")
                blnValidated = False
                txtFlightDate.Clear()
                txtFlightDate.Focus()
            Else
                blnValidated = True
            End If
        Else
            blnValidated = False
            MessageBox.Show("Please enter a valid future flight date. Format: dd/mm/yyyy")
            txtFlightDate.Focus()
        End If
    End Sub

    Private Sub Validate_Flight_Number(ByRef blnValidated As Boolean, ByRef intFlightNumber As Integer, ByRef strFlightNumber As String)
        If Integer.TryParse(txtFlightNumber.Text, intFlightNumber) = True Then
            If intFlightNumber < 0 Then
                blnValidated = False
                MessageBox.Show("Please enter a valid flight number. Must be an integer greater than 0")
                txtFlightNumber.Focus()
            Else
                blnValidated = True
                strFlightNumber = intFlightNumber.ToString
            End If
        Else
            blnValidated = False
            MessageBox.Show("Please enter a valid flight number. Must be an integer greater than 0")
            txtFlightNumber.Focus()
        End If
    End Sub

    Private Sub Validate_Flight_Miles(ByRef blnValidated As Boolean, ByRef intFlightMiles As Integer)
        If Integer.TryParse(txtFlightMiles.Text, intFlightMiles) = True Then
            If intFlightMiles < 0 Then
                blnValidated = False
                MessageBox.Show("Please enter a valid flight number. Must be an integer greater than 0")
                txtFlightMiles.Focus()
            Else
                blnValidated = True
            End If
        Else
            blnValidated = False
            MessageBox.Show("Please enter a valid flight number. Must be an integer greater than 0")
            txtFlightMiles.Focus()
        End If
    End Sub

    Private Sub Add_Future_Flight(ByVal dtmFlightDate As Date, ByVal strFlightNumber As String, ByVal strTimeOfLanding As String, ByVal strTimeOfDeparture As String, ByVal intFromAirport As Integer, ByVal intToAirport As Integer, ByVal intFlightMiles As Integer, ByVal intPlaneID As String)
        Dim strSelect As String
        Dim strInsert As String

        Dim intPKIDFlight As Integer
        Dim cmdAddFlight As New OleDb.OleDbCommand()
        Dim cmdSelect As OleDb.OleDbCommand ' select command object
        Dim cmdInsert As OleDb.OleDbCommand ' insert command object
        Dim drSourceTable As OleDb.OleDbDataReader ' data reader for pulling info
        Dim intRowsAffected As Integer  ' how many rows were affected when sql executed

        Try
            If OpenDatabaseConnectionSQLServer() = False Then

                MessageBox.Show(Me, "Database Connection Error." & vbNewLine &
                                "The application will now close.", Me.Text + " Error",
                                 MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()

            End If

            cmdAddFlight.CommandText = "EXECUTE uspAddFutureFlight '" & intPKIDFlight & "','" & dtmFlightDate & "','" & strFlightNumber & "','" & strTimeOfDeparture & "','" & strTimeOfLanding & "','" & intFromAirport & "','" & intToAirport & "','" & intFlightMiles & "','" & intPlaneID & "'"
            cmdAddFlight.CommandType = CommandType.StoredProcedure

            cmdAddFlight = New OleDb.OleDbCommand(cmdAddFlight.CommandText, m_conAdministrator)

            intRowsAffected = cmdAddFlight.ExecuteNonQuery()

            CloseDatabaseConnection()

            If intRowsAffected > 0 Then
                MessageBox.Show("Insert successful. Flight " & strFlightNumber & " has been added.")

            Else
                MessageBox.Show("Insert failed")

            End If

            Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub
End Class