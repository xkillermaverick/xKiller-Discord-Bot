Imports System.Threading
Imports Discord
Imports Discord.Commands
Imports Discord.WebSocket
Imports Microsoft.Extensions.DependencyInjection
Public Class StartupService
    Public Shared Async Function StartAsync() As Task
        Await New StartupService().RunAsync()
    End Function
    'Login and connect to Discord
    Private Async Function RunAsync() As Task
        Using cfgsUserServices = ConfigureServices() 'Add required services to the Service Collection
            Dim dscBotServiceData = cfgsUserServices.GetRequiredService(Of DiscordSocketClient) 'Retrieve your client from the service collection
            cfgsUserServices.GetRequiredService(Of LoggingService) 'Instantiate your logging service
            Await dscBotServiceData.LoginAsync(TokenType.Bot, strToken)
            Await dscBotServiceData.StartAsync()
            Await cfgsUserServices.GetRequiredService(Of DiscordService).InitializeAsync() 'Initialize the command handling service
            Await Task.Delay(Timeout.Infinite)  'Infinite delay; Keeps the console open and the bot connected
        End Using
    End Function
    ''' <summary>
    ''' Dependency Injection is not a requirement, however, it's extremely useful when working with the <see cref="CommandService"/>.
    ''' Any services that your various command modules may require can simply be added to the <see cref="ServiceProvider"/> 
    ''' which allows for auto-injection into your service constructors.
    ''' 
    ''' Check out the DI guides for more info ~> https://docs.stillu.cc/guides/commands/dependency-injection.html
    ''' </summary>
    Private Shared Function ConfigureServices() As ServiceProvider
        Dim svcUserServices = New ServiceCollection
        With svcUserServices
            .AddSingleton(New DiscordSocketClient(New DiscordSocketConfig With {.LogLevel = LogSeverity.Verbose}))
            .AddSingleton(New CommandService(New CommandServiceConfig With {.LogLevel = LogSeverity.Verbose}))
            .AddSingleton(Of DiscordService)
            .AddSingleton(Of LoggingService)
        End With
        Return svcUserServices.BuildServiceProvider
    End Function
End Class
