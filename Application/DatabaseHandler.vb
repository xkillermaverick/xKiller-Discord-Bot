Imports System.IO
Imports System.Net

Module DatabaseHandler
    Private strDatabaseDownloadData, strDatabaseTitle, strDatabasePrefix, strDatabaseRepairData0, strDatabaseRepairData1 As String
    Private intDatabaseFile, intDatabaseRepairData0, intDatabaseRepairData1 As Integer
    Private strRawDatabaseLocal As String()

    Public Sub DownloadDatabase()
        If intServerStatus = 0 Then
            Console.ForegroundColor = ConsoleColor.Yellow
            Console.WriteLine("Downloading the prefix database is disabled due to our servers being unreachable")
            Console.ResetColor()
            Return
        End If
        Console.ForegroundColor = ConsoleColor.Blue
        Console.WriteLine("Attempting to download the prefix database")
        Console.ResetColor()
        Try
            strDatabaseDownloadData = New WebClient().DownloadString(strDatabaseUrl)
            strDatabase = strDatabaseDownloadData
        Catch exDatabaseHandler As Exception
            Dim exErrorData As Exception = exDatabaseHandler
            strDiagnostics17 = exErrorData.Message
            DiagnosticsLoad(17)
        End Try
        If strDatabase = "Null" Then
            Console.ForegroundColor = ConsoleColor.Yellow
            Console.WriteLine("Unable to communicate with our servers")
            Console.ResetColor()
        Else
            WriteDatabase()
        End If
    End Sub

    Public Sub StartupDatabase()
        Console.Clear()
        Console.WriteLine(strProductName & " Database Assistant")
        If File.Exists(strDatabaseLocation) Then
            DownloadDatabase()
            strRawDatabaseLocal = File.ReadAllLines(strDatabaseLocation)
            intDatabaseFile = strRawDatabaseLocal.Length
            Try
                If intDatabaseFile = 0 Then
                    WriteDatabase()
                    StartupDatabase()
                ElseIf intDatabaseFile = 1 Then
                    strDatabaseRepairData0 = strRawDatabaseLocal(0)
                    strDatabaseRepairData1 = "Null"
                    LoadupDatabase()
                Else
                    strDatabaseRepairData0 = strRawDatabaseLocal(0)
                    strDatabaseRepairData1 = strRawDatabaseLocal(1)
                    LoadupDatabase()
                End If
            Catch exDatabaseHandler As Exception
                Dim exErrorData As Exception = exDatabaseHandler
                strDiagnostics18 = exErrorData.Message
                DiagnosticsLoad(18)
            End Try
        Else
            DownloadDatabase()
            WriteDatabase()
            StartupDatabase()
        End If
    End Sub

    Public Sub WriteDatabase()
        File.WriteAllText(strDatabaseLocation, "")
        Using stwDatabaseData = New StreamWriter(strDatabaseLocation)
            stwDatabaseData.WriteLine("[" & strProductName & "]")
            If strDatabase = "Null" Then
                stwDatabaseData.WriteLine("Database=" & "{" & Chr(34) & "Null" & Chr(34) & ":" & Chr(34) & "Null" & Chr(34) & "}")
            Else
                stwDatabaseData.WriteLine("Database=" + strDatabase)
            End If
        End Using
    End Sub

    Public Sub LoadupDatabase()
        Try
            If strDatabaseRepairData0.Contains(strProductName) Then
                strDatabaseTitle = strRawDatabaseLocal(0)
                If strDatabaseTitle.Equals("[" & strProductName & "]", StringComparison.OrdinalIgnoreCase) Then
                    intDatabaseRepairData0 = 2
                Else
                    intDatabaseRepairData0 = 1
                End If
            Else
                strDatabaseTitle = strProductName
                intDatabaseRepairData0 = 0
            End If
        Catch exDatabaseHandler As Exception
            Dim exErrorData As Exception = exDatabaseHandler
            strDiagnostics19 = exErrorData.Message
            DiagnosticsLoad(19)
        End Try
        Try
            If strDatabaseRepairData1.Contains("Database") Then
                strDatabasePrefix = strRawDatabaseLocal(1)
                If strDatabasePrefix.Equals("Database=Null", StringComparison.OrdinalIgnoreCase) Or strDatabasePrefix.Equals("Database=", StringComparison.OrdinalIgnoreCase) Or strDatabasePrefix.Equals("Database", StringComparison.OrdinalIgnoreCase) Or strDatabasePrefix.Equals("Database=" & "{" & Chr(34) & "Null" & Chr(34) & ":" & Chr(34) & "Null" & Chr(34) & "}", StringComparison.OrdinalIgnoreCase) Then
                    intDatabaseRepairData1 = 2
                Else
                    strDatabase = strDatabasePrefix.Substring(strDatabasePrefix.IndexOf("="c) + 1)
                    intDatabaseRepairData1 = 1
                End If
            Else
                intDatabaseRepairData1 = 0
            End If
        Catch exDatabaseHandler As Exception
            Dim exErrorData As Exception = exDatabaseHandler
            strDiagnostics20 = exErrorData.Message
            DiagnosticsLoad(20)
        End Try
        If intDatabaseRepairData0 = 1 And intDatabaseRepairData1 = 1 Then
            Return
        Else
            RepairDatabase()
        End If
    End Sub

    Public Sub RepairDatabase()
        Try
            If strDatabaseRepairData0.Contains(strProductName) Then
                strDatabaseTitle = strRawDatabaseLocal(0)
            ElseIf strDatabaseRepairData1.Contains(strProductName) Then
                strDatabaseTitle = strRawDatabaseLocal(1)
            Else
                strDatabaseTitle = strProductName
            End If
            If strDatabaseRepairData0.Contains("Database") Then
                strDatabasePrefix = strRawDatabaseLocal(0)
            ElseIf strDatabaseRepairData1.Contains("Database") Then
                strDatabasePrefix = strRawDatabaseLocal(1)
            Else
                strDatabasePrefix = "Database=Null"
            End If
            If Not strDatabaseTitle.Equals("[" & strProductName & "]", StringComparison.OrdinalIgnoreCase) Then
                strDatabaseTitle = strProductName
                strDatabaseRepairData0 = 2
            Else
                strDatabaseRepairData0 = 1
            End If
            If strDatabasePrefix.Equals("Database=Null", StringComparison.OrdinalIgnoreCase) Or strDatabasePrefix.Equals("Database=", StringComparison.OrdinalIgnoreCase) Or strDatabasePrefix.Equals("Database", StringComparison.OrdinalIgnoreCase) Or strDatabasePrefix.Equals("Database=" & "{" & Chr(34) & "Null" & Chr(34) & ":" & Chr(34) & "Null" & Chr(34) & "}", StringComparison.OrdinalIgnoreCase) Then
                strDatabase = "Null"
                strDatabasePrefix = "Database=Null"
                intDatabaseRepairData1 = 0
            Else
                strDatabase = strDatabasePrefix.Substring(strDatabasePrefix.IndexOf("="c) + 1)
                intDatabaseRepairData1 = 1
            End If
            If intDatabaseRepairData1 = 1 Then
                WriteDatabase()
            End If
        Catch exDatabaseHandler As Exception
            Dim exErrorData As Exception = exDatabaseHandler
            strDiagnostics21 = exErrorData.Message
            DiagnosticsLoad(21)
        End Try
    End Sub

End Module
