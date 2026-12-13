Imports System.Data.SQLite

Public Class frmAddPilots
    Private Sub frmAddPilots_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strQuery As String = "SELECT intPilotRoleID, strPilotRole FROM TPilotRoles"
            Using command As New SQLiteCommand(strQuery, conn)
                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)

                cboRole.DataSource = dataTable
                cboRole.DisplayMember = "strPilotRole"
                cboRole.ValueMember = "intPilotRoleID"
            End Using
        End Using
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim intNextPrimaryKey As Integer
        Dim intPilotStaffID As Integer
        Dim strFirstName As String
        Dim strLastName As String
        Dim strEmployeeID As Integer
        Dim strHireDate As String
        Dim strTerminationDate As String
        Dim strLicenseDate As String
        Dim intPilotRole As Integer
        Dim strUserID As String
        Dim strPass As String

        strFirstName = txtFirstName.Text
        strLastName = txtLastName.Text
        strEmployeeID = txtEmployeeID.Text
        strHireDate = txtDateOfHire.Text
        strTerminationDate = txtDateofTermination.Text
        strLicenseDate = txtDateofLicense.Text
        intPilotRole = cboRole.SelectedValue
        strUserID = txtUserID.Text
        strPass = txtPassword.Text

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strKeyQuery As String = "SELECT MAX(intPilotID) + 1 FROM TPilots"
            Using command As New SQLiteCommand(strKeyQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    intNextPrimaryKey = reader.GetInt32(0)
                End Using
            End Using

            Dim strInsertQuery As String =
            $"INSERT INTO TPilots VALUES ({intNextPrimaryKey}, '{strFirstName}', '{strLastName}', '{strEmployeeID}', '{strHireDate}', '{strTerminationDate}',  '{strLicenseDate}', {intPilotRole})"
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
                    intPilotStaffID = reader.GetInt32(0)
                End Using
            End Using

            Dim strInsertQuery As String =
            $"INSERT INTO TStaff VALUES ({intPilotStaffID}, '{strUserID}', '{strPass}', 'Pilot', {intNextPrimaryKey})"
            Using command As New SQLiteCommand(strInsertQuery, conn)
                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub
End Class