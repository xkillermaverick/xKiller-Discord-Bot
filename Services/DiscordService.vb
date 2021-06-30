Imports System.Reflection
Imports Discord
Imports Discord.Commands
Imports Discord.WebSocket
Public Class DiscordService
    Private ReadOnly dscBotClientData As DiscordSocketClient
    Private ReadOnly cmsBotCommandService As CommandService
    Private ReadOnly isvcpBotProvider As IServiceProvider
    ''' <summary>
    ''' This adds a question mark reaction to invalid command attempts
    ''' Simply remove this line and the usage of <see cref="strUnknownCommand"/> in <see cref="HandleCommandAsync(SocketMessage)"/>
    ''' </summary>
    Private Const strCommandUnknown As String = "⛔"
    Private Const strCommandAccepted As String = "✅"
    Private Const strCommandRejected As String = "⚠️"
    Public Sub New(dscBotClientData As DiscordSocketClient, cmsBotCommandService As CommandService, isvcpBotProvider As IServiceProvider)
        Me.dscBotClientData = dscBotClientData
        Me.cmsBotCommandService = cmsBotCommandService
        Me.isvcpBotProvider = isvcpBotProvider
    End Sub
    ''' <summary>
    ''' While this example makes use of Dependency Injection, it is not necessarily required.
    ''' If you are not implementing DI, set the second parameter of AddModulesAsync() to Nothing
    ''' </summary>
    Public Async Function InitializeAsync() As Task
        Await cmsBotCommandService.AddModulesAsync(Assembly.GetEntryAssembly, isvcpBotProvider)
        AddHandler dscBotClientData.MessageReceived, AddressOf HandleCommandAsync 'Subscribe to the MessageReceived event
    End Function
    ''' <summary>
    ''' Process all incoming messages to determine if they are a command or not
    ''' </summary>
    ''' <param name="sktmIncomingMessage">Incoming Discord message - recieved from server channels and direct messages</param>
    Private Async Function HandleCommandAsync(sktmIncomingMessage As SocketMessage) As Task
        Dim skumUserMessage = TryCast(sktmIncomingMessage, SocketUserMessage)
        'Ignore system messages and messages from bot accounts
        If skumUserMessage Is Nothing OrElse skumUserMessage.Author.IsBot OrElse skumUserMessage.Author.IsWebhook Then Return
        Dim intArgumentPosition As Integer = 0
        Dim skcmctUserContext As New SocketCommandContext(dscBotClientData, skumUserMessage)
        'THIS IS WHERE YOUR PREFIX IS SET. IF YOU NEED TO CHANGE THE PREFIX YOU'D DO SO HERE
        If Not skumUserMessage.HasMentionPrefix(dscBotClientData.CurrentUser, intArgumentPosition) AndAlso Not skumUserMessage.HasStringPrefix(strPrefix, intArgumentPosition, StringComparison.OrdinalIgnoreCase) Then Return
        'This action is not necessary, doing this will ignore any white spaces between the prefix and the rest of the user input
        'This mean "?help" and "?    help" will both be treated the same.
        Dim strUserCommand As String = skumUserMessage.Content.Substring(intArgumentPosition).Trim
        'The trim above can be excluded and the command String can be replaced with argPos instead
        Dim irtCommandResult As IResult = Await cmsBotCommandService.ExecuteAsync(skcmctUserContext, strUserCommand, isvcpBotProvider)
        'Check to see if the result was successful or not.
        'If a command is set to RunMode.Async, IsSuccess will always return true. 
        'For that reason, the CommandService#CommandExecuted event should be hooked to handle post command execution logic
        'In this example, this is done in the LogService
        If Not irtCommandResult.IsSuccess Then
            If irtCommandResult.Error = CommandError.UnknownCommand Then
                Await skcmctUserContext.Message.AddReactionAsync(New Emoji(strCommandUnknown))
            Else
                Await skcmctUserContext.Message.AddReactionAsync(New Emoji(strCommandRejected))
                Await skcmctUserContext.Channel.SendMessageAsync(irtCommandResult.ErrorReason)
            End If
        Else
            Await skcmctUserContext.Message.AddReactionAsync(New Emoji(strCommandAccepted))
        End If
    End Function
End Class