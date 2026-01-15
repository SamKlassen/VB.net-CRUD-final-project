Public Class frmCustomerFutureFlights
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub frmCustomerFutureFlights_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim strSelect As String = ""
            Dim cmdSelect As OleDb.OleDbCommand
            Dim drSourceTable As OleDb.OleDbDataReader
            Dim dt As DataTable = New DataTable
            Dim objParam As OleDb.OleDbParameter

            If OpenDatabaseConnectionSQLServer() = False Then

                MessageBox.Show(Me, "Database Connection error." & vbNewLine & "The application will now close.",
                                Me.Text + "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)

                Me.Close()

            End If

            'Build the select statement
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

                        WHERE TPassengers.intPassengerID = " & intCustomerID & " and CAST(TFlights.dtmFlightDate AS DATETIME) > cast(GETDATE() as DATETIME)"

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

            'strSelect = "SELECT
            '             SUM(TFlights.intMilesFlown) as TotalMiles
            '             ,TPassengers.intPassengerID
            '            FROM
            '             TFlights JOIN TFlightPassengers
            '             on TFlights.intFlightID = TFlightPassengers.intFlightID

            '             JOIN TPassengers
            '             on TPassengers.intPassengerID = TFlightPassengers.intPassengerID
            '            WHERE
            '            TPassengers.intPassengerID = " & intCustomerID & " and CAST(TFlights.dtmFlightDate AS DATETIME) > cast(GETDATE() as DATETIME)
            '            GROUP BY
            '            TPassengers.intPassengerID"

            'cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            'drSourceTable = cmdSelect.ExecuteReader
            'drSourceTable.Read()

            cmdSelect = New OleDb.OleDbCommand("uspCustomerFutureFlightsMiles", m_conAdministrator)
            cmdSelect.CommandType = CommandType.StoredProcedure

            objParam = cmdSelect.Parameters.Add("@intCustomerID", OleDb.OleDbType.Integer)
            objParam.Direction = ParameterDirection.Input
            objParam.Value = intCustomerID

            drSourceTable = cmdSelect.ExecuteReader

            drSourceTable.Read()

            lblFlightMiles.Text = drSourceTable("TotalMiles")

            drSourceTable.Close()
            CloseDatabaseConnection()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try
    End Sub
End Class