namespace FinApp;

public partial class MainPage : ContentPage
{
    string passkey = string.Empty;

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnPasskeyEnter(object sender, EventArgs e)
    {
        Console.WriteLine(((Entry)sender).Text);
    }
}