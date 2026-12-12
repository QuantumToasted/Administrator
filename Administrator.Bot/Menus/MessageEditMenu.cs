using Disqord;
using Disqord.Bot;
using Disqord.Gateway;
using Microsoft.Extensions.DependencyInjection;

namespace Administrator.Bot;

public sealed class MessageEditMenu(MessageEditView view, IUserInteraction interaction) 
    : AdminInteractionMenu(view, interaction)
{
    public DiscordBotBase Bot { get; } = (DiscordBotBase) interaction.Client;
    
    public InteractionReceivedEventArgs? LastEventArgs { get; private set; }

    public override LocalMessageBase CreateLocalMessage()
    {
        var baseMessage = base.CreateLocalMessage();
        if (view.Message is LocalInteractionMessageResponse { IsEphemeral: true })
        {
            (baseMessage as LocalInteractionMessageResponse)?.WithIsEphemeral();
        }

        return baseMessage;
    }

    protected override async ValueTask<Snowflake> InitializeAsync(CancellationToken cancellationToken)
    {
        var id = await base.InitializeAsync(cancellationToken);
        var bot = (DiscordBotBase) Client;
        var service = bot.Services.GetRequiredService<MessageEditViewService>();
        service.Views[id] = (MessageEditView) View!;
        return id;
    }

    protected override ValueTask HandleInteractionAsync(InteractionReceivedEventArgs e)
    {
        LastEventArgs = e;
        return base.HandleInteractionAsync(e);
    }
}