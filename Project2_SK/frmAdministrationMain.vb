Public Class frmAdministrationMain
    Private Sub btnManageAttendants_Click(sender As Object, e As EventArgs) Handles btnManageAttendants.Click
        Dim frmAdminManageAttendants As New frmAdminManageAttendants
        frmAdminManageAttendants.ShowDialog()
    End Sub

    Private Sub btnManagePilots_Click(sender As Object, e As EventArgs) Handles btnManagePilots.Click
        Dim frmAdminManagePilots As New frmAdminManagePilots
        frmAdminManagePilots.ShowDialog()

    End Sub

    Private Sub btnFlyMe2TheMoonStats_Click(sender As Object, e As EventArgs) Handles btnFlyMe2TheMoonStats.Click
        Dim frmAdminStatistics As New frmAdminStatistics
        frmAdminStatistics.ShowDialog()

    End Sub

    Private Sub btnCreateFutureFlights_Click(sender As Object, e As EventArgs) Handles btnCreateFutureFlights.Click
        Dim frmAdminCreateFutureFlights As New frmAdminCreateFutureFlights
        frmAdminCreateFutureFlights.ShowDialog()
    End Sub
End Class