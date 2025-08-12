using CommunityToolkit.Mvvm.Messaging.Messages;

namespace ISPServicesPro.Maui.Messages;

public class ProfilePictureChangedMessage : ValueChangedMessage<string>
{
    public ProfilePictureChangedMessage(string value) : base(value)
    {
    }
}
