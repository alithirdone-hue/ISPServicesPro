using CommunityToolkit.Mvvm.Messaging.Messages;

namespace ISPServicesPro.Maui.Messages;
public class LogoutMessage : ValueChangedMessage<bool?>
{
    public LogoutMessage(bool? value = null) : base(value)
    {
    }
}