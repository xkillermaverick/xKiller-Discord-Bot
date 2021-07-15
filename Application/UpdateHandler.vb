Imports System.Net
Imports System.IO
Imports System.IO.Compression
Imports System.Text.RegularExpressions
Imports System.Text
Imports System.Security.Cryptography

Module UpdateHandler
    Private strRawVersion, strUpdateVersion, strUpdateHash, strDownloadHash As String
    Public Sub CheckForUpdates()
        Console.Clear()
        Console.WriteLine(strProductName & " Update Assistant")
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
                    strUpdateStatus = "An error has occurred while renaming the current application"
                    Console.ForegroundColor = ConsoleColor.Red
                    Console.WriteLine(strUpdateStatus)
                    Console.ResetColor()
                End Try
            Else
                strUpdateStatus = "No old updates found"
                Console.ForegroundColor = ConsoleColor.Blue
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
            End If
        End If
        If intInstallType = 2 Then
            strUpdateStatus = "Checking for updates is disabled by an external applicatione"
            Console.ForegroundColor = ConsoleColor.Yellow
            Console.WriteLine(strUpdateStatus)
            Console.ResetColor()
            Return
        End If
        If intServerStatus = 0 Then
            strUpdateStatus = "Checking for updates is temporary disabled due to our servers being unreachable"
            Console.ForegroundColor = ConsoleColor.Yellow
            Console.WriteLine(strUpdateStatus)
            Console.ResetColor()
            Return
        End If
        If strUpdate = String.Empty Or strUpdate.Equals("Null", StringComparison.OrdinalIgnoreCase) Or strUpdate.Equals("False", StringComparison.OrdinalIgnoreCase) Then
            strUpdateStatus = "Checking for updates is disabled by the user"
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
                strRawVersion = New WebClient().DownloadString(strVersionUrl)
                strUpdateVersion = New Regex("\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}").Matches(strRawVersion)(0).ToString()
                strUpdateHash = New WebClient().DownloadString(strHashUrl)
            Catch exUpdateHandler As Exception
                Dim exErrorData As Exception = exUpdateHandler
                strDiagnostics9 = exErrorData.Message
                DiagnosticsLoad(9)
                strUpdateStatus = "Can't connect online"
                Console.ForegroundColor = ConsoleColor.Yellow
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
            End Try
            If strUpdateVersion = String.Empty Then
                strUpdateStatus = "Unable to check for updates"
                Console.ForegroundColor = ConsoleColor.Yellow
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
                Return
            End If
            If strUpdateVersion.Contains(strProductVersion) Then
                strUpdateStatus = "Up to date"
                Console.ForegroundColor = ConsoleColor.Blue
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
            Else
                strUpdateStatus = "New update available"
                Console.ForegroundColor = ConsoleColor.Blue
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
                If intInstallType = 0 Then
                    DownloadUpdate()
                Else
                    strUpdateStatus = "New update available but applying updates is disabled"
                    Console.ForegroundColor = ConsoleColor.Blue
                    Console.WriteLine(strUpdateStatus)
                    Console.ResetColor()
                End If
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
                strUpdateStatus = "An error has occurred while deleting the old update file"
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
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
                strUpdateStatus = "An error has occurred while downloading the update file"
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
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
                    DownloadUpdate()
                End If
            Catch exUpdateHandler As Exception
                Dim exErrorData As Exception = exUpdateHandler
                strDiagnostics12 = exErrorData.Message
                DiagnosticsLoad(12)
                strUpdateStatus = "An error has occurred while verifying the update file"
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
            End Try
        End If
    End Sub
    Public Function GetSHA1HashFromFile(strFileLocation As String) As String
        Dim strFileAccess As New FileStream(strFileLocation, FileMode.Open)
        Dim shaFileSecurity As SHA1 = New SHA1CryptoServiceProvider()
        Dim bytFileHash As Byte() = shaFileSecurity.ComputeHash(strFileAccess)
        strFileAccess.Close()
        Dim strbHashControl As New StringBuilder()
        For intHashCheck As Integer = 0 To bytFileHash.Length - 1
            strbHashControl.Append(bytFileHash(intHashCheck).ToString("x2"))
        Next
        Return strbHashControl.ToString()
    End Function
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
            strUpdateStatus = "An error has occurred while renaming the current application"
            Console.ForegroundColor = ConsoleColor.Red
            Console.WriteLine(strUpdateStatus)
            Console.ResetColor()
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
            strUpdateStatus = "An error has occurred while extracting the update file"
            Console.ForegroundColor = ConsoleColor.Red
            Console.WriteLine(strUpdateStatus)
            Console.ResetColor()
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
            strUpdateStatus = "An error has occurred while deleting the update file"
            Console.ForegroundColor = ConsoleColor.Red
            Console.WriteLine(strUpdateStatus)
            Console.ResetColor()
        End Try
    End Sub
End Module
