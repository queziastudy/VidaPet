namespace VidaPet;

public class Consulta {
    private readonly int _codigo;
    private readonly Animal _animal;
    private readonly Veterinario _veterinario;
    private readonly DateTime _dataHora;
    private const int _duracaoMinutos = 30;
    private SituacaoConsulta _situacao;
    private string _observacoes;

    public int Codigo {
        get { return _codigo; }
    }
    public Animal Animal {
        get { return _animal; }
    }
    public Veterinario Veterinario {
        get { return _veterinario; }
    }
    public DateTime DataHora {
        get { return _dataHora; }
    }
    public static int DuracaoMinutos {
        get { return _duracaoMinutos; }
    }
    public SituacaoConsulta Situacao {
        get { return _situacao; }
    }
    public string Observacoes {
        get { return _observacoes; }
    }

    public Consulta(int codigo, Animal animal, Veterinario veterinario, DateTime dataHora) {
        if (codigo <= 0) {
            throw new ArgumentException("Código da consulta inválido.");
        }
        if (animal == null) {
            throw new ArgumentNullException(nameof(animal));
        }
        if (veterinario == null) {
            throw new ArgumentNullException(nameof(veterinario));
        }

        _animal = animal;
        _veterinario = veterinario;
        _codigo = codigo;
        _dataHora = dataHora;
        _situacao = SituacaoConsulta.Agendada;
        _observacoes = "";
    }

    public void Cancelar() {
        if (_situacao != SituacaoConsulta.Agendada) {
            throw new InvalidOperationException("Somente consultas agendadas podem ser canceladas.");
        }
        _situacao = SituacaoConsulta.Cancelada;
    }

    public void Realizar(Veterinario veterinario, string observacoes) {
        if (_situacao != SituacaoConsulta.Agendada) {
            throw new InvalidOperationException("Somente consultas agendadas podem ser realizadas.");
        }
        if (_veterinario != veterinario) {
            throw new InvalidOperationException("Somente o veterinário responsável pode concluir esta consulta.");
        }
        if (observacoes == null) {
            throw new ArgumentNullException(nameof(observacoes));
        }

        _observacoes = observacoes;
        _situacao = SituacaoConsulta.Realizada;
    }

    public DateTime ObterHorarioFinal() {
        return _dataHora.AddMinutes(_duracaoMinutos);
    }
}
