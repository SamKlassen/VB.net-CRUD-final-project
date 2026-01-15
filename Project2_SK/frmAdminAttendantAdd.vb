Public Class frmAdminAttendantAdd
    Private Sub btnAddExit_Click(sender As Object, e As EventArgs) Handles btnAddExit.Click
        Close()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim strFirstName As String
        Dim strLastName As String
        Dim strEmployeeID As String
        Dim strDateOfHire As Date
        Dim dtmDateOfTermination As Date
        Dim strEmployeeLoginID As String
        Dim strEmployeePassword As String



        Dim blnValidated As Boolean = False

        Validate_Attendant_Info(blnValidated, strFirstName, strLastName, strEmployeeID, strDateOfHire, dtmDateOfTermination)
        If blnValidated = True Then
            Validate_Employee_Login(blnValidated, strEmployeeLoginID, strEmployeePassword)
        End If


        If blnValidated = True Then
            Add_Attendant(strFirstName, strLastName, strEmployeeID, strDateOfHire, dtmDateOfTermination, strEmployeeLoginID, strEmployeePassword)
        End If
    End Sub

    Private Sub Validate_Attendant_Info(ByRef blnValidated As Boolean, ByRef strFirstName As String, ByRef strLastName As String, ByRef strEmployeeID As String, ByRef strDateOfHire As Date, ByRef dtmDateOfTermination As Date)

        Validate_FirstName(blnValidated, strFirstName)
        If blnValidated = True Then
            Validate_LastName(blnValidated, strLastName)
            If blnValidated = True Then
                Validate_EmployeeID(blnValidated, strEmployeeID)
                If blnValidated = True Then
                    Validate_DateOfHire(blnValidated, strDateOfHire)
                    If blnValidated = True Then
                        Validate_DateOfTermination(blnValidated, dtmDateOfTermination)
                    End If
                End If
            End If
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
    Private Sub Validate_FirstName(ByRef blnValidated As Boolean, ByRef strFirstName As String)

        If txtFirstName.Text = String.Empty Then
            blnValidated = False
            MessageBox.Show("Please enter Attendant First Name.")
            txtFirstName.Focus()
        Else
            blnValidated = True
            strFirstName = txtFirstName.Text
        End If
    End Sub

    Private Sub Validate_EmployeeID(ByRef blnValidated As Boolean, ByRef strEmployeeID As String)
        If txtEmployeeID.Text = String.Empty Then
            blnValidated = False
            MessageBox.Show("Please enter Attendant Employee ID.")
            txtEmployeeID.Focus()
        Else
            blnValidated = True
            strEmployeeID = txtEmployeeID.Text
        End If
    End Sub



    Private Sub Validate_LastName(ByRef blnValidated As Boolean, ByRef strLastName As String)
        If txtLastName.Text = String.Empty Then
            blnValidated = False
            MessageBox.Show("Please enter Attendant Last Name.")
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

    Private Sub Add_Attendant(ByVal strFirstName As String, ByVal strLastName As String, ByRef strEmployeeID As String, ByRef dtmDateOfHire As String, ByRef dtmDateOfTermination As String, ByVal strEmployeeLoginID As String, ByVal strEmployeePassword As String)

        Dim strSelect As String
        Dim strInsert As String

        Dim intPKIDAttendant As Integer
        Dim intPKIDEmployee As Integer
        Dim cmdAddAttendant As New OleDb.OleDbCommand()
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

            cmdAddAttendant.CommandText = "EXECUTE uspAddAttendant '" & intPKIDAttendant & "','" & intPKIDEmployee & "','" & strFirstName & "','" & strLastName & "','" & strEmployeeID & "','" & dtmDateOfHire & "','" & dtmDateOfTermination & "','" & strEmployeeLoginID & "','" & strEmployeePassword & "'"
            cmdAddAttendant.CommandType = CommandType.StoredProcedure

            cmdAddAttendant = New OleDb.OleDbCommand(cmdAddAttendant.CommandText, m_conAdministrator)

            intRowsAffected = cmdAddAttendant.ExecuteNonQuery()

            CloseDatabaseConnection()

            If intRowsAffected > 0 Then
                MessageBox.Show("Insert successful. Attendant " & strLastName & " has been added.")

            Else
                MessageBox.Show("Insert failed")

            End If

            Close()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try


    End Sub
End Class