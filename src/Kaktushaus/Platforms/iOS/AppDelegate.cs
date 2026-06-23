using Foundation;
using UIKit;

namespace Kaktushaus;

[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate
{
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

    public override bool OpenUrl(UIApplication application, NSUrl url, NSDictionary options)
    {
        DeepLinkHandler.Handle(url.AbsoluteString);
        return true;
    }
}
