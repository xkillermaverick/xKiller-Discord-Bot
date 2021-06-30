Imports Discord
Imports Discord.Commands

Public Class Developer
    Inherits ModuleBase(Of SocketCommandContext)

    <Command("ping")>
    <[Alias]("latency")>
    <Summary("Shows the websocket connection's latency and time it takes to send a message.")>
    <RequireBotPermission(ChannelPermission.SendMessages)>
    Public Async Function PingAsync() As Task
        Dim swStopwatch = Stopwatch.StartNew()
        Dim strClientLatency = Context.Client.Latency.ToString
        Dim iumBotMessage = Await ReplyAsync($"**Websocket latency**: " & strClientLatency & " ms" & Chr(10) & "**Response**: ...")
        swStopwatch.Stop()
        Dim strStopWatchElapsedTime = swStopwatch.Elapsed.TotalMilliseconds.ToString
        Await iumBotMessage.ModifyAsync(Sub(msgpBotMessage) msgpBotMessage.Content = $"**Websocket latency**: " & strClientLatency & " ms" & Chr(10) & "**Response**: " & strStopWatchElapsedTime & " ms")
    End Function
End Class
