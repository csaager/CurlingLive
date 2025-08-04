using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using Microsoft.Maui.ApplicationModel;

namespace CurlingLive.Pages;

public partial class MainPage : ContentPage
{
    string baseUrl = "https://mobile.curlit.com";

    public MainPage()
    {
        InitializeComponent();

        string param = Preferences.Default.Get("SelectedSeason", "");
        webView.Source = baseUrl + param;

        webView.Navigating += async (s, e) =>
        {
            if (e.Url.EndsWith(".pdf"))
            {
                e.Cancel = true;
                await Launcher.Default.OpenAsync(e.Url);
            }
        };
    }
}
