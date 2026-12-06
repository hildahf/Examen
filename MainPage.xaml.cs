namespace Examen;

public partial class MainPage : ContentPage
{

	public MainPage()
	{
		InitializeComponent();
	}

	private void OnSaludarClicked(object? sender, EventArgs e)
	{
		string nombre = entryNombre.Text;
		if (string.IsNullOrWhiteSpace(nombre))
		{
			labelSaludo.Text = "Error, ingrese su nombre";
		}
		else
		{
			labelSaludo.Text = $"¡Hola, {nombre}!";
		}
		
	}
}
