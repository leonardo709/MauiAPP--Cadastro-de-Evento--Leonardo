using MauiCadastroEventos.Models;

namespace MauiCadastroEventos.Views;

public partial class CadastroEventoPage : ContentPage
{
	public CadastroEventoPage()
	{
		InitializeComponent();

		BindingContext = new Evento
		{
			DataInicio = DateTime.Today,
			DataTermino = DateTime.Today,
			NumeroParticipantes = 1
		};
	}

	private async void OnConcluirClicked(object sender, EventArgs e)
	{
		try
		{
			if (BindingContext is not Evento evento)
				throw new InvalidOperationException("Contexto de dados não encontrado.");

			if (string.IsNullOrWhiteSpace(evento.NomeEvento))
				throw new InvalidOperationException("Informe o nome do evento.");

			if (string.IsNullOrWhiteSpace(evento.LocalEvento))
				throw new InvalidOperationException("Informe o local do evento.");

			if (evento.DataTermino.Date < evento.DataInicio.Date)
				throw new InvalidOperationException("A data de término não pode ser menor que a data de início.");

			await Navigation.PushAsync(new ResumoEventoPage
			{
				BindingContext = evento
			});
		}
		catch (Exception ex)
		{
			await DisplayAlert("Ops", ex.Message, "OK");
		}
	}
}

