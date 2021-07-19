Imports System.IO
Imports System.Threading
Imports System.Environment
Imports System.Reflection
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Security.Cryptography

Module ApplicationHandler
    Public intInstallType As Integer = 2
    Public strToken As String = "Null"
    Public strPrefix As String = "Null"
    Public strUpdate As String = "Null"
    Public strDeveloper As String = "Null"
    Public strDatabase As String = "Null"
    Public strUpdateStatus As String = "Null"
    Public strOnlineMessage As String = "Null"
    Public strOperatingSystem As String = "Null"
    Public strInstallName() As String = {"User Installed", "System Installed", "Controlled by external application"}
    Public intServerStatus, intArgumentToken, intArgumentPrefix, intArgumentUpdate, intArgumentDeveloper, intArgumentControl As Integer
    Public strProductDeveloper As String = CType(Attribute.GetCustomAttribute(Assembly.GetExecutingAssembly(), GetType(AssemblyCompanyAttribute), False), AssemblyCompanyAttribute).Company
    Public blnWindows As Boolean = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
    Public blnMac As Boolean = RuntimeInformation.IsOSPlatform(OSPlatform.OSX)
    Public blnLinux As Boolean = RuntimeInformation.IsOSPlatform(OSPlatform.Linux)
    Public strSystemApplicationFolder As String = GetFolderPath(SpecialFolder.ApplicationData)
    Public strProductLocation As String = Process.GetCurrentProcess().MainModule.FileName
    Public strArguments() As String = GetCommandLineArgs()
    Public strProductDirectory As String = AppDomain.CurrentDomain.BaseDirectory
    Public strProductName As String = Assembly.GetEntryAssembly.GetName().Name
    Public strProductVersion As String = GetType(ControlConsole).Assembly.GetName().Version.ToString
    Public strInstallType As String = strInstallName(intInstallType)
    Public strUpdateFileName As String = strProductName & ".zip"
    Public strUpdateVersion As String = strProductVersion
    Public strProductCompanyFolder As String = Path.Combine(strSystemApplicationFolder, strProductDeveloper)
    Public strProductApplicationFolder As String = Path.Combine(strProductCompanyFolder, strProductName)
    Public strSettingsLocation As String = Path.Combine(strProductApplicationFolder, strProductName & ".ini")
    Public strDatabaseLocation As String = Path.Combine(strProductApplicationFolder, strProductName & ".json")
    Public strDownloadLocation As String = Path.Combine(strProductApplicationFolder, strUpdateFileName)
    Public strDatabaseUrl As String = "https://engine.xkillerclan.com/applications/discord/database.json"
    Public strApplicationUrl As String = "https://engine.xkillerclan.com/applications/discord/application.json"
    Public strDownloadUrl As String = "https://download.xkillerclan.com/applications/discord/" & strOperatingSystem & "/" & strUpdateFileName
    Public strDiagnostics0, strDiagnostics1, strDiagnostics2, strDiagnostics3, strDiagnostics4, strDiagnostics5, strDiagnostics6, strDiagnostics7, strDiagnostics8, strDiagnostics9, strDiagnostics10, strDiagnostics11, strDiagnostics12, strDiagnostics13, strDiagnostics14, strDiagnostics15, strDiagnostics16, strDiagnostics17, strDiagnostics18, strDiagnostics19, strDiagnostics20, strDiagnostics21, strDiagnostics22 As String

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

    Public Sub ApplicationPrerequisites()
        If Not Directory.Exists(strProductApplicationFolder) Then
            Directory.CreateDirectory(strProductApplicationFolder)
        End If
        If blnWindows Then
            strOperatingSystem = "Windows"
        ElseIf blnMac Then
            strOperatingSystem = "Mac"
        ElseIf blnLinux Then
            strOperatingSystem = "Linux"
        Else
            strOperatingSystem = "Unknown"
        End If
    End Sub

    Public Sub ConsoleStartup()
        Console.Clear()
        Console.WriteLine("Welcome to " & strProductName)
        Console.WriteLine("Default Prefix: " & strPrefix)
        Console.WriteLine("Discord Token: " & strToken)
        Console.WriteLine("Install Mode: " & strInstallType)
        Console.WriteLine("Operating System: " & strOperatingSystem)
        Console.WriteLine("Console Version: " & strProductVersion & " - " & strUpdateStatus)
        Console.WriteLine("Latest Version: " & strUpdateVersion)
        Console.WriteLine("Online Message: " & strOnlineMessage)
        Console.WriteLine()
        Try
            StartupService.StartAsync().GetAwaiter().GetResult()
        Catch exApplicationHandler As Exception
            Dim exErrorData As Exception = exApplicationHandler
            strDiagnostics0 = exErrorData.Message
            DiagnosticsLoad(0)
        End Try
    End Sub

    Public Sub LicenseLoad()
        Console.Clear()
        Console.WriteLine(strProductName & " License Agreement")
        Console.WriteLine("The MIT License (MIT)")
        Console.WriteLine()
        Console.WriteLine("Copyright © 2018 Anu6is")
        Console.WriteLine("Copyright © 2021 xKillerMaveick")
        Console.WriteLine("Copyright © 2021 xKiller Clan")
        Console.WriteLine()
        Console.WriteLine("Permission Is hereby granted, free Of charge, To any person obtaining a copy Of this software And associated documentation files (the 'Software'), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, And/Or sell copies of the Software, And to permit persons to whom the Software Is furnished to do so, subject to the following conditions")
        Console.WriteLine()
        Console.WriteLine("The above copyright notice And this permission notice shall be included in all copies Or substantial portions of the Software.")
        Console.WriteLine()
        Console.WriteLine("THE SOFTWARE Is PROVIDED 'AS IS', WITHOUT WARRANTY Of ANY KIND, EXPRESS Or IMPLIED, INCLUDING BUT Not LIMITED To THE WARRANTIES Of MERCHANTABILITY, FITNESS For A PARTICULAR PURPOSE And NONINFRINGEMENT. In NO Event SHALL THE AUTHORS Or COPYRIGHT HOLDERS BE LIABLE For ANY CLAIM, DAMAGES Or OTHER LIABILITY, WHETHER In AN ACTION Of CONTRACT, TORT Or OTHERWISE, ARISING FROM, OUT OF Or IN CONNECTION WITH THE SOFTWARE Or THE USE Or OTHER DEALINGS IN THE SOFTWARE.")
        Console.WriteLine()
        If File.Exists(strSettingsLocation) Then
            Thread.Sleep(5000)
        Else
            Console.Write("Press <Enter> to continue... ")
            Do While Console.ReadKey().Key <> ConsoleKey.Enter
            Loop
        End If
    End Sub

    Public Sub ArgumentsLoad()
        Console.Clear()
        Console.WriteLine(strProductName & " Argument Validation")
        intArgumentPrefix = Array.IndexOf(strArguments, "-p")
        intArgumentToken = Array.IndexOf(strArguments, "-t")
        intArgumentUpdate = Array.IndexOf(strArguments, "-u")
        intArgumentControl = Array.IndexOf(strArguments, "-c")
        intArgumentDeveloper = Array.IndexOf(strArguments, "-d")
        If intArgumentPrefix = -1 And intArgumentToken = -1 And intArgumentUpdate = -1 And intArgumentControl = -1 And intArgumentDeveloper = -1 Then
            Console.ForegroundColor = ConsoleColor.Blue
            Console.WriteLine("No Arguments were found or is unsupported by the system")
            Console.ResetColor()
            Return
        End If
        If Not intArgumentPrefix = -1 Then
            strPrefix = strArguments(intArgumentPrefix + 1)
        Else
            Console.ForegroundColor = ConsoleColor.Blue
            Console.WriteLine("The Prefix Argument was not found")
            Console.ResetColor()
        End If
        If Not intArgumentToken = -1 Then
            strToken = strArguments(intArgumentToken + 1)
        Else
            Console.ForegroundColor = ConsoleColor.Blue
            Console.WriteLine("The Token Argument was not found")
            Console.ResetColor()
        End If
        If Not intArgumentUpdate = -1 Then
            If strArguments(intArgumentUpdate + 1) = "False" Or strArguments(intArgumentUpdate + 1) = "True" Then
                strUpdate = strArguments(intArgumentUpdate + 1)
            Else
                Console.ForegroundColor = ConsoleColor.Yellow
                Console.WriteLine("The Update Argument was invalid")
                Console.ResetColor()
            End If
        Else
            Console.ForegroundColor = ConsoleColor.Blue
            Console.WriteLine("The Update Argument was not found")
            Console.ResetColor()
        End If
        If Not intArgumentControl = -1 Then
            If strArguments(intArgumentControl + 1) = "0" Or strArguments(intArgumentControl + 1) = "1" Or strArguments(intArgumentControl + 1) = "2" Then
                intInstallType = Convert.ToInt32(strArguments(intArgumentControl + 1))
            Else
                Console.ForegroundColor = ConsoleColor.Yellow
                Console.WriteLine("The Control Argument was invalid")
                Console.ResetColor()
            End If
        Else
            Console.ForegroundColor = ConsoleColor.Blue
            Console.WriteLine("The Control Argument was not found")
            Console.ResetColor()
        End If
        If Not intArgumentDeveloper = -1 Then
            If strArguments(intArgumentDeveloper + 1) = "False" Or strArguments(intArgumentDeveloper + 1) = "True" Or strArguments(intArgumentDeveloper + 1) = "Silent" Then
                strDeveloper = strArguments(intArgumentDeveloper + 1)
            Else
                Console.ForegroundColor = ConsoleColor.Yellow
                Console.WriteLine("The Developer Argument was invalid")
                Console.ResetColor()
            End If
        Else
            Console.ForegroundColor = ConsoleColor.Blue
            Console.WriteLine("The Developer Argument was not found")
            Console.ResetColor()
        End If
        Thread.Sleep(3000)
    End Sub

    Public Function DiagnosticsLoad(intDiagnosticsPoint As Integer) As Integer
        If strDeveloper.Equals("True", StringComparison.OrdinalIgnoreCase) Or strDeveloper.Equals("Silent", StringComparison.OrdinalIgnoreCase) Then
            Console.Clear()
            Console.WriteLine(strProductName & " Developer Error Log")
            Console.ForegroundColor = ConsoleColor.Red
            If intDiagnosticsPoint = 0 Then
                Console.WriteLine(strDiagnostics0)
            ElseIf intDiagnosticsPoint = 1 Then
                Console.WriteLine(strDiagnostics1)
            ElseIf intDiagnosticsPoint = 2 Then
                Console.WriteLine(strDiagnostics2)
            ElseIf intDiagnosticsPoint = 3 Then
                Console.WriteLine(strDiagnostics3)
            ElseIf intDiagnosticsPoint = 4 Then
                Console.WriteLine(strDiagnostics4)
            ElseIf intDiagnosticsPoint = 5 Then
                Console.WriteLine(strDiagnostics5)
            ElseIf intDiagnosticsPoint = 6 Then
                Console.WriteLine(strDiagnostics6)
            ElseIf intDiagnosticsPoint = 7 Then
                Console.WriteLine(strDiagnostics7)
            ElseIf intDiagnosticsPoint = 8 Then
                Console.WriteLine(strDiagnostics8)
            ElseIf intDiagnosticsPoint = 9 Then
                Console.WriteLine(strDiagnostics9)
            ElseIf intDiagnosticsPoint = 10 Then
                Console.WriteLine(strDiagnostics10)
            ElseIf intDiagnosticsPoint = 11 Then
                Console.WriteLine(strDiagnostics11)
            ElseIf intDiagnosticsPoint = 12 Then
                Console.WriteLine(strDiagnostics12)
            ElseIf intDiagnosticsPoint = 13 Then
                Console.WriteLine(strDiagnostics13)
            ElseIf intDiagnosticsPoint = 14 Then
                Console.WriteLine(strDiagnostics14)
            ElseIf intDiagnosticsPoint = 15 Then
                Console.WriteLine(strDiagnostics15)
            ElseIf intDiagnosticsPoint = 16 Then
                Console.WriteLine(strDiagnostics16)
            ElseIf intDiagnosticsPoint = 17 Then
                Console.WriteLine(strDiagnostics17)
            ElseIf intDiagnosticsPoint = 18 Then
                Console.WriteLine(strDiagnostics18)
            ElseIf intDiagnosticsPoint = 19 Then
                Console.WriteLine(strDiagnostics19)
            ElseIf intDiagnosticsPoint = 20 Then
                Console.WriteLine(strDiagnostics20)
            ElseIf intDiagnosticsPoint = 21 Then
                Console.WriteLine(strDiagnostics21)
            ElseIf intDiagnosticsPoint = 22 Then
                Console.WriteLine(strDiagnostics22)
            End If
            Console.ResetColor()
            Thread.Sleep(5000)
        Else
            Console.Clear()
            Console.WriteLine(strProductName & " Error Log")
            If intDiagnosticsPoint = 0 Then
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine("The discord bot has failed to startup please check your setting file")
                Console.ResetColor()
            ElseIf intDiagnosticsPoint = 1 Then
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine("There was an error attempting to reading your settings file")
                Console.ResetColor()
            ElseIf intDiagnosticsPoint = 2 Then
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine("There was an error reading the product name in the settings file")
                Console.ResetColor()
            ElseIf intDiagnosticsPoint = 3 Then
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine("There was an error reading the prefix you set in the settings file")
                Console.ResetColor()
            ElseIf intDiagnosticsPoint = 4 Then
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine("There was an error reading your discord token in the settings file")
                Console.ResetColor()
            ElseIf intDiagnosticsPoint = 5 Then
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine("There was an error reading your the update setting in the settings file")
                Console.ResetColor()
            ElseIf intDiagnosticsPoint = 6 Then
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine("There was an error reading your the developer setting in the settings file")
                Console.ResetColor()
            ElseIf intDiagnosticsPoint = 7 Then
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine("There was an error attempting to repairing your settings file")
                Console.ResetColor()
            ElseIf intDiagnosticsPoint = 8 Then
                strUpdateStatus = "An error has occurred while renaming the current application"
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
            ElseIf intDiagnosticsPoint = 9 Then
                strUpdateStatus = "Unable to communicate with our servers"
                Console.ForegroundColor = ConsoleColor.Yellow
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
            ElseIf intDiagnosticsPoint = 10 Then
                strUpdateStatus = "An error has occurred while deleting the old update file"
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
            ElseIf intDiagnosticsPoint = 11 Then
                strUpdateStatus = "An error has occurred while downloading the update file"
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
            ElseIf intDiagnosticsPoint = 12 Then
                strUpdateStatus = "An error has occurred while verifying the update file"
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
            ElseIf intDiagnosticsPoint = 13 Then
                strUpdateStatus = "An error has occurred while renaming the current application"
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
            ElseIf intDiagnosticsPoint = 14 Then
                strUpdateStatus = "An error has occurred while extracting the update file"
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
            ElseIf intDiagnosticsPoint = 15 Then
                strUpdateStatus = "An error has occurred while deleting the update file"
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
            ElseIf intDiagnosticsPoint = 16 Then
                intServerStatus = 0
                strOnlineMessage = "Unable to donwload message"
                Console.ForegroundColor = ConsoleColor.Yellow
                Console.WriteLine("Unable to communicate with our servers")
                Console.ResetColor()
            ElseIf intDiagnosticsPoint = 17 Then
                Console.ForegroundColor = ConsoleColor.Yellow
                Console.WriteLine("Unable to communicate with our servers")
                Console.ResetColor()
            ElseIf intDiagnosticsPoint = 18 Then
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine("There was an error attempting to reading your database file")
                Console.ResetColor()
            ElseIf intDiagnosticsPoint = 19 Then
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine("There was an error reading the product name in the database file")
                Console.ResetColor()
            ElseIf intDiagnosticsPoint = 20 Then
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine("There was an error reading the prefix you set in the database file")
                Console.ResetColor()
            ElseIf intDiagnosticsPoint = 21 Then
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine("There was an error attempting to repairing your database file")
                Console.ResetColor()
            ElseIf intDiagnosticsPoint = 22 Then
                strUpdateStatus = "Unable to communicate with our servers"
                Console.ForegroundColor = ConsoleColor.Yellow
                Console.WriteLine(strUpdateStatus)
                Console.ResetColor()
            End If
            Thread.Sleep(3000)
        End If
        Return intDiagnosticsPoint = -1
    End Function

    Public Sub DeveloperCaller()
        If strDeveloper.Equals("True", StringComparison.OrdinalIgnoreCase) Then
            Console.Clear()
            Console.WriteLine(strProductName & " Developer Console")
            Console.Write(strProductDirectory & ">")
            Dim strDeveloperConsole As String = Console.ReadLine()
            If strDeveloperConsole.Equals("Exit", StringComparison.OrdinalIgnoreCase) Then
                Return
            ElseIf strDeveloperConsole.Equals("CheckForUpdatesLite", StringComparison.OrdinalIgnoreCase) Then
                Console.WriteLine()
                CheckForUpdatesLite()
                Console.Write("Press <Enter> to continue... ")
                Do While Console.ReadKey().Key <> ConsoleKey.Enter
                Loop
                Console.Clear()
                DeveloperCaller()
            ElseIf strDeveloperConsole.Equals("CheckServers", StringComparison.OrdinalIgnoreCase) Then
                Console.WriteLine()
                CheckMessage()
                Console.Write("Press <Enter> to continue... ")
                Do While Console.ReadKey().Key <> ConsoleKey.Enter
                Loop
                Console.Clear()
                DeveloperCaller()
            ElseIf strDeveloperConsole.Equals("CheckForUpdates", StringComparison.OrdinalIgnoreCase) Then
                Console.WriteLine()
                CheckForUpdates()
                Console.Write("Press <Enter> to continue... ")
                Do While Console.ReadKey().Key <> ConsoleKey.Enter
                Loop
                Console.Clear()
                DeveloperCaller()
            ElseIf strDeveloperConsole.Equals("DownloadUpdate", StringComparison.OrdinalIgnoreCase) Then
                Console.WriteLine()
                DownloadUpdate()
                Console.Write("Press <Enter> to continue... ")
                Do While Console.ReadKey().Key <> ConsoleKey.Enter
                Loop
                Console.Clear()
                DeveloperCaller()
            ElseIf strDeveloperConsole.Equals("ApplyUpdate", StringComparison.OrdinalIgnoreCase) Then
                Console.WriteLine()
                ApplyUpdate()
                Console.Write("Press <Enter> to continue... ")
                Do While Console.ReadKey().Key <> ConsoleKey.Enter
                Loop
                Console.Clear()
                DeveloperCaller()
            ElseIf strDeveloperConsole.Equals("RepairSettings", StringComparison.OrdinalIgnoreCase) Then
                Console.WriteLine()
                RepairSettings()
                Console.Write("Press <Enter> to continue... ")
                Do While Console.ReadKey().Key <> ConsoleKey.Enter
                Loop
                Console.Clear()
                DeveloperCaller()
            ElseIf strDeveloperConsole.Equals("LoadupSettings", StringComparison.OrdinalIgnoreCase) Then
                Console.WriteLine()
                LoadupSettings()
                Console.Write("Press <Enter> to continue... ")
                Do While Console.ReadKey().Key <> ConsoleKey.Enter
                Loop
                Console.Clear()
                DeveloperCaller()
            ElseIf strDeveloperConsole.Equals("WriteSettings", StringComparison.OrdinalIgnoreCase) Then
                Console.WriteLine()
                WriteSettings()
                Console.Write("Press <Enter> to continue... ")
                Do While Console.ReadKey().Key <> ConsoleKey.Enter
                Loop
                Console.Clear()
                DeveloperCaller()
            ElseIf strDeveloperConsole.Equals("ConsoleSettings", StringComparison.OrdinalIgnoreCase) Then
                Console.WriteLine()
                ConsoleSettings()
                Console.Write("Press <Enter> to continue... ")
                Do While Console.ReadKey().Key <> ConsoleKey.Enter
                Loop
                Console.Clear()
                DeveloperCaller()
            ElseIf strDeveloperConsole.Equals("StartupSettings", StringComparison.OrdinalIgnoreCase) Then
                Console.WriteLine()
                StartupSettings()
                Console.Write("Press <Enter> to continue... ")
                Do While Console.ReadKey().Key <> ConsoleKey.Enter
                Loop
                Console.Clear()
                DeveloperCaller()
            ElseIf strDeveloperConsole.Equals("DownloadDatabase", StringComparison.OrdinalIgnoreCase) Then
                Console.WriteLine()
                DownloadDatabase()
                Console.Write("Press <Enter> to continue... ")
                Do While Console.ReadKey().Key <> ConsoleKey.Enter
                Loop
                Console.Clear()
                DeveloperCaller()
            ElseIf strDeveloperConsole.Equals("StartupDatabase", StringComparison.OrdinalIgnoreCase) Then
                Console.WriteLine()
                StartupDatabase()
                Console.Write("Press <Enter> to continue... ")
                Do While Console.ReadKey().Key <> ConsoleKey.Enter
                Loop
                Console.Clear()
                DeveloperCaller()
            ElseIf strDeveloperConsole.Equals("WriteDatabase", StringComparison.OrdinalIgnoreCase) Then
                Console.WriteLine()
                WriteDatabase()
                Console.Write("Press <Enter> to continue... ")
                Do While Console.ReadKey().Key <> ConsoleKey.Enter
                Loop
                Console.Clear()
                DeveloperCaller()
            ElseIf strDeveloperConsole.Equals("LoadupDatabase", StringComparison.OrdinalIgnoreCase) Then
                Console.WriteLine()
                LoadupDatabase()
                Console.Write("Press <Enter> to continue... ")
                Do While Console.ReadKey().Key <> ConsoleKey.Enter
                Loop
                Console.Clear()
                DeveloperCaller()
            ElseIf strDeveloperConsole.Equals("RepairDatabase", StringComparison.OrdinalIgnoreCase) Then
                Console.WriteLine()
                RepairDatabase()
                Console.Write("Press <Enter> to continue... ")
                Do While Console.ReadKey().Key <> ConsoleKey.Enter
                Loop
                Console.Clear()
                DeveloperCaller()
            ElseIf strDeveloperConsole.Equals("PublicValues", StringComparison.OrdinalIgnoreCase) Then
                Console.WriteLine()
                Console.WriteLine("Discord Token: " & strToken)
                Console.WriteLine("Commands Prefix: " & strPrefix)
                Console.WriteLine("Update Mode: " & strUpdate)
                Console.WriteLine("Prefix Database: " & strDatabase)
                Console.WriteLine("Install Name: ")
                For Each strElement As String In strInstallName
                    Console.Write(strElement & ", ")
                Next
                Console.WriteLine()
                Console.WriteLine("Application Integers: Server Status - " & intServerStatus & ", Argument Token - " & intArgumentToken & ", Install Type - " & intInstallType & ", Argument Prefix - " & intArgumentPrefix & ", Argument Update - " & intArgumentUpdate & ", Argument Developer - " & intArgumentDeveloper & ", Argument Control - " & intArgumentControl)
                Console.WriteLine("Install Type: " & strInstallType)
                Console.WriteLine("Update Status: " & strUpdateStatus)
                Console.WriteLine("Online Message: " & strOnlineMessage)
                Console.WriteLine("Developer Name: " & strProductDeveloper)
                Console.WriteLine("Operating System: " & strOperatingSystem)
                Console.WriteLine("Operating System Values: Windows - " & blnWindows & ", Mac - " & blnMac & ", Linux - " & blnLinux)
                Console.WriteLine("Resource Directory: " & strSystemApplicationFolder)
                Console.Write("Console Argument Values: ")
                For Each strElement As String In strArguments
                    Console.Write(strElement & ", ")
                Next
                Console.WriteLine()
                Console.WriteLine("Company Directory: " & strProductCompanyFolder)
                Console.WriteLine("Update File Name: " & strUpdateFileName)
                Console.WriteLine("Application Resource Directory: " & strProductApplicationFolder)
                Console.WriteLine("Application Directory: " & strProductDirectory)
                Console.WriteLine("Application Name: " & strProductName)
                Console.WriteLine("Application Version: " & strProductVersion)
                Console.WriteLine("Application Latest Version: " & strUpdateVersion)
                Console.WriteLine("Application Settings Location: " & strSettingsLocation)
                Console.WriteLine("Application Executable Location: " & strProductLocation)
                Console.WriteLine("Product Update Location: " & strDownloadLocation)
                Console.WriteLine("Product Database Url: " & strDatabaseUrl)
                Console.WriteLine("Product Settings Url: " & strApplicationUrl)
                Console.WriteLine("Product Download Url: " & strDownloadUrl)
                Console.Write("Press <Enter> to continue... ")
                Do While Console.ReadKey().Key <> ConsoleKey.Enter
                Loop
                Console.Clear()
                DeveloperCaller()
            Else
                Console.Clear()
                DeveloperCaller()
            End If
        End If
    End Sub

End Module
