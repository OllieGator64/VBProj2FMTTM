Public Class frmDEBUGStaffMainMenu
    'This whole form is a debug form
    Private Sub btnPilot_Click(sender As Object, e As EventArgs) Handles btnPilot.Click
        Dim frmPilotSelectDisplay As New frmPilotSelect
        frmPilotSelectDisplay.ShowDialog()
    End Sub

    Private Sub btnAttendant_Click(sender As Object, e As EventArgs) Handles btnAttendant.Click
        Dim frmAttendantSelectDisplay As New frmAttendantSelect
        frmAttendantSelectDisplay.ShowDialog()
    End Sub

    Private Sub btnAdmin_Click(sender As Object, e As EventArgs) Handles btnAdmin.Click
        Dim frmAdminMainDisplay As New frmAdminMainMenu
        frmAdminMainDisplay.ShowDialog()
    End Sub
End Class