Public Class frmAdminMainMenu
    Private Sub btnManagePilots_Click(sender As Object, e As EventArgs) Handles btnManagePilots.Click
        Dim frmManagePilotsDisplay As New frmManagePilots
        frmManagePilotsDisplay.ShowDialog()
    End Sub

    Private Sub btnManageAttendants_Click(sender As Object, e As EventArgs) Handles btnManageAttendants.Click
        Dim frmManageAttendantsDisplay As New frmManageAttendants
        frmManageAttendantsDisplay.ShowDialog()
    End Sub
End Class