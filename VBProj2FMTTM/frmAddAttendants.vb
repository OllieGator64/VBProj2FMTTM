Imports System.Data.SQLite

Public Class frmAddAttendants
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim intNextPrimaryKey As Integer
        Dim strFirstName As String
        Dim strLastName As String
        Dim strEmployeeID As Integer
        Dim strHireDate As String
        Dim strTerminationDate As String
        Dim strUserID As String
        Dim strPass As String

        strFirstName = txtFirstName.Text
        strLastName = txtLastName.Text
        strEmployeeID = txtEmployeeID.Text
        strHireDate = txtDateOfHire.Text
        strTerminationDate = txtDateofTermination.Text
        strUserID = txtUserID.Text
        strPass = txtPassword.Text
        Dim intAttendantStaffID As Integer

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strKeyQuery As String = "SELECT MAX(intAttendantID) + 1 FROM TAttendants"
            Using command As New SQLiteCommand(strKeyQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    intNextPrimaryKey = reader.GetInt32(0)
                End Using
            End Using

            Dim strInsertQuery As String =
            $"INSERT INTO TAttendants VALUES ({intNextPrimaryKey}, '{strFirstName}', '{strLastName}', '{strEmployeeID}', '{strHireDate}', '{strTerminationDate}')"
            Using command As New SQLiteCommand(strInsertQuery, conn)
                command.ExecuteNonQuery()
            End Using
        End Using
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strKeyQuery As String = "SELECT MAX(intStaffID) + 1 FROM TStaff"
            Using command As New SQLiteCommand(strKeyQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    intAttendantStaffID = reader.GetInt32(0)
                End Using
            End Using

            Dim strInsertQuery As String =
            $"INSERT INTO TStaff VALUES ({intAttendantStaffID}, '{strUserID}', '{strPass}', 'Attendant', {intNextPrimaryKey})"
            Using command As New SQLiteCommand(strInsertQuery, conn)
                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub
End Class