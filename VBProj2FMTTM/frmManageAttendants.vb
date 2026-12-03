Public Class frmManageAttendants
    Private Sub btnAddAttendant_Click(sender As Object, e As EventArgs) Handles btnAddAttendant.Click
        Dim frmAddAttendantDisplay As New frmAddAttendants
        frmAddAttendantDisplay.ShowDialog()
    End Sub

    Private Sub btnAddAttendantFlights_Click(sender As Object, e As EventArgs) Handles btnAddAttendantFlights.Click
        Dim frmAddAttendantsFlightsDisplay As New frmAddAttendantFlights
        frmAddAttendantsFlightsDisplay.ShowDialog()
    End Sub
End Class