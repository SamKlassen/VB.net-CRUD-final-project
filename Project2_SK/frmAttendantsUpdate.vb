Public Class frmAttendantsUpdate
    Private Sub btnAddExit_Click(sender As Object, e As EventArgs) Handles btnAddExit.Click
        Close()
    End Sub

    Private Sub frmAttendantsUpdate_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim strSelect As String = ""
        Dim strName As String = ""
        Dim cmdSelect As OleDb.OleDbCommand ' this will be used for our Select statement
        Dim drSourceTable As OleDb.OleDbDataReader ' this will be where our data is retrieved to
        Dim dt As DataTable = New DataTable ' this is the table we will load from our reader

        Try
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show(Me, "Database connection error." & vbNewLine &
                               "The application will now close.", Me.Text + " Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
            End If

            strSelect = "Select 
                        intAttendantID,
                        strFirstName,
                        strLastName,
                        strEmployeeID,
                        dtmDateofHire,
                        dtmDateofTermination,
                        strEmployeeLoginID,
                        strEmployeePassword,
                        TAttendants.intEmployeeID
                        FROM
                        TAttendants JOIN TEmployees
                        on TAttendants.intEmployeeID = TEmployees.intEmployeeID
                        WHERE
                        intAttendantID =  " & intAttendantID

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader

            drSourceTable.Read()

            txtFirstName.Text = drSourceTable("strFirstName")
            txtLastName.Text = drSourceTable("strLastName")
            txtEmployeeID.Text = drSourceTable("strEmployeeID")
            txtDateOfHire.Text = drSourceTable("dtmDateofHire")
            txtDateOfTermination.Text = drSourceTable("dtmDateofTermination")
            txtEmployeeLoginID.Text = drSourceTable("strEmployeeLoginID")
            txtEmployeePassword.Text = drSourceTable("strEmployeePassword")
            intEmployeeID = drSourceTable("intEmployeeID")

            CloseDatabaseConnection()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnUpdateSubmit_Click(sender As Object, e As EventArgs) Handles btnUpdateSubmit.Click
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
            Update_Attendant(strFirstName, strLastName, strEmployeeID, strDateOfHire, dtmDateOfTermination, strEmployeeLoginID, strEmployeePassword)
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

    Private Sub Update_Attendant(ByVal strFirstName As String, ByVal strLastName As String, ByRef strEmployeeID As String, ByRef dtmDateOfHire As String, ByRef dtmDateOfTermination As String, ByVal strEmployeeLoginID As String, ByVal strEmployeePassword As String)
        'Dim intRowsAffected As Integer
        'Dim strSelect As String

        'Dim cmdUpdate As OleDb.OleDbCommand

        'Try

        '    If OpenDatabaseConnectionSQLServer() = False Then
        '        MessageBox.Show(Me, "Database connection error." & vbNewLine &
        '                                "The application will now close.",
        '                                Me.Text + " Error",
        '                                MessageBoxButtons.OK, MessageBoxIcon.Error)

        '        Me.Close()

        '    End If

        '    strSelect = "Update TAttendants Set " &
        '                "strFirstName = '" & strFirstName & "', " &
        '                "strLastName = '" & strLastName & "', " &
        '                "strEmployeeID = '" & strEmployeeID & "', " &
        '                "dtmDateofHire = '" & dtmDateOfHire & "', " &
        '                "dtmDateofTermination = '" & dtmDateOfTermination & "'" &
        '                "Where intAttendantID = " & intAttendantID

        '    MessageBox.Show(strSelect)

        '    cmdUpdate = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
        '    intRowsAffected = cmdUpdate.ExecuteNonQuery()
        '    If intRowsAffected = 1 Then
        '        MessageBox.Show("Update successful")
        '    Else
        '        MessageBox.Show("Update Failed")
        '    End If

        '    CloseDatabaseConnection()

        '    Close()
        'Catch ex As Exception
        '    MessageBox.Show(ex.Message)
        'End Try

        Dim intRowsAffected As Integer
        Dim strSelect As String

        Dim cmdUpdateAttendant As New OleDb.OleDbCommand()
        Dim cmdUpdate As OleDb.OleDbCommand

        Try





            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show(Me, "Database connection error." & vbNewLine &
                                        "The application will now close.",
                                        Me.Text + " Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error)

                Me.Close()

            End If


            cmdUpdateAttendant.CommandText = "EXECUTE uspUpdateAttendant '" & intAttendantID & "','" & strFirstName & "','" & strLastName & "','" & strEmployeeID & "','" & dtmDateOfHire & "','" & dtmDateOfTermination & "','" & intEmployeeID & "','" & strEmployeeLoginID & "','" & strEmployeePassword & "'"
            cmdUpdateAttendant.CommandType = CommandType.StoredProcedure

            cmdUpdateAttendant = New OleDb.OleDbCommand(cmdUpdateAttendant.CommandText, m_conAdministrator)

            intRowsAffected = cmdUpdateAttendant.ExecuteNonQuery()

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