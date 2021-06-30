Imports System.IO
Imports System.Net
Imports Discord
Imports Discord.Commands
Imports Discord.Webhook

Public Class Entertainment
    Inherits ModuleBase(Of SocketCommandContext)

    <Command("say")>
    <[Alias]("impersonate")>
    <Summary("Uses webhook to post messages, using the same avatar and nickname of the person.")>
    <RequireBotPermission(ChannelPermission.SendMessages)>
    <RequireBotPermission(ChannelPermission.ManageMessages)>
    <RequireBotPermission(ChannelPermission.ManageWebhooks)>
    Public Async Function ImpersonateAsync(igrSelectedUserID As IGuildUser, <Remainder> strUserMessage As String) As Task
        Dim intUserRequestMessages = 1
        Dim iebDeleteRequestMessages = Await Context.Channel.GetMessagesAsync(Context.Message, Direction.Around, intUserRequestMessages).FlattenAsync()
        Dim strSelectedUsername = igrSelectedUserID.Nickname
        Dim strSelectedAvatarUrl = igrSelectedUserID.GetAvatarUrl(ImageFormat.Auto)
        Dim wecDownloadClient = New WebClient
        Dim iwhCreatedWebhook = Await DirectCast(Context.Channel, ITextChannel).CreateWebhookAsync(name:=strSelectedUsername, avatar:=New MemoryStream(wecDownloadClient.DownloadData(strSelectedAvatarUrl)))
        Dim intWebhookId = iwhCreatedWebhook.Id
        Dim strWebhookToken = iwhCreatedWebhook.Token
        Dim dwcWebhookClient = New DiscordWebhookClient("https://discordapp.com/api/webhooks/" & intWebhookId & "/" & strWebhookToken)
        Await dwcWebhookClient.SendMessageAsync(strUserMessage)
        Await iwhCreatedWebhook.DeleteAsync
        Await DirectCast(Context.Channel, ITextChannel).DeleteMessagesAsync(iebDeleteRequestMessages)
    End Function
End Class
