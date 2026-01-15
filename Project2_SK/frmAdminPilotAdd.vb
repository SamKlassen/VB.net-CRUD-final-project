Public Class frmAdminPilotAdd
    Private Sub frmAdminPilotAdd_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim strSelect As String = ""
            Dim cmdSelect As OleDb.OleDbCommand
            Dim drSourceTable As OleDb.OleDbDataReader
            Dim dtR As DataTable = New DataTable

            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show(Me, "Database Connection Error." & vbNewLine &
                                "The application will now close.", Me.Text + " Error",
                                 MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()

            End If

            strSelect = "SELECT intPilotRoleID
                                ,strPilotRole
                         FROM TPilotRoles"

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader
            dtR.Load(drSourceTable)

            cboPilotRoles.ValueMember = "intPilotRoleID"
            cboPilotRoles.DisplayMember = "strPilotRole"
            cboPilotRoles.DataSource = dtR

            drSourceTable.Close()
            CloseDatabaseConnection()


        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnAddExit_Click(sender As Object, e As EventArgs) Handles btnAddExit.Click
        Close()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim strFirstName As String
        Dim strLastName As String
        Dim strEmployeeID As String
        Dim strDateOfHire As Date
        Dim dtmDateOfTermination As Date
        Dim strDateOfLicense As Date
        Dim intPilotRoleID As Integer
        Dim strEmployeeLoginID As String
        Dim strEmployeePassword As String

        Dim blnValidated As Boolean = False

        Validate_Passenger_Info(blnValidated, strFirstName, strLastName, strEmployeeID, strDateOfHire, dtmDateOfTermination, strDateOfLicense)
        If blnValidated = True Then
            Validate_Employee_Login(blnValidated, strEmployeeLoginID, strEmployeePassword)
        End If

        intPilotRoleID = cboPilotRoles.SelectedValue

        If blnValidated = True Then
            Add_Pilot(strFirstName, strLastName, strEmployeeID, strDateOfHire, dtmDateOfTermination, strDateOfLicense, intPilotRoleID, strEmployeeLoginID, strEmployeePassword)
        End If
    End Sub
    Private Sub Validate_Employee_Login(ByRef blnValidated As Boolean, ByRef strEmployeeLoginID As String, ByRef strEmployeePassword As String)
        Validate_Employee_UserID(blnValidated, strEmployeeLoginID)
        If blnValidated = True Then
            Validate_Employee_Password(blnValidated, strEmployeePassword)
        End If

    End Sub

    Private Sub Validate_Employee_UserID(ByRef blnValidated As Boolean, ByRef strEmployeeLoginID As String)
        If txtEmployeeLoginID.Text = String.Empty Then
            blnValidated = False
            MessageBox.Show("Please enter a User Name.")
            txtEmployeeLoginID.Focus()
        Else
            blnValidated = True
            strEmployeeLoginID = txtEmployeeLoginID.Text
        End If
    End Sub

    Private Sub Validate_Employee_Password(ByRef blnValidated As Boolean, ByRef strEmployeePassword As String)
        If txtEmployeePassword.Text = String.Empty Then
            blnValidated = False
            MessageBox.Show("Please enter a Password.")
            txtEmployeePassword.Focus()
        Else
            blnValidated = True
            strEmployeePassword = txtEmployeePassword.Text
        End If
    End Sub
    Private Sub Validate_Passenger_Info(ByRef blnValidated As Boolean, ByRef strFirstName As String, ByRef strLastName As String, ByRef strEmployeeID As String, ByRef strDateOfHire As Date, ByRef dtmDateOfTermination As Date, ByRef strDateOfLicense As Date)

        Validate_FirstName(blnValidated, strFirstName)
        If blnValidated = True Then
            Validate_LastName(blnValidated, strLastName)
            If blnValidated = True Then
                Validate_EmployeeID(blnValidated, strEmployeeID)
                If blnValidated = True Then
                    Validate_DateOfHire(blnValidated, strDateOfHire)
                    If blnValidated = True Then
                        Validate_DateOfTermination(blnValidated, dtmDateOfTermination)
                        If blnValidated = True Then
                            Validate_DateOfLicense(blnValidated, strDateOfLicense)
                        End If
                    End If
                End If
            End If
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

    Private Sub Validate_EmployeeID(ByRef blnValidated As Boolean, ByRef strEmployeeID As String)
        If txtEmployeeID.Text = String.Empty Then
            blnValidated = False
            MessageBox.Show("Please enter Pilot Employee ID.")
            txtEmployeeID.Focus()
        Else
            blnValidated = True
            strEmployeeID = txtEmployeeID.Text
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

    Private Sub Validate_DateOfHire(ByRef blnValidated As Boolean, ByRef dtmDateOfHire As Date)
        If Date.TryParse(txtDateOfHire.Text, dtmDateOfHire) = True Then
            blnValidated = True
        Else
            blnValidated = False
            MessageBox.Show("Please enter a valid date of Hire")
            txtDateOfHire.Focus()
        End If
    End Sub

    Private Sub Validate_DateOfTermination(ByRef blnValidated As Boolean, ByRef dtmDateOfTermination As Date)

        If Date.TryParse(txtDateOfTermination.Text, dtmDateOfTermination) = True Then
            blnValidated = True
        Else
            blnValidated = False
            MessageBox.Show("Please enter a valid date of termination")
            txtDateOfTermination.Focus()
        End If


    End Sub

    Private Sub Validate_DateOfLicense(ByRef blnValidated As Boolean, ByRef dtmDateOfLicense As Date)
        If Date.TryParse(txtDateOfLicense.Text, dtmDateOfLicense) = True Then
            blnValidated = True
        Else
            blnValidated = False
            MessageBox.Show("Please enter a valid date of Licensure")
            txtDateOfLicense.Focus()
        End If
    End Sub



    Private Sub Add_Pilot(ByVal strFirstName As String, ByVal strLastName As String, ByRef strEmployeeID As String, ByRef dtmDateOfHire As String, ByRef dtmDateOfTermination As String, ByRef dtmDateOfLicense As String, ByRef intPilotRoleID As Integer, ByVal strEmployeeLoginID As String, ByVal strEmployeePassword As String)

        Dim strSelect As String
        Dim strInsert As String

        Dim intPKIDPilot As Integer
        Dim intPKIDEmployee As Integer
        Dim cmdAddPilot As New OleDb.OleDbCommand()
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

            cmdAddPilot.CommandText = "EXECUTE uspAddPilot '" & intPKIDPilot & "','" & intPKIDEmployee & "','" & strFirstName & "','" & strLastName & "','" & strEmployeeID & "','" & dtmDateOfHire & "','" & dtmDateOfTermination & "','" & dtmDateOfLicense & "','" & intPilotRoleID & "','" & strEmployeeLoginID & "','" & strEmployeePassword & "'"
            cmdAddPilot.CommandType = CommandType.StoredProcedure

            cmdAddPilot = New OleDb.OleDbCommand(cmdAddPilot.CommandText, m_conAdministrator)

            intRowsAffected = cmdAddPilot.ExecuteNonQuery()

            CloseDatabaseConnection()

            If intRowsAffected > 0 Then
                MessageBox.Show("Insert successful. Pilot " & strLastName & " has been added.")

            Else
                MessageBox.Show("Insert failed")

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

        Close()
    End Sub
End Class