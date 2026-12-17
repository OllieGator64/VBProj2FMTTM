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

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim intNextPrimaryKey As Integer
        Dim intFlightID As Integer
        Dim strSeat As String
        Dim dblFullPrice As Double
        Dim dblpercent As Double

        intFlightID = cboFlights.SelectedValue
        strSeat = txtSeat.Text
        dblFullPrice = 250.0

        Dim intTotalMiles As Integer

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strKeyQuery As String = "SELECT intMilesFlown FROM TFlights WHERE " & intFlightID
            Using command As New SQLiteCommand(strKeyQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    intTotalMiles = reader.GetInt32(0)
                End Using
            End Using
        End Using

        Dim strFlightAmount As String =
                $"Select COUNT(*)
                AS intFlightID
                FROM TFlightPassengers
                WHERE intFlightID = " & intFlightID

        Dim intFlightAmount As Integer

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strKeyQuery As String = "Select COUNT(*) AS intFlightID FROM TFlightPassengers WHERE intFlightID = " & intFlightID
            Using command As New SQLiteCommand(strKeyQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    intFlightAmount = reader.GetInt32(0)
                End Using
            End Using
        End Using


        Dim strMIA As String =
            $"SELECT *
            FROM  TFlightPassengers as TFP JOIN TFlights as TF
            WHERE TF.intToAirportID = 2"

        Dim intLand As Integer

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strKeyQuery As String = "SELECT TF.intToAirportID FROM TFlightPassengers as TFP JOIN TFlights as TF WHERE TF.intFlightID = " & intFlightID
            Using command As New SQLiteCommand(strKeyQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    intLand = reader.GetInt32(0)
                End Using
            End Using
        End Using


        Dim strPlaneType As String =
            $"SELECT *
            FROM  TFlightPassengers as TFP JOIN TFlights as TF JOIN TPlanes as TP
            WHERE TF.IntFlightID = " & intFlightID

        Dim intPlaneType

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strKeyQuery As String = "SELECT * FROM  TFlightPassengers as TFP JOIN TFlights as TF JOIN TPlanes as TP WHERE TF.IntFlightID = " & intFlightID
            Using command As New SQLiteCommand(strKeyQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    intPlaneType = reader.GetInt32(0)
                End Using
            End Using
        End Using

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

        Dim intFlightCount As Integer

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Dim strKeyQuery As String = "Select COUNT(*) AS intPassengerID from TFlightPassengers WHERE intPassengerID = " & intCustomerID
            Using command As New SQLiteCommand(strKeyQuery, conn)
                Using reader As SQLiteDataReader = command.ExecuteReader()
                    reader.Read()
                    intFlightCount = reader.GetInt32(0)
                End Using
            End Using
        End Using

        If intTotalMiles >= 750 Then
            dblFullPrice = dblFullPrice + 50
        End If

        If intFlightAmount >= 8 Then
            dblFullPrice += 100
        ElseIf intFlightAmount <= 4 Then
            dblFullPrice -= 50
        End If

        If intPlaneType = -1 Then
            dblFullPrice += 35
        ElseIf intPlaneType = 2 Then
            dblFullPrice -= 25
        End If

        If intLand = 2 Then
            dblFullPrice += 15
        End If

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

        If intFlightCount >= 10 Then
            dblpercent = dblFullPrice * 0.2
            dblFullPrice -= dblpercent
        ElseIf intFlightCount >= 5 Then
            dblpercent = dblFullPrice * 0.1
            dblFullPrice -= dblpercent
        End If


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