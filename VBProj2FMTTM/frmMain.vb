Imports System.Data.SQLite

Public Class frmMain
    Private Sub btnCustomer_Click(sender As Object, e As EventArgs) Handles btnCustomer.Click
        Dim frmPassengerDisplay As New frmPassengerLogin
        frmPassengerDisplay.ShowDialog()
    End Sub

    Private Sub btnStaff_Click(sender As Object, e As EventArgs) Handles btnStaff.Click
        Dim frmEmployeeLoginDisplay As New frmEmployeeLogin
        frmEmployeeLoginDisplay.ShowDialog()
    End Sub

    Private Sub btnStatistics_Click(sender As Object, e As EventArgs) Handles btnStatistics.Click
        Dim frmStatisticsDisplay As New frmStatistics
        frmStatisticsDisplay.ShowDialog()
    End Sub

End Class
