namespace VidaPet;

public class Veterinario : Usuario {
    private readonly string _crmv;
    public string Crmv {
        get { return _crmv; }
    }

    public Veterinario(string nome, string crmv) : base(nome) {
        if (string.IsNullOrWhiteSpace(crmv)) {
            throw new ArgumentException("Informe o CRMV do veterinário.");
        }
        _crmv = crmv.Trim();
    }

    public override string[] ObterOpcoesMenu() {
        string[] opcoes = {
            "1 - Consultar agenda do dia",
            "2 - Registrar consulta realizada",
            "0 - Voltar"
        };

        return opcoes;
    }
}
