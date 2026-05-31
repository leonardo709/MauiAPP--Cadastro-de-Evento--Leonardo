using Microsoft.Extensions.DependencyInjection;

using MauiCadastroEventos.Views;

namespace MauiCadastroEventos;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		var window = new Window(new NavigationPage(new CadastroEventoPage()));

#if WINDOWS
		// Força um "viewport" parecido com celular ao executar no Windows.
		window.Width = 420;
		window.Height = 860;
		window.MinimumWidth = 360;
		window.MinimumHeight = 720;
#endif

		return window;
	}
}
