using CommunityToolkit.Mvvm.Messaging.Messages;

namespace ISPServicesPro.Maui.Messages;

public class LanguageChangedMessage : ValueChangedMessage<string?>
{
    public LanguageChangedMessage(string? value) : base(value)
    {
    }
}
