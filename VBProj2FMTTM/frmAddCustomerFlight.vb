Imports System.Data.SQLite
Imports System.IO
Public Class frmAddCustomerFlight
    Dim intCustomerID As Integer ' A class variable
    Public Sub New(ByVal intReceivedValue As Integer)
        InitializeComponent()
        intCustomerID = intReceivedValue
    End Sub

    Private Sub frmAddCustomerFlight_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs)
        Dim intNextPrimaryKey As Integer
        Dim intFlightID As Integer
        Dim strSeat As String
        Dim dblFullPrice As Double
        Dim dblpercent As Double

        intFlightID = cboFlights.SelectedValue
        strSeat = txtSeat.Text
        dblFullPrice = 250.0


        If radReserved.Checked Then
            dblFullPrice += 125
        End If

        If rad65.Checked Then
            dblpercent = dblFullPrice * 0.2
            dblFullPrice -= dblpercent
        ElseIf rad5.Checked Then
            dblpercent = dblFullPrice * 0.65
            dblFullPrice -= dblpercent
        ElseIf rad565.Checked Then
            dblFullPrice = dblFullPrice
        End If

        Dim strFlightAmount As String =
                $"Select COUNT(*)
                AS intFlightID
                FROM TFlightPassengers
                intFlightID = " & intFlightID

        Dim strLessthanFlight As String =
                $"Select COUNT(*)
                AS intFlightID
                FROM TFlightPassengers
                intFlightID = " & intFlightID & "HAVING COUNT(intPassengerID) <= 4"

        Dim strGreaterthanFlight As String =
                $"Select COUNT(*)
                AS intFlightID
                FROM TFlightPassengers
                intFlightID = " & intFlightID & "HAVING COUNT(intPassengerID) >= 8"


        Dim TotalMiles As String =
            $"SELECT *
            FROM TFlights
            WHERE intMilesFlown >= 750"


        Dim strMIA As String =
            $"SELECT *
            FROM  TFlightPassengers as TFP JOIN TFlights as TF
            WHERE TF.intToAirportID = 2"

        Dim strAirbus As String =
            $"SELECT *
            FROM  TFlightPassengers as TFP JOIN TFlights as TF JOIN TPlanes as TP
            WHERE TP.intPlaneTypeID = 1"

        Dim strBoeing As String =
            $"SELECT *
            FROM  TFlightPassengers as TFP JOIN TFlights as TF JOIN TPlanes as TP
            WHERE TP.intPlaneTypeID = 2"

        Dim strFlightCount As String =
            $"Select COUNT(*)
            AS intPassengerID
            from TFlightPassengers
            Where intpassengerid = " & intCustomerID

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strKeyQuery As String = "SELECT MAX(intFlightPassengerID) + 1 FROM TFlightPassengers"
            Using command As New SQLiteCommand(strKeyQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    intNextPrimaryKey = reader.GetInt32(0)
                End Using
            End Using

            Dim strInsertQuery As String =
           $"INSERT INTO TFlightPassengers VALUES ({intNextPrimaryKey}, {intFlightID}, {intCustomerID}, '{strSeat}', {dblFullPrice})"
            Using command As New SQLiteCommand(strInsertQuery, conn)
                command.ExecuteNonQuery()
            End Using

        End Using

    End Sub

    Private Sub cboFlights_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFlights.SelectedIndexChanged
        radReserved.Enabled = True
        radDesign.Enabled = True
        rad65.Enabled = True
        rad565.Enabled = True
        rad5.Enabled = True
    End Sub

End Class