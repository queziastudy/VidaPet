namespace VidaPet;

public abstract class Usuario {
    private readonly string _nome;
    public string Nome {
        get { return _nome; }
    }

    protected Usuario(string nome) {
        if (string.IsNullOrWhiteSpace(nome)) {
            throw new ArgumentException("Informe um nome válido.");
        }
        _nome = nome.Trim();
    }

    public abstract string[] ObterOpcoesMenu();
}
