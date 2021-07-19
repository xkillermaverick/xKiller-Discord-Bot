Imports Discord
Imports Discord.Commands
Imports Discord.Addons.CommandsExtension

Public Class Information
    Inherits ModuleBase(Of SocketCommandContext)
    Private ReadOnly cmsReadOnlyCommandService As CommandService
    Public Sub New(cmsFullAccessCommandService As CommandService)
        cmsReadOnlyCommandService = cmsFullAccessCommandService
    End Sub
    <Command("help")>
    <[Alias]("assist")>
    <Summary("Shows the enbeded help menu in the relevent discord channel.")>
    <RequireBotPermission(ChannelPermission.SendMessages)>
    Public Async Function HelpAsync(<Remainder> Optional strUserSelectedCommand As String = Nothing) As Task
        Dim helpEmbed = cmsReadOnlyCommandService.GetDefaultHelpEmbed(strUserSelectedCommand, strPrefix)
        Await Context.Channel.SendMessageAsync(embed:=helpEmbed)
    End Function

End Class

