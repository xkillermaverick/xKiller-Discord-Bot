Imports System.IO
Imports System.IO.Compression
Imports System.Net

Module UpdateHandler
    Private strApplicationDownloadData, strUpdateHash, strDownloadHash As String
    Private vrnUpdateVersion, vrnProductVersion As Version
    Private jobjApplicationReader As Newtonsoft.Json.Linq.JObject

    Public Sub CheckForUpdatesLite()
        Try
            strApplicationDownloadData = New WebClient().DownloadString(strApplicationUrl)
            jobjApplicationReader = Newtonsoft.Json.Linq.JObject.Parse(strApplicationDownloadData)
            strUpdateVersion = jobjApplicationReader.Item("Application Version").ToString
            vrnUpdateVersion = Version.Parse(strUpdateVersion)
            vrnProductVersion = Version.Parse(strProductVersion)
        Catch exApplicationHandler As Exception
            Dim exErrorData As Exception = exApplicationHandler
            strDiagnostics22 = exErrorData.Message
            DiagnosticsLoad(22)
        End Try
        If vrnUpdateVersion = vrnProductVersion Then
            strUpdateStatus = "Up to date"
        ElseIf vrnUpdateVersion > vrnProductVersion Then
            strUpdateStatus = "New update available"
        ElseIf vrnUpdateVersion < vrnProductVersion Then
            strUpdateStatus = "Your running a version higher than the stable build"
        Else
            strUpdateStatus = "Unable to communicate with our servers"
        End If
    End Sub

    Public Sub CheckMessage()
        Console.Clear()
        Console.WriteLine(strProductName & " Server Validation")
        If intInstallType = 2 Then
            strOnlineMessage = "Message of the day is disabled"
        Else
            Try
                Console.ForegroundColor = ConsoleColor.Blue
                Console.WriteLine("Checking to see if our servers are online")
                Console.ResetColor()
                strApplicationDownloadData = New WebClient().DownloadString(strApplicationUrl)
                jobjApplicationReader = Newtonsoft.Json.Linq.JObject.Parse(strApplicationDownloadData)
                strOnlineMessage = jobjApplicationReader.Item("Application Message").ToString
                intServerStatus = 1
            Catch exApplicationHandler As Exception
                Dim exErrorData As Exception = exApplicationHandler
                strDiagnostics16 = exErrorData.Message
                DiagnosticsLoad(16)
            End Try
        End If
    End Sub

    Public Sub CheckForUpdates()
        Console.Clear()
        Console.WriteLine(strProductName & " Update Assistant")
        If intInstallType = 2 Then
            strUpdateStatus = "Checking for updates is disabled because of an external application"
            Console.ForegroundColor = ConsoleColor.Yellow
            Console.WriteLine(strUpdateStatus)
            Console.ResetColor()
            Return
        End If
        If intServerStatus = 0 Then
            strUpdateStatus = "Checking for updates is disabled due to our servers being unreachable"
            Console.ForegroundColor = ConsoleColor.Yellow
            Console.WriteLine(strUpdateStatus)
            Console.ResetColor()
            Return
        End If
        If intInstallType = 0 Then
            strUpdateStatus = "Checking for old updates"
            Console.ForegroundColor = ConsoleColor.Blue
            Console.WriteLine(strUpdateStatus)
            Console.ResetColor()
            If File.Exists(strProductLocation & ".bak") Then
                strUpdateStatus = "Deleting old updates"
                Console.ForegroundColor = ConsoleColor.Blue
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
                Try
                    File.Delete(strProductLocation & ".bak")
                Catch exUpdateHandler As Exception
                    Dim exErrorData As Exception = exUpdateHandler
                    strDiagnostics8 = exErrorData.Message
                    DiagnosticsLoad(8)
                End Try
            Else
                strUpdateStatus = "No old updates found"
                Console.ForegroundColor = ConsoleColor.Blue
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
            End If
        End If
        If strUpdate = String.Empty Or strUpdate.Equals("Null", StringComparison.OrdinalIgnoreCase) Or strUpdate.Equals("False", StringComparison.OrdinalIgnoreCase) Then
            strUpdateStatus = "Checking for updates is disabled by the user in the settings file"
            Console.ForegroundColor = ConsoleColor.Blue
            Console.WriteLine(strUpdateStatus)
            Console.ResetColor()
            Return
        Else
            strUpdateStatus = "Attempting to check for updates"
            Console.ForegroundColor = ConsoleColor.Blue
            Console.WriteLine(strUpdateStatus)
            Console.ResetColor()
            Try
                strApplicationDownloadData = New WebClient().DownloadString(strApplicationUrl)
                jobjApplicationReader = Newtonsoft.Json.Linq.JObject.Parse(strApplicationDownloadData)
                strUpdateVersion = jobjApplicationReader.Item("Application Version").ToString
                strUpdateHash = jobjApplicationReader.Item("Download Hash").ToString
                vrnUpdateVersion = Version.Parse(strUpdateVersion)
                vrnProductVersion = Version.Parse(strProductVersion)
            Catch exUpdateHandler As Exception
                Dim exErrorData As Exception = exUpdateHandler
                strDiagnostics9 = exErrorData.Message
                DiagnosticsLoad(9)
            End Try
            If vrnUpdateVersion = vrnProductVersion Then
                strUpdateStatus = "Up to date"
                Console.ForegroundColor = ConsoleColor.Blue
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
            ElseIf vrnUpdateVersion > vrnProductVersion Then
                If intInstallType = 0 Then
                    strUpdateStatus = "New update available"
                    Console.ForegroundColor = ConsoleColor.Blue
                    Console.WriteLine(strUpdateStatus)
                    Console.ResetColor()
                    DownloadUpdate()
                Else
                    strUpdateStatus = "New update available but applying updates is disabled"
                    Console.ForegroundColor = ConsoleColor.Blue
                    Console.WriteLine(strUpdateStatus)
                    Console.ResetColor()
                End If
            ElseIf vrnUpdateVersion < vrnProductVersion Then
                strUpdateStatus = "Your running a version higher than the stable build"
                Console.ForegroundColor = ConsoleColor.Blue
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
            Else
                strUpdateStatus = "Unable to communicate with our servers"
                Console.ForegroundColor = ConsoleColor.Yellow
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
            End If
        End If
    End Sub

    Public Sub DownloadUpdate()
        strUpdateStatus = "Checking for old archive from other updates"
        Console.WriteLine(strUpdateStatus)
        Console.ResetColor()
        If File.Exists(strDownloadLocation) Then
            Try
                strUpdateStatus = "Deleting old archive from other updates"
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
                File.Delete(strDownloadLocation)
            Catch exUpdateHandler As Exception
                Dim exErrorData As Exception = exUpdateHandler
                strDiagnostics10 = exErrorData.Message
                DiagnosticsLoad(10)
            End Try
        Else
            Try
                strUpdateStatus = "Currently Downloading"
                Console.ForegroundColor = ConsoleColor.Blue
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
                Dim webDownload As New WebClient()
                webDownload.DownloadFile(strDownloadUrl, strDownloadLocation)
                strUpdateStatus = "Download Complete"
                Console.ForegroundColor = ConsoleColor.Green
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
            Catch exUpdateHandler As Exception
                Dim exErrorData As Exception = exUpdateHandler
                strDiagnostics11 = exErrorData.Message
                DiagnosticsLoad(11)
            End Try
            Try
                strUpdateStatus = "Validating Download"
                Console.ForegroundColor = ConsoleColor.Blue
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
                strDownloadHash = GetSHA1HashFromFile(strDownloadLocation)
                If strUpdateHash = strDownloadHash Then
                    strUpdateStatus = "Download Validated"
                    Console.ForegroundColor = ConsoleColor.Green
                    Console.WriteLine(strUpdateStatus)
                    Console.ResetColor()
                    ApplyUpdate()
                Else
                    strUpdateStatus = "Download Validation Failed"
                    Console.ForegroundColor = ConsoleColor.Yellow
                    Console.WriteLine(strUpdateStatus)
                    Console.ResetColor()
                    Return
                End If
            Catch exUpdateHandler As Exception
                Dim exErrorData As Exception = exUpdateHandler
                strDiagnostics12 = exErrorData.Message
                DiagnosticsLoad(12)
            End Try
        End If
    End Sub

    Public Sub ApplyUpdate()
        strUpdateStatus = "Attempting to apply the update"
        Console.ForegroundColor = ConsoleColor.Blue
        Console.WriteLine(strUpdateStatus)
        Console.ResetColor()
        Try
            strUpdateStatus = "Renaming old executable"
            Console.ForegroundColor = ConsoleColor.Blue
            Console.WriteLine(strUpdateStatus)
            Console.ResetColor()
            File.Move(strProductLocation, strProductLocation & ".bak")
        Catch exUpdateHandler As Exception
            Dim exErrorData As Exception = exUpdateHandler
            strDiagnostics13 = exErrorData.Message
            DiagnosticsLoad(13)
        End Try
        Try
            strUpdateStatus = "Applying update"
            Console.ForegroundColor = ConsoleColor.Blue
            Console.WriteLine(strUpdateStatus)
            Console.ResetColor()
            ZipFile.ExtractToDirectory(strDownloadLocation, strProductDirectory)
        Catch exUpdateHandler As Exception
            Dim exErrorData As Exception = exUpdateHandler
            strDiagnostics14 = exErrorData.Message
            DiagnosticsLoad(14)
        End Try
        Try
            strUpdateStatus = "Deleting update file"
            Console.ForegroundColor = ConsoleColor.Blue
            Console.WriteLine(strUpdateStatus)
            Console.ResetColor()
            File.Delete(strDownloadLocation)
        Catch exUpdateHandler As Exception
            Dim exErrorData As Exception = exUpdateHandler
            strDiagnostics15 = exErrorData.Message
            DiagnosticsLoad(15)
        End Try
    End Sub

End Module
