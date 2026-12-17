Imports System.Data.SQLite
Public Class frmCustomerSelect

    Private Sub frmCustomerSelect_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strQuery As String = "SELECT intPassengerID, strLastName FROM TPassengers"
            Using command As New SQLiteCommand(strQuery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)

                cboCustomer.DataSource = dataTable
                cboCustomer.DisplayMember = "strLastName"
                cboCustomer.ValueMember = "intPassengerID"
            End Using
        End Using

    End Sub
    Private Sub btnAddCustomer_Click(sender As Object, e As EventArgs) Handles btnAddCustomer.Click
        Dim frmAddCustomerDisplay As New frmCustomerAdd
        frmAddCustomerDisplay.ShowDialog()
    End Sub

    Private Sub btnSelect_Click(sender As Object, e As EventArgs) Handles btnSelect.Click
        Dim frmCustomerMainMenuDisplay As New frmCustomerMainMenu(cboCustomer.SelectedValue)
        'Console.WriteLine(cboCustomer.SelectedValue)
        frmCustomerMainMenuDisplay.ShowDialog()
    End Sub


End Class