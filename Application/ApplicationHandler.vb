Imports System.IO
Imports System.Net
Imports System.Threading
Imports System.Environment
Imports System.Reflection

Module ApplicationHandler
    Public intInstallType As Integer = 1
    Public strToken As String = "Null"
    Public strPrefix As String = "Null"
    Public strUpdate As String = "Null"
    Public strDeveloper As String = "Null"
    Public strUpdateStatus As String = "Null"
    Public strOnlineMessage As String = "Null"
    Public strProductDeveloper As String = CType(Attribute.GetCustomAttribute(Assembly.GetExecutingAssembly(), GetType(AssemblyCompanyAttribute), False), AssemblyCompanyAttribute).Company
    Public strSystemApplicationFolder As String = GetFolderPath(SpecialFolder.ApplicationData)
    Public strProductLocation As String = Process.GetCurrentProcess().MainModule.FileName
    Public strArguments() As String = GetCommandLineArgs()
    Public strProductDirectory As String = AppDomain.CurrentDomain.BaseDirectory
    Public strProductName As String = Assembly.GetEntryAssembly.GetName().Name
    Public strProductVersion As String = GetType(StartupConsole).Assembly.GetName().Version.ToString
    Public strProductCompanyFolder As String = Path.Combine(strSystemApplicationFolder, strProductDeveloper)
    Public strProductApplicationFolder As String = Path.Combine(strProductCompanyFolder, strProductName)
    Public strSettingsLocation As String = Path.Combine(strProductApplicationFolder, strProductName & ".ini")
    Public strDownloadLocation As String = Path.Combine(strProductDirectory, "xkdiscordbot-latest.zip")
    Public intServerStatus, intArgumentToken, intArgumentPrefix, intArgumentUpdate, intArgumentDeveloper As Integer
    Public strHashUrl As String = "https://engine.xkillerclan.com/applications/discord/hash.html"
    Public strVersionUrl As String = "https://engine.xkillerclan.com/applications/discord/version.html"
    Public strMessageUrl As String = "https://engine.xkillerclan.com/applications/discord/message.html"
    Public strDownloadUrl As String = "https://download.xkillerclan.com/applications/discord/windows/xkdiscordbot-latest.zip"
    Public strDiagnostics0, strDiagnostics1, strDiagnostics2, strDiagnostics3, strDiagnostics4, strDiagnostics5, strDiagnostics6, strDiagnostics7, strDiagnostics8, strDiagnostics9, strDiagnostics10, strDiagnostics11, strDiagnostics12, strDiagnostics13, strDiagnostics14, strDiagnostics15, strDiagnostics16 As String
    Public Sub ConsoleHub()
        Console.WriteLine("Welcome to " & strProductName)
        Console.WriteLine("Version: " & strProductVersion & " - " & strUpdateStatus)
        Console.WriteLine("Directory: " & strProductDirectory)
        Console.WriteLine("Prefix: " & strPrefix)
        Console.WriteLine("Token: " & strToken)
        Console.WriteLine("Message: " & strOnlineMessage)
    End Sub
    Public Sub CheckServers()
        Console.WriteLine(strProductName & " Server Validation")
        Try
            Console.WriteLine("Checking to see if our servers are online")
            strOnlineMessage = New WebClient().DownloadString(strMessageUrl)
            intServerStatus = 1
        Catch exApplicationHandler As Exception
            Dim exErrorData As Exception = exApplicationHandler
            strDiagnostics16 = exErrorData.Message
            intServerStatus = 0
            DiagnosticsLoad(16)
            strOnlineMessage = "Unable to donwload message"
            Console.WriteLine("Failed our servers are offline")
            Thread.Sleep(3000)
        End Try
    End Sub
    Public Sub LicenseLoad()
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
        Console.WriteLine(strProductName & " Argument Validation")
        intArgumentPrefix = Array.IndexOf(strArguments, "-p")
        intArgumentToken = Array.IndexOf(strArguments, "-t")
        intArgumentUpdate = Array.IndexOf(strArguments, "-u")
        intArgumentDeveloper = Array.IndexOf(strArguments, "-d")
        If Not intArgumentPrefix = -1 Then
            strPrefix = strArguments(intArgumentPrefix + 1)
        Else
            Console.WriteLine("The Prefix Argument was not found")
        End If
        If Not intArgumentToken = -1 Then
            strToken = strArguments(intArgumentToken + 1)
        Else
            Console.WriteLine("The Token Argument was not found")
        End If
        If Not intArgumentUpdate = -1 Then
            If strArguments(intArgumentUpdate + 1) = "False" Or strArguments(intArgumentUpdate + 1) = "True" Then
                strUpdate = strArguments(intArgumentUpdate + 1)
            Else
                Console.WriteLine("The Update Argument was invalid")
            End If
        Else
            Console.WriteLine("The Update Argument was not found")
        End If
        If Not intArgumentDeveloper = -1 Then
            If strArguments(intArgumentDeveloper + 1) = "False" Or strArguments(intArgumentDeveloper + 1) = "True" Or strArguments(intArgumentDeveloper + 1) = "Silenced" Then
                strDeveloper = strArguments(intArgumentDeveloper + 1)
            Else
                Console.WriteLine("The Developer Argument was invalid")
            End If
        Else
            Console.WriteLine("The Developer Argument was not found")
        End If
        Thread.Sleep(3000)
    End Sub
    Public Function DiagnosticsLoad(intDiagnosticsPoint As Integer) As Integer
        If strDeveloper.Equals("True", StringComparison.OrdinalIgnoreCase) Or strDeveloper.Equals("Silenced", StringComparison.OrdinalIgnoreCase) Then
            Console.Clear()
            Console.WriteLine(strProductName & " Developer Error Log")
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
            End If
            Thread.Sleep(5000)
        Else
            Return intDiagnosticsPoint = -1
        End If
        Return intDiagnosticsPoint = -2
    End Function
    Public Sub DeveloperCaller()
        If strDeveloper.Equals("True", StringComparison.OrdinalIgnoreCase) Then
            Console.WriteLine(strProductName & " Developer Console")
            Dim strDeveloperConsole As String = Console.ReadLine()
            If strDeveloperConsole.Equals("Exit", StringComparison.OrdinalIgnoreCase) Then
                Return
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
            ElseIf strDeveloperConsole.Equals("PublicStrings", StringComparison.OrdinalIgnoreCase) Then
                Console.WriteLine()
                Console.WriteLine("Discord Token: " & strToken)
                Console.WriteLine("Commands Prefix: " & strPrefix)
                Console.WriteLine("Update Mode: " & strUpdate)
                Console.WriteLine("Developer Mode: " & strDeveloper)
                Console.WriteLine("Update Status: " & strUpdateStatus)
                Console.WriteLine("Application Directory: " & strProductDirectory)
                Console.WriteLine("Application Name: " & strProductName)
                Console.WriteLine("Application Version: " & strProductVersion)
                Console.WriteLine("Application Settings Location: " & strSettingsLocation)
                Console.WriteLine("Application Executable Location: " & strProductLocation)
                Console.WriteLine("Product Update Location: " & strDownloadLocation)
                Console.WriteLine("Product Hash Url: " & strHashUrl)
                Console.WriteLine("Product Version Url: " & strVersionUrl)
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
