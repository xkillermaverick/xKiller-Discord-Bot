Imports Discord
Imports Discord.Commands
Imports Discord.WebSocket
Public Class LoggingService
    Public Sub New(dscBotClient As DiscordSocketClient, cmsBotCommand As CommandService)
        AddHandler dscBotClient.Log, AddressOf ClientLog
        AddHandler cmsBotCommand.CommandExecuted, AddressOf CommandLog
    End Sub
    ''' <summary>
    ''' Log client events to the console
    ''' </summary>
    Public Shared Function ClientLog(lgmClientData As LogMessage) As Task
        Console.WriteLine(lgmClientData.ToString)
        Return Task.CompletedTask
    End Function
    ''' <summary>
    ''' Log command error
    ''' PLEASE DO NOT IMPLEMENT THIS AS IS 
    ''' Currently this simply the default error reason to eithe the console or the channel the command was invoked in
    ''' </summary>
    Private Function CommandLog(optCommandInfo As [Optional](Of CommandInfo), icmctContextData As ICommandContext, irtResultData As IResult) As Task
        If irtResultData.IsSuccess Then Return Task.CompletedTask
        Select Case irtResultData.Error.Value
            Case CommandError.UnknownCommand : Return Task.CompletedTask
            Case CommandError.ParseFailed : icmctContextData.Channel.SendMessageAsync(irtResultData.ErrorReason)
            Case CommandError.BadArgCount : Console.WriteLine(irtResultData.ErrorReason)
            Case CommandError.ObjectNotFound : icmctContextData.Channel.SendMessageAsync(irtResultData.ErrorReason)
            Case CommandError.MultipleMatches : Console.WriteLine(irtResultData.ErrorReason)
            Case CommandError.UnmetPrecondition : icmctContextData.Channel.SendMessageAsync(irtResultData.ErrorReason)
            Case CommandError.Exception : Console.WriteLine(irtResultData.ErrorReason)
            Case CommandError.Unsuccessful : icmctContextData.Channel.SendMessageAsync(irtResultData.ErrorReason)
        End Select
        Return Task.CompletedTask
    End Function
End Class