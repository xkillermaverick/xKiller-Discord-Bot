Imports System.Net
Imports System.IO
Imports System.IO.Compression
Imports System.Text.RegularExpressions
Imports System.Text
Imports System.Security.Cryptography

Module UpdateHandler
    Private strRawVersion, strUpdateVersion, strUpdateHash, strDownloadHash As String
    Public Sub CheckForUpdates()
        Console.WriteLine(strProductName & " Update Assistant")
        strUpdateStatus = "Checking for old updates"
        Console.WriteLine(strUpdateStatus)
        If File.Exists(strProductLocation & ".bak") Then
            If intInstallType < 0 Then
                strUpdateStatus = "Deleting old updates"
                Console.WriteLine(strUpdateStatus)
                Try
                    File.Delete(strProductLocation & ".bak")
                Catch exUpdateHandler As Exception
                    Dim exErrorData As Exception = exUpdateHandler
                    strDiagnostics8 = exErrorData.Message
                    DiagnosticsLoad(8)
                    strUpdateStatus = "An error has occurred while renaming the current application"
                    Console.WriteLine(strUpdateStatus)
                End Try
            End If
        Else
            strUpdateStatus = "No old updates found"
            Console.WriteLine(strUpdateStatus)
        End If
        If intServerStatus = 0 Then
            strUpdateStatus = "Checking for updates is temporary disabled due to our servers being unreachable"
            Console.WriteLine(strUpdateStatus)
            Return
        End If
        If strUpdate = String.Empty Or strUpdate.Equals("Null", StringComparison.OrdinalIgnoreCase) Or strUpdate.Equals("False", StringComparison.OrdinalIgnoreCase) Then
            strUpdateStatus = "Checking for updates is disabled by the user"
            Console.WriteLine(strUpdateStatus)
            Return
        Else
            strUpdateStatus = "Attempting to check for updates"
            Console.WriteLine(strUpdateStatus)
            Try
                strRawVersion = New WebClient().DownloadString(strVersionUrl)
                strUpdateVersion = New Regex("\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}").Matches(strRawVersion)(0).ToString()
                strUpdateHash = New WebClient().DownloadString(strHashUrl)
            Catch exUpdateHandler As Exception
                Dim exErrorData As Exception = exUpdateHandler
                strDiagnostics9 = exErrorData.Message
                DiagnosticsLoad(9)
                strUpdateStatus = "Can't connect online"
                Console.WriteLine(strUpdateStatus)
            End Try
            If strUpdateVersion = String.Empty Then
                strUpdateStatus = "Unable to check for updates"
                Console.WriteLine(strUpdateStatus)
                Return
            End If
            If strUpdateVersion.Contains(strProductVersion) Then
                strUpdateStatus = "Up to date"
                Console.WriteLine(strUpdateStatus)
            Else
                strUpdateStatus = "New update is available"
                Console.WriteLine(strUpdateStatus)
                If intInstallType < 0 Then
                    DownloadUpdate()
                Else
                    strUpdateStatus = "New update is available but self update is not allowed"
                    Console.WriteLine(strUpdateStatus)
                End If
            End If
        End If
    End Sub
    Public Sub DownloadUpdate()
        strUpdateStatus = "Checking for old archive from other updates"
        Console.WriteLine(strUpdateStatus)
        If File.Exists(strDownloadLocation) Then
            Try
                strUpdateStatus = "Deleting old archive from other updates"
                Console.WriteLine(strUpdateStatus)
                File.Delete(strDownloadLocation)
            Catch exUpdateHandler As Exception
                Dim exErrorData As Exception = exUpdateHandler
                strDiagnostics10 = exErrorData.Message
                DiagnosticsLoad(10)
                strUpdateStatus = "An error has occurred while deleting the old update file"
                Console.WriteLine(strUpdateStatus)
            End Try
        Else
            Try
                strUpdateStatus = "Currently Downloading"
                Console.WriteLine(strUpdateStatus)
                Dim webDownload As New WebClient()
                webDownload.DownloadFile(strDownloadUrl, strDownloadLocation)
                strUpdateStatus = "Download Complete"
                Console.WriteLine(strUpdateStatus)
            Catch exUpdateHandler As Exception
                Dim exErrorData As Exception = exUpdateHandler
                strDiagnostics11 = exErrorData.Message
                DiagnosticsLoad(11)
                strUpdateStatus = "An error has occurred while downloading the update file"
                Console.WriteLine(strUpdateStatus)
            End Try
            Try
                strUpdateStatus = "Validating Download"
                Console.WriteLine(strUpdateStatus)
                strDownloadHash = GetSHA1HashFromFile(strDownloadLocation)
                If strUpdateHash = strDownloadHash Then
                    strUpdateStatus = "Download Validated"
                    Console.WriteLine(strUpdateStatus)
                    ApplyUpdate()
                Else
                    strUpdateStatus = "Download Validation Failed"
                    Console.WriteLine(strUpdateStatus)
                    DownloadUpdate()
                End If
            Catch exUpdateHandler As Exception
                Dim exErrorData As Exception = exUpdateHandler
                strDiagnostics12 = exErrorData.Message
                DiagnosticsLoad(12)
                strUpdateStatus = "An error has occurred while verifying the update file"
                Console.WriteLine(strUpdateStatus)
            End Try
        End If
    End Sub
    Public Function GetSHA1HashFromFile(strFileLocation As String) As String
        Dim strFileAccess As FileStream = New FileStream(strFileLocation, FileMode.Open)
        Dim shaFileSecurity As SHA1 = New SHA1CryptoServiceProvider()
        Dim bytFileHash As Byte() = shaFileSecurity.ComputeHash(strFileAccess)
        strFileAccess.Close()
        Dim strbHashControl As StringBuilder = New StringBuilder()
        For intHashCheck As Integer = 0 To bytFileHash.Length - 1
            strbHashControl.Append(bytFileHash(intHashCheck).ToString("x2"))
        Next
        Return strbHashControl.ToString()
    End Function
    Public Sub ApplyUpdate()
        strUpdateStatus = "Attempting to apply the update"
        Console.WriteLine(strUpdateStatus)
        Try
            strUpdateStatus = "Renaming old executable"
            Console.WriteLine(strUpdateStatus)
            File.Move(strProductLocation, strProductLocation & ".bak")
        Catch exUpdateHandler As Exception
            Dim exErrorData As Exception = exUpdateHandler
            strDiagnostics13 = exErrorData.Message
            DiagnosticsLoad(13)
            strUpdateStatus = "An error has occurred while renaming the current application"
            Console.WriteLine(strUpdateStatus)
        End Try
        Try
            strUpdateStatus = "Applying update"
            Console.WriteLine(strUpdateStatus)
            ZipFile.ExtractToDirectory(strDownloadLocation, strProductDirectory)
        Catch exUpdateHandler As Exception
            Dim exErrorData As Exception = exUpdateHandler
            strDiagnostics14 = exErrorData.Message
            DiagnosticsLoad(14)
            strUpdateStatus = "An error has occurred while extracting the update file"
            Console.WriteLine(strUpdateStatus)
        End Try
        Try
            strUpdateStatus = "Deleting update file"
            Console.WriteLine(strUpdateStatus)
            File.Delete(strDownloadLocation)
        Catch exUpdateHandler As Exception
            Dim exErrorData As Exception = exUpdateHandler
            strDiagnostics15 = exErrorData.Message
            DiagnosticsLoad(15)
            strUpdateStatus = "An error has occurred while deleting the update file"
            Console.WriteLine(strUpdateStatus)
        End Try
    End Sub
End Module
