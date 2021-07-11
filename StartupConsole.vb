Option Strict On
Module StartupConsole
    Sub Main()
        LicenseLoad()
        Console.Clear()
        ArgumentsLoad()
        Console.Clear()
        StartupSettings()
        Console.Clear()
        DeveloperCaller()
        Console.Clear()
        CheckServers()
        Console.Clear()
        CheckForUpdates()
        Console.Clear()
        ConsoleHub()
        Console.WriteLine()
        Try
            LoginService.StartAsync().GetAwaiter().GetResult()
        Catch exStartupConsole As Exception
            Dim exErrorData As Exception = exStartupConsole
            strDiagnostics0 = exErrorData.Message
            DiagnosticsLoad(0)
            Console.ForegroundColor = ConsoleColor.Red
            Console.WriteLine("The discord bot has failed to startup please check your setting file")
            Console.ResetColor()
        End Try
    End Sub
End Module
