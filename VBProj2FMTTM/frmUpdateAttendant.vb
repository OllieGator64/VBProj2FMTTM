Imports System.Data.SQLite

Public Class frmUpdateAttendant
    Dim intAttendantID As Integer ' A class variable
    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intAttendantID = intReceivedValue
    End Sub
    Private Sub frmUpdateAttendant_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        Dim strFirstName As String
        Dim strLastName As String
        Dim strEmployeeID As Integer
        Dim strHireDate As String
        Dim strTerminationDate As String
        Dim intAttendantsID As Integer

        strFirstName = txtFirstName.Text
        strLastName = txtLastName.Text
        strEmployeeID = txtEmployeeID.Text
        strHireDate = txtDateOfHire.Text
        strTerminationDate = txtDateofTermination.Text
        intAttendantsID = intAttendantID

        Dim strUpdateQuery As String =
            $"UPDATE TAttendants
            SET strFirstName = '{strFirstName}',
            strLastName = '{strLastName}',
            strEmployeeID = '{strEmployeeID}',
            dtmDateOfHire = '{strHireDate}',
            dtmDateOfTermination = '{strTerminationDate}',
            WHERE intAttendantsID = {intAttendantsID}"


        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Using command As New SQLiteCommand(strUpdateQuery, conn)
                command.ExecuteNonQuery()
            End Using

        End Using



        Dim strAttendantUser As String
        Dim strPass As String

        strAttendantUser = txtUserID.Text
        strPass = txtPassword.Text

        Dim strStaffUpdateQuery As String =
            $"UPDATE TStaff
            SET strLoginID = '{strAttendantUser}',
            strPassword = '{strPass}'
            WHERE intEmployeeID = {intAttendantID},
            strEmployeeRole = 'Attendant'"


        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Using command As New SQLiteCommand(strStaffUpdateQuery, conn)
                command.ExecuteNonQuery()
            End Using

        End Using
    End Sub
End Class