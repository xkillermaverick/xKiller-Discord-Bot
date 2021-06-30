Imports System.IO
Module SettingHandler
    Private strSettingsTitle, strSettingsPrefix, strSettingsToken, strSettingsUpdate, strSettingsDeveloper, strSettingsRepairData0, strSettingsRepairData1, strSettingsRepairData2, strSettingsRepairData3, strSettingsRepairData4 As String
    Private strSettingsRawData As String()
    Private intSettings, intSettingsRepairData0, intSettingsRepairData1, intSettingsRepairData2, intSettingsRepairData3, intSettingsRepairData4 As Integer
    Public Sub StartupSettings()
        Console.WriteLine(strProductName & " Settings Assistant")
        If File.Exists(strSettingsLocation) Then
            strSettingsRawData = File.ReadAllLines(strSettingsLocation)
            intSettings = strSettingsRawData.Length
            Try
                If intSettings = 0 Then
                    WriteSettings()
                ElseIf intSettings = 1 Then
                    strSettingsRepairData0 = strSettingsRawData(0)
                    strSettingsRepairData1 = "Null"
                    strSettingsRepairData2 = "Null"
                    strSettingsRepairData3 = "Null"
                    strSettingsRepairData4 = "Null"
                ElseIf intSettings = 2 Then
                    strSettingsRepairData0 = strSettingsRawData(0)
                    strSettingsRepairData1 = strSettingsRawData(1)
                    strSettingsRepairData2 = "Null"
                    strSettingsRepairData3 = "Null"
                    strSettingsRepairData4 = "Null"
                ElseIf intSettings = 3 Then
                    strSettingsRepairData0 = strSettingsRawData(0)
                    strSettingsRepairData1 = strSettingsRawData(1)
                    strSettingsRepairData2 = strSettingsRawData(2)
                    strSettingsRepairData3 = "Null"
                    strSettingsRepairData4 = "Null"
                ElseIf intSettings = 4 Then
                    strSettingsRepairData0 = strSettingsRawData(0)
                    strSettingsRepairData1 = strSettingsRawData(1)
                    strSettingsRepairData2 = strSettingsRawData(2)
                    strSettingsRepairData3 = strSettingsRawData(3)
                    strSettingsRepairData4 = "Null"
                Else
                    strSettingsRepairData0 = strSettingsRawData(0)
                    strSettingsRepairData1 = strSettingsRawData(1)
                    strSettingsRepairData2 = strSettingsRawData(2)
                    strSettingsRepairData3 = strSettingsRawData(3)
                    strSettingsRepairData4 = strSettingsRawData(4)
                End If
            Catch exStartupSettings As Exception
                Dim exErrorData As Exception = exStartupSettings
                strDiagnostics1 = exErrorData.Message
                DiagnosticsLoad(1)
                Console.WriteLine("There was an error attempting to reading your settings file")
            End Try
            LoadupSettings()
        Else
            WriteSettings()
            StartupSettings()
        End If
    End Sub
    Public Sub ConsoleSettings()
        If intSettingsRepairData1 = 0 Or intSettingsRepairData1 = 2 Then
            Console.WriteLine("Please input the prefix the " & strProductName & " will use for acknowledging a command has been sent")
            strPrefix = Console.ReadLine()
            If strPrefix.Equals("Exit", StringComparison.OrdinalIgnoreCase) Then
                Environment.Exit(0)
            ElseIf strPrefix = String.Empty Then
                ConsoleSettings()
            End If
        End If
        If intSettingsRepairData2 = 0 Or intSettingsRepairData2 = 2 Then
            Console.WriteLine("Please input the token the " & strProductName & " will use to connect to your discord server")
            strToken = Console.ReadLine()
            If strToken.Equals("Exit", StringComparison.OrdinalIgnoreCase) Then
                Environment.Exit(0)
            ElseIf strToken = String.Empty Then
                ConsoleSettings()
            End If
        End If
        If intSettingsRepairData3 = 0 Or intSettingsRepairData3 = 2 Then
            Console.WriteLine("Do you want " & strProductName & " to check for updates")
            strUpdate = Console.ReadLine()
            If strUpdate.Equals("Yes", StringComparison.OrdinalIgnoreCase) Then
                strUpdate = "True"
                intSettingsRepairData3 = 1
            ElseIf strUpdate.Equals("No", StringComparison.OrdinalIgnoreCase) Then
                strUpdate = "False"
                intSettingsRepairData3 = 1
            ElseIf strUpdate.Equals("True", StringComparison.OrdinalIgnoreCase) Then
                strUpdate = "True"
                intSettingsRepairData3 = 1
            ElseIf strUpdate.Equals("False", StringComparison.OrdinalIgnoreCase) Then
                strUpdate = "False"
                intSettingsRepairData3 = 1
            ElseIf strUpdate.Equals("Exit", StringComparison.OrdinalIgnoreCase) Then
                Environment.Exit(0)
            ElseIf strUpdate = String.Empty Then
                ConsoleSettings()
            End If
        End If
        If intSettings = 5 And strSettingsRepairData4.Contains("Developer") Then
            If intSettingsRepairData4 = 0 Or intSettingsRepairData4 = 2 Then
                Console.WriteLine("Do you want " & strProductName & " to enter into developer mode")
                strDeveloper = Console.ReadLine()
                If strDeveloper.Equals("Yes", StringComparison.OrdinalIgnoreCase) Then
                    strDeveloper = "True"
                    intSettingsRepairData4 = 1
                ElseIf strDeveloper.Equals("No", StringComparison.OrdinalIgnoreCase) Then
                    strDeveloper = "False"
                    intSettingsRepairData4 = 1
                ElseIf strDeveloper.Equals("True", StringComparison.OrdinalIgnoreCase) Then
                    strDeveloper = "True"
                    intSettingsRepairData4 = 1
                ElseIf strDeveloper.Equals("False", StringComparison.OrdinalIgnoreCase) Then
                    strDeveloper = "False"
                    intSettingsRepairData4 = 1
                ElseIf strDeveloper.Equals("Silenced", StringComparison.OrdinalIgnoreCase) Then
                    strDeveloper = "Silenced"
                    intSettingsRepairData4 = 1
                ElseIf strDeveloper.Equals("Exit", StringComparison.OrdinalIgnoreCase) Then
                    Environment.Exit(0)
                ElseIf strDeveloper = String.Empty Then
                    ConsoleSettings()
                End If
            End If
        End If
        WriteSettings()
    End Sub
    Public Sub WriteSettings()
        If File.Exists(strSettingsLocation) Then
            File.WriteAllText(strSettingsLocation, "")
            Using stwSettingsData = New StreamWriter(strSettingsLocation)
                stwSettingsData.WriteLine("[" & strProductName & "]")
                If strPrefix.Equals("Prefix=Null", StringComparison.OrdinalIgnoreCase) Or strPrefix.Equals("Prefix=", StringComparison.OrdinalIgnoreCase) Or strPrefix.Equals("Prefix", StringComparison.OrdinalIgnoreCase) Then
                    stwSettingsData.WriteLine("Prefix=Null")
                Else
                    stwSettingsData.WriteLine("Prefix=" + strPrefix)
                End If
                If strToken.Equals("Token=Null", StringComparison.OrdinalIgnoreCase) Or strToken.Equals("Token=", StringComparison.OrdinalIgnoreCase) Or strToken.Equals("Token", StringComparison.OrdinalIgnoreCase) Then
                    stwSettingsData.WriteLine("Token=Null")
                Else
                    stwSettingsData.WriteLine("Token=" + strToken)
                End If
                If strUpdate.Equals("Update=Null", StringComparison.OrdinalIgnoreCase) Or strUpdate.Equals("Update=", StringComparison.OrdinalIgnoreCase) Or strUpdate.Equals("Update", StringComparison.OrdinalIgnoreCase) Then
                    stwSettingsData.WriteLine("Update=Null")
                Else
                    stwSettingsData.WriteLine("Update=" + strUpdate)
                End If
                If intSettings = 5 And strSettingsRepairData4.Contains("Developer") Then
                    If strDeveloper.Equals("Developer=Null", StringComparison.OrdinalIgnoreCase) Or strDeveloper.Equals("Developer=", StringComparison.OrdinalIgnoreCase) Or strDeveloper.Equals("Developer", StringComparison.OrdinalIgnoreCase) Then
                        stwSettingsData.WriteLine("Developer=Null")
                    Else
                        stwSettingsData.WriteLine("Developer=" + strDeveloper)
                    End If
                End If
            End Using
            If intSettings = 0 Then
                File.WriteAllText(strSettingsLocation, "")
                Using stwSettingsData = New StreamWriter(strSettingsLocation)
                    stwSettingsData.WriteLine("[" & strProductName & "]")
                    stwSettingsData.WriteLine("Prefix=Null")
                    stwSettingsData.WriteLine("Token=Null")
                    stwSettingsData.WriteLine("Update=Null")
                End Using
            End If
        Else
            File.WriteAllText(strSettingsLocation, "")
            Using stwSettingsData = New StreamWriter(strSettingsLocation)
                stwSettingsData.WriteLine("[" & strProductName & "]")
                stwSettingsData.WriteLine("Prefix=Null")
                stwSettingsData.WriteLine("Token=Null")
                stwSettingsData.WriteLine("Update=Null")
            End Using
        End If
    End Sub
    Public Sub LoadupSettings()
        Try
            If strSettingsRepairData0.Contains(strProductName) Then
                strSettingsTitle = strSettingsRawData(0)
                If strSettingsTitle.Equals("[" & strProductName & "]", StringComparison.OrdinalIgnoreCase) Then
                    intSettingsRepairData0 = 2
                Else
                    intSettingsRepairData0 = 1
                End If
            Else
                strSettingsTitle = strProductName
                intSettingsRepairData0 = 0
            End If
        Catch exStartupSettings As Exception
            Dim exErrorData As Exception = exStartupSettings
            strDiagnostics2 = exErrorData.Message
            DiagnosticsLoad(2)
            Console.WriteLine("There was an error reading the product name in the settings file")
        End Try
        Try
            If strSettingsRepairData1.Contains("Prefix") Then
                strSettingsPrefix = strSettingsRawData(1)
                If strSettingsPrefix.Equals("Prefix=Null", StringComparison.OrdinalIgnoreCase) Or strSettingsPrefix.Equals("Prefix=", StringComparison.OrdinalIgnoreCase) Or strSettingsPrefix.Equals("Prefix", StringComparison.OrdinalIgnoreCase) Then
                    intSettingsRepairData1 = 2
                Else
                    strPrefix = strSettingsPrefix.Substring(strSettingsPrefix.IndexOf("="c) + 1)
                    intSettingsRepairData1 = 1
                End If
            Else
                intSettingsRepairData1 = 0
            End If
        Catch exStartupSettings As Exception
            Dim exErrorData As Exception = exStartupSettings
            strDiagnostics3 = exErrorData.Message
            DiagnosticsLoad(3)
            Console.WriteLine("There was an error reading the prefix you set in the settings file")
        End Try
        Try
            If strSettingsRepairData2.Contains("Token") Then
                strSettingsToken = strSettingsRawData(2)
                If strSettingsToken.Equals("Token=Null", StringComparison.OrdinalIgnoreCase) Or strSettingsToken.Equals("Token=", StringComparison.OrdinalIgnoreCase) Or strSettingsToken.Equals("Token", StringComparison.OrdinalIgnoreCase) Then
                    intSettingsRepairData2 = 2
                Else
                    strToken = strSettingsToken.Substring(strSettingsToken.IndexOf("="c) + 1)
                    intSettingsRepairData2 = 1
                End If
            Else
                intSettingsRepairData2 = 0
            End If
        Catch exStartupSettings As Exception
            Dim exErrorData As Exception = exStartupSettings
            strDiagnostics4 = exErrorData.Message
            DiagnosticsLoad(4)
            Console.WriteLine("There was an error reading your discord token in the settings file")
        End Try
        Try
            If strSettingsRepairData3.Contains("Update") Then
                strSettingsUpdate = strSettingsRawData(3)
                If strSettingsUpdate.Equals("Update=Null", StringComparison.OrdinalIgnoreCase) Or strSettingsToken.Equals("Update=", StringComparison.OrdinalIgnoreCase) Or strSettingsToken.Equals("Update", StringComparison.OrdinalIgnoreCase) Then
                    intSettingsRepairData3 = 2
                Else
                    strUpdate = strSettingsUpdate.Substring(strSettingsToken.IndexOf("="c) + 1)
                    intSettingsRepairData3 = 1
                End If
            Else
                intSettingsRepairData3 = 0
            End If
        Catch exStartupSettings As Exception
            Dim exErrorData As Exception = exStartupSettings
            strDiagnostics5 = exErrorData.Message
            DiagnosticsLoad(5)
            Console.WriteLine("There was an error reading your the update setting in the settings file")
        End Try
        Try

            If strSettingsRepairData4 = String.Empty Then
                intSettingsRepairData4 = 0
            Else
                If strSettingsRepairData4.Contains("Developer") Then
                    strSettingsDeveloper = strSettingsRawData(4)
                    If strSettingsDeveloper.Equals("Developer=Null", StringComparison.OrdinalIgnoreCase) Or strSettingsToken.Equals("Developer=", StringComparison.OrdinalIgnoreCase) Or strSettingsToken.Equals("Developer", StringComparison.OrdinalIgnoreCase) Then
                        intSettingsRepairData4 = 2
                    Else
                        strDeveloper = strSettingsUpdate.Substring(strSettingsToken.IndexOf("="c) + 1)
                        intSettingsRepairData4 = 1
                    End If
                End If
            End If
        Catch exStartupSettings As Exception
            Dim exErrorData As Exception = exStartupSettings
            strDiagnostics6 = exErrorData.Message
            DiagnosticsLoad(6)
            Console.WriteLine("There was an error reading your the developer setting in the settings file")
        End Try
        If intSettingsRepairData0 = 1 And intSettingsRepairData1 = 1 And intSettingsRepairData2 = 1 And intSettingsRepairData3 = 1 Then
            Return
        Else
            RepairSettings()
            ConsoleSettings()
        End If
    End Sub
    Public Sub RepairSettings()
        Try
            If strSettingsRepairData0.Contains(strProductName) Then
                strSettingsTitle = strSettingsRawData(0)
            ElseIf strSettingsRepairData1.Contains(strProductName) Then
                strSettingsTitle = strSettingsRawData(1)
            ElseIf strSettingsRepairData2.Contains(strProductName) Then
                strSettingsTitle = strSettingsRawData(2)
            ElseIf strSettingsRepairData3.Contains(strProductName) Then
                strSettingsTitle = strSettingsRawData(3)
            ElseIf strSettingsRepairData4.Contains(strProductName) Then
                strSettingsTitle = strSettingsRawData(4)
            Else
                strSettingsTitle = strProductName
            End If
            If strSettingsRepairData0.Contains("Prefix") Then
                strSettingsPrefix = strSettingsRawData(0)
            ElseIf strSettingsRepairData1.Contains("Prefix") Then
                strSettingsPrefix = strSettingsRawData(1)
            ElseIf strSettingsRepairData2.Contains("Prefix") Then
                strSettingsPrefix = strSettingsRawData(2)
            ElseIf strSettingsRepairData3.Contains("Prefix") Then
                strSettingsPrefix = strSettingsRawData(3)
            ElseIf strSettingsRepairData4.Contains("Prefix") Then
                strSettingsPrefix = strSettingsRawData(4)
            Else
                strSettingsPrefix = "Prefix=Null"
            End If
            If strSettingsRepairData0.Contains("Token") Then
                strSettingsToken = strSettingsRawData(0)
            ElseIf strSettingsRepairData1.Contains("Token") Then
                strSettingsToken = strSettingsRawData(1)
            ElseIf strSettingsRepairData2.Contains("Token") Then
                strSettingsToken = strSettingsRawData(2)
            ElseIf strSettingsRepairData3.Contains("Token") Then
                strSettingsToken = strSettingsRawData(3)
            ElseIf strSettingsRepairData4.Contains("Token") Then
                strSettingsToken = strSettingsRawData(4)
            Else
                strSettingsToken = "Token=Null"
            End If
            If strSettingsRepairData0.Contains("Update") Then
                strSettingsUpdate = strSettingsRawData(0)
            ElseIf strSettingsRepairData1.Contains("Update") Then
                strSettingsUpdate = strSettingsRawData(1)
            ElseIf strSettingsRepairData2.Contains("Update") Then
                strSettingsUpdate = strSettingsRawData(2)
            ElseIf strSettingsRepairData3.Contains("Update") Then
                strSettingsUpdate = strSettingsRawData(3)
            ElseIf strSettingsRepairData4.Contains("Update") Then
                strSettingsUpdate = strSettingsRawData(4)
            Else
                strSettingsUpdate = "Update=Null"
            End If
            If strSettingsRepairData4 = String.Empty Then
                strSettingsDeveloper = "Developer=Null"
            Else
                If strSettingsRepairData0.Contains("Developer") Then
                    strSettingsDeveloper = strSettingsRawData(0)
                ElseIf strSettingsRepairData1.Contains("Developer") Then
                    strSettingsDeveloper = strSettingsRawData(1)
                ElseIf strSettingsRepairData2.Contains("Developer") Then
                    strSettingsDeveloper = strSettingsRawData(2)
                ElseIf strSettingsRepairData3.Contains("Developer") Then
                    strSettingsDeveloper = strSettingsRawData(3)
                ElseIf strSettingsRepairData4.Contains("Developer") Then
                    strSettingsDeveloper = strSettingsRawData(4)
                Else
                    strSettingsDeveloper = "Developer=Null"
                End If
            End If
            If strSettingsPrefix = "Prefix=" Or strSettingsPrefix = "Prefix" Then
                strSettingsPrefix = "Prefix=Null"
                intSettingsRepairData1 = 0
            End If
            If strSettingsToken = "Token=" Or strSettingsToken = "Token" Then
                strSettingsToken = "Token=Null"
                intSettingsRepairData2 = 0
            End If
            If strSettingsUpdate = "Update=" Or strSettingsUpdate = "Update" Then
                strSettingsUpdate = "Update=Null"
                intSettingsRepairData3 = 0
            End If
            If strSettingsDeveloper = "Developer=" Or strSettingsDeveloper = "Developer" Then
                strSettingsDeveloper = "Developer=Null"
                intSettingsRepairData4 = 0
            End If
            If strSettingsPrefix = "Prefix=Null" Then
                strSettingsPrefix = "Prefix=Null"
                intSettingsRepairData1 = 2
            End If
            If strSettingsToken = "Token=Null" Then
                strSettingsToken = "Token=Null"
                intSettingsRepairData2 = 2
            End If
            If strSettingsUpdate = "Update=Null" Then
                strSettingsUpdate = "Update=Null"
                intSettingsRepairData3 = 2
            End If
            If strSettingsDeveloper = "Developer=Null" Then
                strSettingsDeveloper = "Developer=Null"
                intSettingsRepairData4 = 2
            End If
            If strSettingsTitle.Equals("[" & strProductName & "]", StringComparison.OrdinalIgnoreCase) Then
                intSettingsRepairData0 = 1
            Else
                strSettingsTitle = strProductName
                intSettingsRepairData0 = 0
            End If
            If strSettingsPrefix.Equals("Prefix=Null", StringComparison.OrdinalIgnoreCase) Then
                strPrefix = "Null"
                intSettingsRepairData1 = 0
            Else
                strPrefix = strSettingsPrefix.Substring(strSettingsPrefix.IndexOf("="c) + 1)
                intSettingsRepairData1 = 1
            End If
            If strSettingsToken.Equals("Token=Null", StringComparison.OrdinalIgnoreCase) Then
                strToken = "Null"
                intSettingsRepairData2 = 0
            Else
                strToken = strSettingsToken.Substring(strSettingsToken.IndexOf("="c) + 1)
                intSettingsRepairData2 = 1
            End If
            If strSettingsUpdate.Equals("Update=Null", StringComparison.OrdinalIgnoreCase) Then
                strUpdate = "Null"
                intSettingsRepairData3 = 0
            Else
                strUpdate = strSettingsUpdate.Substring(strSettingsUpdate.IndexOf("="c) + 1)
                intSettingsRepairData3 = 1
            End If
            If strSettingsDeveloper.Equals("Developer=Null", StringComparison.OrdinalIgnoreCase) Then
                strDeveloper = "Null"
                intSettingsRepairData4 = 0
            Else
                strDeveloper = strSettingsDeveloper.Substring(strSettingsDeveloper.IndexOf("="c) + 1)
                intSettingsRepairData4 = 1
            End If
            If intSettingsRepairData0 = 1 And intSettingsRepairData1 = 1 And intSettingsRepairData2 = 1 And intSettingsRepairData3 = 1 Then
                WriteSettings()
            Else
                ConsoleSettings()
            End If
        Catch exStartupSettings As Exception
            Dim exErrorData As Exception = exStartupSettings
            strDiagnostics7 = exErrorData.Message
            DiagnosticsLoad(7)
            Console.WriteLine("There was an error attempting to repairing your settings file")
        End Try
    End Sub
End Module