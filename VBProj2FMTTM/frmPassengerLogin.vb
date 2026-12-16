Public Class frmPassengerLogin
    Private Sub btnNewPass_Click(sender As Object, e As EventArgs) Handles btnNewPass.Click
        Dim frmAddCustomerDisplay As New frmCustomerAdd
        frmAddCustomerDisplay.ShowDialog()
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click



        Dim frmDEBUGPassengerSelect As New frmCustomerSelect
        frmDEBUGPassengerSelect.ShowDialog() 'Debug, replace later
    End Sub
End Class