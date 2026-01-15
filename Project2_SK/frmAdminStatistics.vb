Public Class frmAdminStatistics
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

    Private Sub frmAdminStatistics_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
                        TPilots.strLastName + ', ' + TPilots.strFirstName as strPilotName
                        ,SUM(ISNULL(TFlights.intMilesFlown,0 )) as TotalMiles
                        ,TPilots.intPilotID
                        FROM
                        TFlights RIGHT JOIN TPilotFlights
                        on TFlights.intFlightID = TPilotFlights.intFlightID
						AND CAST(TFlights.dtmFlightDate AS DATETIME) < CAST(GETDATE() AS DATETIME)

                        RIGHT JOIN TPilots
                        on TPilots.intPilotID = TPilotFlights.intPilotID
                        GROUP BY
                        TPilots.intPilotID
                        ,TPilots.strLastName
                        ,TPilots.strFirstName"


            ' Retrieve all the records 
            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader

            'loop through result set and display in Listbox

            lstPilotMiles.Items.Add("Pilot Flight Miles")
            lstPilotMiles.Items.Add("=============================")

            While drSourceTable.Read()

                lstPilotMiles.Items.Add("  ")

                lstPilotMiles.Items.Add("Pilot: " & vbTab & drSourceTable("strPilotName"))
                lstPilotMiles.Items.Add("Total Flight Miles to Date: " & vbTab & drSourceTable("TotalMiles"))


                lstPilotMiles.Items.Add("  ")
                lstPilotMiles.Items.Add("=============================")

            End While

            drSourceTable.Close()

            strSelect =
                        "SELECT
                            TAttendants.strLastName + ', ' + TAttendants.strFirstName as strAttendantName
	                        ,SUM(ISNULL(TFlights.intMilesFlown,0)) as TotalMiles
	                        ,TAttendants.intAttendantID
                        FROM
	                        TFlights RIGHT JOIN TAttendantFlights
	                        on TFlights.intFlightID = TAttendantFlights.intFlightID
                            AND CAST(TFlights.dtmFlightDate AS DATETIME) < cast(GETDATE() as DATETIME)

	                        RIGHT JOIN TAttendants
	                        on TAttendants.intAttendantID = TAttendantFlights.intAttendantID
                        GROUP BY
                        TAttendants.intAttendantID
                        ,TAttendants.strLastName
                        ,TAttendants.strFirstName"


            ' Retrieve all the records 
            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader

            'loop through result set and display in Listbox

            lstAttendantMiles.Items.Add("Attendant Flight Miles")
            lstAttendantMiles.Items.Add("=============================")

            While drSourceTable.Read()

                lstAttendantMiles.Items.Add("  ")

                lstAttendantMiles.Items.Add("Attendant: " & vbTab & drSourceTable("strAttendantName"))
                lstAttendantMiles.Items.Add("Total Flight Miles to Date: " & vbTab & drSourceTable("TotalMiles"))


                lstAttendantMiles.Items.Add("  ")
                lstAttendantMiles.Items.Add("=============================")

            End While

            drSourceTable.Close()

            'strSelect = "SELECT
            '              COUNT(TPassengers.intPassengerID) as PassengerCount
            '             FROM
            '              TPassengers"

            'cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            'drSourceTable = cmdSelect.ExecuteReader
            'drSourceTable.Read()

            cmdSelect = New OleDb.OleDbCommand("uspPassengerCount", m_conAdministrator)
            cmdSelect.CommandType = CommandType.StoredProcedure

            drSourceTable = cmdSelect.ExecuteReader

            drSourceTable.Read()

            lblTotalCustomers.Text = drSourceTable("PassengerCount")

            drSourceTable.Close()

            'strSelect = "SELECT
            '                COUNT(TFlightPassengers.intFlightPassengerID) as PassengerFlightCount
            '                FROM
            '                TFlights JOIN TFlightPassengers
            '                on TFlights.intFlightID = TFlightPassengers.intFlightID

            '                JOIN TPassengers
            '                on TPassengers.intPassengerID = TFlightPassengers.intPassengerID
            '                WHERE
            '                CAST(TFlights.dtmFlightDate AS DATETIME) < cast(GETDATE() as DATETIME)"

            'cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            'drSourceTable = cmdSelect.ExecuteReader
            'drSourceTable.Read()

            cmdSelect = New OleDb.OleDbCommand("uspPassengerFlightCount", m_conAdministrator)
            cmdSelect.CommandType = CommandType.StoredProcedure

            drSourceTable = cmdSelect.ExecuteReader

            drSourceTable.Read()

            lblTotalFlights.Text = drSourceTable("PassengerFlightCount")

            drSourceTable.Close()

            strSelect = "SELECT
                            SUM(TFlights.intMilesFlown)/COUNT(ISNULL(TPassengers.intPassengerID, 0)) as AverageMilesPerPassenger
                            FROM
                            TFlights RIGHT JOIN TFlightPassengers
                            on TFlights.intFlightID = TFlightPassengers.intFlightID

                            RIGHT JOIN TPassengers
                            on TPassengers.intPassengerID = TFlightPassengers.intPassengerID
                            WHERE
                            CAST(TFlights.dtmFlightDate AS DATETIME) < cast(GETDATE() as DATETIME)"

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader
            drSourceTable.Read()

            lblAvgCustomerMiles.Text = drSourceTable("AverageMilesPerPassenger")

            drSourceTable.Close()

            CloseDatabaseConnection()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try
    End Sub
End Class