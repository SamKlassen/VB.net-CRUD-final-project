Public Class frmCustomerMain
    Private Sub btnUpdateCustomer_Click(sender As Object, e As EventArgs) Handles btnUpdateCustomer.Click
        Dim frmUpdateCustomer As New frmUpdateCustomer

        frmUpdateCustomer.ShowDialog()

    End Sub

    Private Sub btnAddFlight_Click(sender As Object, e As EventArgs) Handles btnAddFlight.Click
        Dim frmBookFlight As New frmBookFlight

        frmBookFlight.ShowDialog()
    End Sub

    Private Sub btnShowPastFlights_Click(sender As Object, e As EventArgs) Handles btnShowPastFlights.Click
        Dim frmCustomerPastFlights As New frmCustomerPastFlights

        frmCustomerPastFlights.ShowDialog()

    End Sub

    Private Sub btnShowFutureFlights_Click(sender As Object, e As EventArgs) Handles btnShowFutureFlights.Click
        Dim frmCustomerFutureFlights As New frmCustomerFutureFlights

        frmCustomerFutureFlights.ShowDialog()

    End Sub
End Class