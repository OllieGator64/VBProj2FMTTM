Public Class frmManagePilots
    Private Sub btnAddPilot_Click(sender As Object, e As EventArgs) Handles btnAddPilot.Click
        Dim frmAddPilotsDisplay As New frmAddPilots
        frmAddPilotsDisplay.ShowDialog()
    End Sub

    Private Sub btnAddPilotFlights_Click(sender As Object, e As EventArgs) Handles btnAddPilotFlights.Click
        Dim frmAddPilotFlightsDisplay As New frmAddPilotFlights
        frmAddPilotFlightsDisplay.ShowDialog()
    End Sub
End Class