Public Class frmAdminManageAttendants
    Private Sub btnAddAttendant_Click(sender As Object, e As EventArgs) Handles btnAddAttendant.Click
        Dim frmAdminAttendantAdd As New frmAdminAttendantAdd
        frmAdminAttendantAdd.ShowDialog()
    End Sub

    Private Sub btnDeleteAttendant_Click(sender As Object, e As EventArgs) Handles btnDeleteAttendant.Click
        Dim frmAdminAttendantDelete As New frmAdminAttendantDelete
        frmAdminAttendantDelete.ShowDialog()
    End Sub

    Private Sub btnAddAttendantToFlights_Click(sender As Object, e As EventArgs) Handles btnAddAttendantToFlights.Click
        Dim frmAdminAttendantFlightAdd As New frmAdminAttendantFlightAdd
        frmAdminAttendantFlightAdd.ShowDialog()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub
End Class