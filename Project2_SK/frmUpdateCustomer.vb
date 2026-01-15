Public Class frmUpdateCustomer
    Private Sub frmUpdateCustomer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim strSelect As String = ""
        Dim cmdSelect As OleDb.OleDbCommand
        Dim drSourceTable As OleDb.OleDbDataReader
        Dim dts As DataTable = New DataTable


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

            strSelect = "SELECT intStateID, strState FROM TStates"

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader
            dts.Load(drSourceTable)

            cboStates.ValueMember = "intStateID"
            cboStates.DisplayMember = "strState"
            cboStates.DataSource = dts

            strSelect = "SELECT strFirstName, strLastName, strAddress, strCity, intStateID, strZip, strPhoneNumber, strEmail, strPassengerLoginID, strPassengerPassword, dtmPassengerDateOfBirth
                         FROM TPassengers 
                         WHERE intPassengerID = " & intCustomerID

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader

            drSourceTable.Read()

            txtFirstName.Text = drSourceTable("strFirstName")
            txtLastName.Text = drSourceTable("strLastName")
            txtAddress.Text = drSourceTable("strAddress")
            txtCity.Text = drSourceTable("strCity")
            cboStates.SelectedValue = drSourceTable("intStateID")
            txtZip.Text = drSourceTable("strZip")
            txtPhoneNumber.Text = drSourceTable("strPhoneNumber")
            txtEmail.Text = drSourceTable("strEmail")
            txtPassengerLoginID.Text = drSourceTable("strPassengerLoginID")
            txtPassengerPassword.Text = drSourceTable("strPassengerPassword")
            txtPassengerDoB.Text = drSourceTable("dtmPassengerDateOfBirth")

            drSourceTable.Close()
            CloseDatabaseConnection()

        Catch excError As Exception

            MessageBox.Show(excError.Message)

        End Try
    End Sub

    Private Sub btnUpdateSubmit_Click(sender As Object, e As EventArgs) Handles btnUpdateSubmit.Click
        Dim strFirstName As String
        Dim strLastName As String
        Dim strAddress As String
        Dim strCity As String
        Dim intState As Integer
        Dim strZip As String
        Dim strPhone As String
        Dim strEmail As String
        Dim strPassengerLoginID As String
        Dim strPassengerPassword As String
        Dim dtmPassengerDateOfBirth As Date

        Dim blnValidated As Boolean = False

        Validate_Passenger_Info(blnValidated, strFirstName, strLastName, strAddress, strCity, strZip, strPhone, strEmail)
        If blnValidated = True Then
            Validate_Passenger_Login(blnValidated, strPassengerLoginID, strPassengerPassword, dtmPassengerDateOfBirth)
            intState = cboStates.SelectedValue
        End If

        If blnValidated = True Then
            Update_Passenger(strFirstName, strLastName, strAddress, strCity, strZip, strPhone, strEmail, intState, strPassengerLoginID, strPassengerPassword, dtmPassengerDateOfBirth)
        End If
    End Sub

    Private Sub Validate_Passenger_Info(ByRef blnValidated As Boolean, ByRef strFirstName As String, ByRef strLastName As String, ByRef strAddress As String, ByRef strCity As String, ByRef strZip As String, ByRef strPhone As String, ByRef strEmail As String)

        Validate_FirstName(blnValidated, strFirstName)
        If blnValidated = True Then
            Validate_LastName(blnValidated, strLastName)
            If blnValidated = True Then
                Validate_Address(blnValidated, strAddress)
                If blnValidated = True Then
                    Validate_City(blnValidated, strCity)
                    If blnValidated = True Then
                        Validate_Zip(blnValidated, strZip)
                        If blnValidated = True Then
                            Validate_PhoneNumber(blnValidated, strPhone)
                            If blnValidated = True Then
                                Validate_Email(blnValidated, strEmail)
                            End If
                        End If
                    End If
                End If
            End If
        End If


    End Sub

    Private Sub Validate_Passenger_Login(ByRef blnValidated As Boolean, ByRef strPassengerLoginID As String, ByRef strPassengerPassword As String, ByRef dtmPassengerDateOfBirth As Date)
        Validate_Passenger_UserID(blnValidated, strPassengerLoginID)
        If blnValidated = True Then
            Validate_Passenger_Password(blnValidated, strPassengerPassword)
            If blnValidated = True Then
                Validate_Passenger_DateOfBirth(blnValidated, dtmPassengerDateOfBirth)
            End If
        End If
    End Sub

    Private Sub Validate_Passenger_UserID(ByRef blnValidated As Boolean, ByRef strPassengerLoginID As String)
        If txtPassengerLoginID.Text = String.Empty Then
            blnValidated = False
            MessageBox.Show("Please enter a User Name.")
            txtPassengerLoginID.Focus()
        Else
            blnValidated = True
            strPassengerLoginID = txtPassengerLoginID.Text
        End If
    End Sub

    Private Sub Validate_Passenger_Password(ByRef blnValidated As Boolean, ByRef strPassengerPassword As String)
        If txtPassengerPassword.Text = String.Empty Then
            blnValidated = False
            MessageBox.Show("Please enter a Password.")
            txtPassengerPassword.Focus()
        Else
            blnValidated = True
            strPassengerPassword = txtPassengerPassword.Text
        End If
    End Sub

    Private Sub Validate_Passenger_DateOfBirth(ByRef blnValidated As Boolean, ByRef dtmPassengerDateOfBirth As Date)
        If Date.TryParse(txtPassengerDoB.Text, dtmPassengerDateOfBirth) = True Then
            blnValidated = True
        Else
            blnValidated = False
            MessageBox.Show("Please enter a valid date of Birth")
            txtPassengerDoB.Focus()
        End If
    End Sub
    Private Sub Validate_FirstName(ByRef blnValidated As Boolean, ByRef strFirstName As String)

        If txtFirstName.Text = String.Empty Then
            blnValidated = False
            MessageBox.Show("Please enter Passenger First Name.")
            txtFirstName.Focus()
        Else
            blnValidated = True
            strFirstName = txtFirstName.Text
        End If
    End Sub

    Private Sub Validate_Address(ByRef blnValidated As Boolean, ByRef strAddress As String)
        If txtAddress.Text = String.Empty Then
            blnValidated = False
            MessageBox.Show("Please enter Passenger Address.")
            txtAddress.Focus()
        Else
            blnValidated = True
            strAddress = txtAddress.Text
        End If
    End Sub



    Private Sub Validate_LastName(ByRef blnValidated As Boolean, ByRef strLastName As String)
        If txtLastName.Text = String.Empty Then
            blnValidated = False
            MessageBox.Show("Please enter Passenger Last Name.")
            txtLastName.Focus()
        Else
            blnValidated = True
            strLastName = txtLastName.Text
        End If
    End Sub

    Private Sub Validate_City(ByRef blnValidated As Boolean, ByRef strCity As String)
        If txtCity.Text = String.Empty Then
            blnValidated = False
            MessageBox.Show("Please enter Passenger City.")
            txtCity.Focus()
        Else
            blnValidated = True
            strCity = txtCity.Text
        End If
    End Sub

    Private Sub Validate_Zip(ByRef blnValidated As Boolean, ByRef strZip As String)
        If txtZip.Text = String.Empty Then
            blnValidated = False
            MessageBox.Show("Please enter Passenger Zip Code.")
            txtZip.Focus()
        Else
            blnValidated = True
            strZip = txtZip.Text
        End If
    End Sub

    Private Sub Validate_PhoneNumber(ByRef blnValidated As Boolean, ByRef strPhone As String)
        If txtPhoneNumber.Text = String.Empty Then
            blnValidated = False
            MessageBox.Show("Please enter Passenger Phone Number.")
            txtPhoneNumber.Focus()
        Else
            blnValidated = True
            strPhone = txtPhoneNumber.Text
        End If
    End Sub

    Private Sub Validate_Email(ByRef blnValidated As Boolean, ByRef strEmail As String)
        If txtEmail.Text = String.Empty Then
            blnValidated = False
            MessageBox.Show("Please enter Passenger Email Address.")
            txtEmail.Focus()
        Else
            strEmail = txtEmail.Text
            If strEmail.IndexOf("@", 0) = -1 Then
                blnValidated = False
                MessageBox.Show("Please enter a valid Email Address.")
                txtEmail.Clear()
                txtEmail.Focus()
            Else
                blnValidated = True
            End If
        End If
    End Sub

    Private Sub Update_Passenger(ByVal strFirstName As String, ByVal strLastName As String, ByVal strAddress As String, ByVal strCity As String, ByVal strZip As String, ByVal strPhone As String, ByVal strEmail As String, ByVal intState As Integer, ByVal strPassengerLoginID As String, ByVal strPassengerPassword As String, ByVal dtmPassengerDateOfBirth As Date)
        Dim intRowsAffected As Integer
        Dim strSelect As String

        Dim cmdUpdatePassenger As New OleDb.OleDbCommand()
        Dim cmdUpdate As OleDb.OleDbCommand

        Try





            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show(Me, "Database connection error." & vbNewLine &
                                        "The application will now close.",
                                        Me.Text + " Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error)

                Me.Close()

            End If

            cmdUpdatePassenger.CommandText = "EXECUTE uspUpdatePassenger '" & intCustomerID & "','" & strFirstName & "','" & strLastName & "','" & strAddress & "','" & strCity & "','" & intState & "','" & strZip & "','" & strPhone & "','" & strEmail & "','" & strPassengerLoginID & "','" & strPassengerPassword & "','" & dtmPassengerDateOfBirth & "'"
            cmdUpdatePassenger.CommandType = CommandType.StoredProcedure

            cmdUpdatePassenger = New OleDb.OleDbCommand(cmdUpdatePassenger.CommandText, m_conAdministrator)

            intRowsAffected = cmdUpdatePassenger.ExecuteNonQuery()

            If intRowsAffected = 1 Then
                MessageBox.Show("Update successful")
            Else
                MessageBox.Show("Update Failed")
            End If

            CloseDatabaseConnection()

            Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub btnAddExit_Click(sender As Object, e As EventArgs) Handles btnAddExit.Click
        Close()
    End Sub
End Class