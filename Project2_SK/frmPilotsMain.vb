Public Class frmPilotsMain
    Private Sub btnUpdatePilot_Click(sender As Object, e As EventArgs) Handles btnUpdatePilot.Click
        Dim frmPilotUpdate As New frmPilotUpdate

        frmPilotUpdate.ShowDialog()

    End Sub

    Private Sub btnShowPastFlights_Click(sender As Object, e As EventArgs) Handles btnShowPastFlights.Click
        Dim frmPilotPastFlights As New frmPilotPastFlights

        frmPilotPastFlights.ShowDialog()

    End Sub

    Private Sub btnShowFutureFlights_Click(sender As Object, e As EventArgs) Handles btnShowFutureFlights.Click
        Dim frmPilotFutureFlights As New frmPilotFutureFlights

        frmPilotFutureFlights.ShowDialog()

    End Sub
End Class