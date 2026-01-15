Public Class frmPilotUpdate

    Private Sub frmPilotUpdate_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim strSelect As String = ""
        Dim strName As String = ""
        Dim cmdSelect As OleDb.OleDbCommand ' this will be used for our Select statement
        Dim drSourceTable As OleDb.OleDbDataReader ' this will be where our data is retrieved to
        Dim dtR As DataTable = New DataTable ' this is the table we will load from our reader

        Try
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show(Me, "Database connection error." & vbNewLine &
                               "The application will now close.", Me.Text + " Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
            End If
            strSelect = "SELECT intPilotRoleID, strPilotRole FROM TPilotRoles"

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader
            dtR.Load(drSourceTable)

            cboPilotRoles.ValueMember = "intPilotRoleID"
            cboPilotRoles.DisplayMember = "strPilotRole"
            cboPilotRoles.DataSource = dtR

            drSourceTable.Close()

            strSelect = "SELECT
                            intPilotID,
                            strFirstName,
                            strLastName,
                            strEmployeeID,
                            dtmDateOfHire,
                            dtmDateOfTermination,
                            dtmDateOfLicense,
                            intPilotRoleID,
                            strEmployeePassword,
                            strEmployeeLoginID,
                            TPilots.intEmployeeID
                            FROM
                            TPilots JOIN TEmployees
                            on TPilots.intEmployeeID = TEmployees.intEmployeeID
                            WHERE
                            intPilotID = " & intPilotID

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader

            drSourceTable.Read()

            txtFirstName.Text = drSourceTable("strFirstName")
            txtLastName.Text = drSourceTable("strLastName")
            txtEmployeeID.Text = drSourceTable("strEmployeeID")
            txtDateOfHire.Text = drSourceTable("dtmDateofHire")
            txtDateOfTermination.Text = drSourceTable("dtmDateofTermination")
            txtDateOfLicense.Text = drSourceTable("dtmDateofLicense")
            cboPilotRoles.SelectedValue = drSourceTable("intPilotRoleID")
            txtEmployeeLoginID.Text = drSourceTable("strEmployeeLoginID")
            txtEmployeePassword.Text = drSourceTable("strEmployeePassword")
            intEmployeeID = drSourceTable("intEmployeeID")

            CloseDatabaseConnection()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnAddExit_Click(sender As Object, e As EventArgs) Handles btnAddExit.Click
        Close()
    End Sub

    Private Sub btnUpdateSubmit_Click(sender As Object, e As EventArgs) Handles btnUpdateSubmit.Click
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

        Validate_Pilot_Info(blnValidated, strFirstName, strLastName, strEmployeeID, strDateOfHire, dtmDateOfTermination, strDateOfLicense)
        If blnValidated = True Then
            Validate_Employee_Login(blnValidated, strEmployeeLoginID, strEmployeePassword)
        End If

        intPilotRoleID = cboPilotRoles.SelectedValue

        If blnValidated = True Then
            Update_Pilot(strFirstName, strLastName, strEmployeeID, strDateOfHire, dtmDateOfTermination, strDateOfLicense, intPilotRoleID, strEmployeeLoginID, strEmployeePassword)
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

    Private Sub Validate_Pilot_Info(ByRef blnValidated As Boolean, ByRef strFirstName As String, ByRef strLastName As String, ByRef strEmployeeID As String, ByRef strDateOfHire As Date, ByRef dtmDateOfTermination As Date, ByRef strDateOfLicense As Date)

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



    Private Sub Update_Pilot(ByVal strFirstName As String, ByVal strLastName As String, ByRef strEmployeeID As String, ByRef dtmDateOfHire As String, ByRef dtmDateOfTermination As String, ByRef dtmDateOfLicense As String, ByRef intPilotRoleID As Integer, ByVal strEmployeeLoginID As String, ByVal strEmployeePassword As String)
        Dim intRowsAffected As Integer
        Dim strSelect As String

        Dim cmdUpdatePilot As New OleDb.OleDbCommand()
        Dim cmdUpdate As OleDb.OleDbCommand

        Try





            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show(Me, "Database connection error." & vbNewLine &
                                        "The application will now close.",
                                        Me.Text + " Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error)

                Me.Close()

            End If


            cmdUpdatePilot.CommandText = "EXECUTE uspUpdatePilot '" & intPilotID & "','" & strFirstName & "','" & strLastName & "','" & strEmployeeID & "','" & dtmDateOfHire & "','" & dtmDateOfTermination & "','" & dtmDateOfLicense & "','" & intPilotRoleID & "','" & intEmployeeID & "','" & strEmployeeLoginID & "','" & strEmployeePassword & "'"
            cmdUpdatePilot.CommandType = CommandType.StoredProcedure

            cmdUpdatePilot = New OleDb.OleDbCommand(cmdUpdatePilot.CommandText, m_conAdministrator)

            intRowsAffected = cmdUpdatePilot.ExecuteNonQuery()

            If intRowsAffected = 2 Then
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
End Class