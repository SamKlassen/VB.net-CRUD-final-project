Public Class frmAdminManagePilots
    Private Sub btnAddPilot_Click(sender As Object, e As EventArgs) Handles btnAddPilot.Click
        Dim frmAdminPilotAdd As New frmAdminPilotAdd
        frmAdminPilotAdd.ShowDialog()
    End Sub

    Private Sub btnDeletePilot_Click(sender As Object, e As EventArgs) Handles btnDeletePilot.Click
        Dim frmAdminPilotDelete As New frmAdminPilotDelete
        frmAdminPilotDelete.ShowDialog()

    End Sub

    Private Sub btnAddPilotToFlight_Click(sender As Object, e As EventArgs) Handles btnAddPilotToFlight.Click
        Dim frmAdminPilotFlightAdd As New frmAdminPilotFlightAdd
        frmAdminPilotFlightAdd.ShowDialog()

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub
End Class