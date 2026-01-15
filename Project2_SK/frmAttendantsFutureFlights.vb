Public Class frmAttendantsFutureFlights
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub frmAttendantsFutureFlights_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim strSelect As String = ""
            Dim cmdSelect As OleDb.OleDbCommand
            Dim drSourceTable As OleDb.OleDbDataReader
            Dim dt As DataTable = New DataTable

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

	                    JOIN TAttendantFlights
	                    on TAttendantFlights.intFlightID = TFlights.intFlightID

	                    JOIN TAttendants
	                    on TAttendants.intAttendantID = TAttendantFlights.intAttendantID

                        WHERE TAttendants.intAttendantID = " & intAttendantID & " and CAST(TFlights.dtmFlightDate AS DATETIME) > cast(GETDATE() as DATETIME)"

            ' Retrieve all the records 
            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader

            'loop through result set and display in Listbox

            lstFutureFlights.Items.Add("List of Future Flights")
            lstFutureFlights.Items.Add("=============================")

            While drSourceTable.Read()

                lstFutureFlights.Items.Add("  ")

                lstFutureFlights.Items.Add("FlightID: " & vbTab & vbTab & drSourceTable("intFlightID"))
                lstFutureFlights.Items.Add("Flight Date: " & vbTab & drSourceTable("dtmFlightDate"))
                lstFutureFlights.Items.Add("strFlightNumber: " & vbTab & drSourceTable("strFlightNumber"))
                lstFutureFlights.Items.Add("Departure Time: " & vbTab & drSourceTable("dtmTimeOfDeparture"))
                lstFutureFlights.Items.Add("Landing Time: " & vbTab & drSourceTable("dtmTimeOfLanding"))
                lstFutureFlights.Items.Add("Departure Airport: " & vbTab & drSourceTable("FromAirport"))
                lstFutureFlights.Items.Add("Arrival Aiport: " & vbTab & drSourceTable("ToAirport"))
                lstFutureFlights.Items.Add("Miles Flown: " & vbTab & drSourceTable("intMilesFlown"))
                lstFutureFlights.Items.Add("PlaneID: " & vbTab & vbTab & drSourceTable("intPlaneID"))

                lstFutureFlights.Items.Add("  ")
                lstFutureFlights.Items.Add("=============================")

            End While

            drSourceTable.Close()


            CloseDatabaseConnection()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try
    End Sub
End Class