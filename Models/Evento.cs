using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiCadastroEventos.Models;

public class Evento : INotifyPropertyChanged
{
	private string _nomeEvento = string.Empty;
	private DateTime _dataInicio = DateTime.Today;
	private DateTime _dataTermino = DateTime.Today;
	private int _numeroParticipantes = 1;
	private string _localEvento = string.Empty;
	private decimal _custoPorParticipante;

	public event PropertyChangedEventHandler? PropertyChanged;

	public string NomeEvento
	{
		get => _nomeEvento;
		set
		{
			if (_nomeEvento == value) return;
			_nomeEvento = value;
			OnPropertyChanged();
		}
	}

	public DateTime DataInicio
	{
		get => _dataInicio;
		set
		{
			if (_dataInicio == value) return;
			_dataInicio = value;
			OnPropertyChanged();
			OnPropertyChanged(nameof(Duracao));
			OnPropertyChanged(nameof(DuracaoEmDias));
			OnPropertyChanged(nameof(DuracaoFormatada));
		}
	}

	public DateTime DataTermino
	{
		get => _dataTermino;
		set
		{
			if (_dataTermino == value) return;
			_dataTermino = value;
			OnPropertyChanged();
			OnPropertyChanged(nameof(Duracao));
			OnPropertyChanged(nameof(DuracaoEmDias));
			OnPropertyChanged(nameof(DuracaoFormatada));
		}
	}

	public int NumeroParticipantes
	{
		get => _numeroParticipantes;
		set
		{
			var normalized = Math.Max(0, value);
			if (_numeroParticipantes == normalized) return;
			_numeroParticipantes = normalized;
			OnPropertyChanged();
			OnPropertyChanged(nameof(CustoTotal));
		}
	}

	public string LocalEvento
	{
		get => _localEvento;
		set
		{
			if (_localEvento == value) return;
			_localEvento = value;
			OnPropertyChanged();
		}
	}

	public decimal CustoPorParticipante
	{
		get => _custoPorParticipante;
		set
		{
			if (_custoPorParticipante == value) return;
			_custoPorParticipante = value < 0 ? 0 : value;
			OnPropertyChanged();
			OnPropertyChanged(nameof(CustoTotal));
		}
	}

	public TimeSpan Duracao => DataTermino.Date - DataInicio.Date;

	public int DuracaoEmDias => Duracao.Days;

	public string DuracaoFormatada
	{
		get
		{
			var dias = DuracaoEmDias;
			return dias == 1 ? "1 dia" : $"{dias} dias";
		}
	}

	public decimal CustoTotal => NumeroParticipantes * CustoPorParticipante;

	private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
		=> PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

