Public Class frmCustomerPastFlights
    Private Sub frmCustomerPastFlights_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim strSelect As String = ""
            Dim cmdSelect As OleDb.OleDbCommand
            Dim drSourceTable As OleDb.OleDbDataReader
            Dim dt As DataTable = New DataTable
            Dim ObjParam As OleDb.OleDbParameter

            If OpenDatabaseConnectionSQLServer() = False Then

                MessageBox.Show(Me, "Database Connection error." & vbNewLine & "The application will now close.",
                                Me.Text + "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)

                Me.Close()

            End If

            ' Build the select statement
            strSelect = "SELECT 
                            TFlights.intFlightID
                            ,dtmFlightDate
                            ,strFlightNumber
                            ,dtmTimeOfDeparture
                            ,dtmTimeOfLanding
                            ,intMilesFlown
                            ,TfA.strAirportCode as FromAirport
                            ,TtA.strAirportCode as ToAirport
                            ,intPlaneID

                        FROM TFlights JOIN TAirports as TfA
                        on TfA.intAirportID = TFlights.intFromAirportID

                        JOIN TAirports as TtA
                        on TtA.intAirportID = TFlights.intToAirportID

	                    JOIN TFlightPassengers
	                    on TFlightPassengers.intFlightID = TFlights.intFlightID

	                    JOIN TPassengers
	                    on TPassengers.intPassengerID = TFlightPassengers.intPassengerID

                        WHERE TPassengers.intPassengerID = " & intCustomerID & " and CAST(TFlights.dtmFlightDate AS DATETIME) < cast(GETDATE() as DATETIME)"

            ' Retrieve all the records 
            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader

            'loop through result set and display in Listbox

            lstPastFlights.Items.Add("List of Past Flights")
            lstPastFlights.Items.Add("=============================")

            While drSourceTable.Read()

                lstPastFlights.Items.Add("  ")

                lstPastFlights.Items.Add("FlightID: " & vbTab & vbTab & drSourceTable("intFlightID"))
                lstPastFlights.Items.Add("Flight Date: " & vbTab & drSourceTable("dtmFlightDate"))
                lstPastFlights.Items.Add("strFlightNumber: " & vbTab & drSourceTable("strFlightNumber"))
                lstPastFlights.Items.Add("Departure Time: " & vbTab & drSourceTable("dtmTimeOfDeparture"))
                lstPastFlights.Items.Add("Landing Time: " & vbTab & drSourceTable("dtmTimeOfLanding"))
                lstPastFlights.Items.Add("Departure Airport: " & vbTab & drSourceTable("FromAirport"))
                lstPastFlights.Items.Add("Arrival Aiport: " & vbTab & drSourceTable("ToAirport"))
                lstPastFlights.Items.Add("Miles Flown: " & vbTab & drSourceTable("intMilesFlown"))
                lstPastFlights.Items.Add("PlaneID: " & vbTab & vbTab & drSourceTable("intPlaneID"))

                lstPastFlights.Items.Add("  ")
                lstPastFlights.Items.Add("=============================")

            End While

            drSourceTable.Close()

            cmdSelect = New OleDb.OleDbCommand("uspCustomerPastFlightMiles", m_conAdministrator)
            cmdSelect.CommandType = CommandType.StoredProcedure

            ObjParam = cmdSelect.Parameters.Add("@intCustomerID", OleDb.OleDbType.Integer)
            ObjParam.Direction = ParameterDirection.Input
            ObjParam.Value = intCustomerID

            drSourceTable = cmdSelect.ExecuteReader

            drSourceTable.Read()

            lblFlightMiles.Text = drSourceTable("TotalMiles")

            drSourceTable.Close()
            CloseDatabaseConnection()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub
End Class