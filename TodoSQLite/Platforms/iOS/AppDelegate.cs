using Foundation;
using PersonalityQuizSQLite;

namespace PersonalityQuizSQLite.Platforms.iOS;

[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate
{
	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
