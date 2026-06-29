namespace ANALISI1_3196324;

public partial class MainPage : ContentPage
{
    private static readonly Color DarkGreen = Color.FromArgb("#0B2F24");
    private static readonly Color PanelGreen = Color.FromArgb("#123D31");
    private static readonly Color Gold = Color.FromArgb("#D6B45A");

    public MainPage()
    {
        InitializeComponent();
        Title = "Informacion personal";
        BackgroundColor = DarkGreen;

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = new Thickness(28),
                Spacing = 18,
                Children =
                {
                    new Label { Text = "Datos personales", TextColor = Gold, FontSize = 32, FontAttributes = FontAttributes.Bold },
                    InfoRow("Nombre", "SAM MENDOZA"),
                    InfoRow("Direccion", "Lourdes, El Salvador"),
                    InfoRow("Telefono", "+503 6456-1303"),
                    InfoRow("Correo", "samgonzalez1720@example.com"),
                }
            }
        };
    }

    private static Border InfoRow(string label, string value) => new()
    {
        Stroke = Gold,
        StrokeThickness = 1,
        BackgroundColor = PanelGreen,
        Padding = new Thickness(16, 12),
        Content = new VerticalStackLayout
        {
            Spacing = 4,
            Children =
            {
                new Label { Text = label, TextColor = Gold, FontSize = 13 },
                new Label { Text = value, TextColor = Gold, FontSize = 20, FontAttributes = FontAttributes.Bold }
            }
        }
    };
}
