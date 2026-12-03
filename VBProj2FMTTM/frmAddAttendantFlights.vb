Imports System.Data.SQLite

Public Class frmAddAttendantFlights
    Private Sub frmAddAttendantFlights_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strQuery As String = "SELECT intFlightID, strFlightNumber FROM TFlights"
            Using command As New SQLiteCommand(strQuery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)

                cboFlights.DataSource = dataTable
                cboFlights.DisplayMember = "strFlightNumber"
                cboFlights.ValueMember = "intFlightID"
            End Using
        End Using
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strQuery As String = "SELECT strLastName FROM TAttendants"
            Using command As New SQLiteCommand(strQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    While reader.Read()
                        Dim strLastName As String = reader.GetString(0)
                        cboAttendants.Items.Add(strLastName)
                    End While
                End Using
            End Using
        End Using
    End Sub
End Class