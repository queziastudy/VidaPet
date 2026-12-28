namespace VidaPet;

public class Animal {
    private readonly int _codigo;
    private readonly string _nome;
    private readonly Especie _especie;
    private readonly int _idade;
    private readonly string _nomeTutor;
    private readonly string _telefoneTutor;

    public int Codigo {
        get { return _codigo; }
    }
    public string Nome {
        get { return _nome; }
    }
    public Especie Especie {
        get { return _especie; }
    }
    public int Idade {
        get { return _idade; }
    }
    public string NomeTutor {
        get { return _nomeTutor; }
    }
    public string TelefoneTutor {
        get { return _telefoneTutor; }
    }

    public Animal(int codigo, string nome, Especie especie, int idade, string nomeTutor, string telefoneTutor) {
        if (codigo <= 0) {
            throw new ArgumentException("Código do animal inválido.");
        }
        if (string.IsNullOrWhiteSpace(nome)) {
            throw new ArgumentException("Informe o nome do animal.");
        }
        if (especie != Especie.Cao && especie != Especie.Gato) {
            throw new ArgumentException("Selecione cão ou gato.");
        }
        if (idade < 0) {
            throw new ArgumentException("A idade não pode ser negativa.");
        }
        if (string.IsNullOrWhiteSpace(nomeTutor)) {
            throw new ArgumentException("Informe o nome do tutor.");
        }
        if (string.IsNullOrWhiteSpace(telefoneTutor) || telefoneTutor.Trim().Length < 11 || telefoneTutor.Trim().Length > 14) {
            throw new ArgumentException("Informe um telefone válido com 11 a 14 caracteres, incluindo o DDD.");
        }

        int quantidadeDigitos = 0;
        foreach (char caractere in telefoneTutor) {
            if (char.IsDigit(caractere)) {
                quantidadeDigitos++;
            } else if (!"()+- ".Contains(caractere)) {
                throw new ArgumentException("Informe um telefone válido com 11 a 14 caracteres, incluindo o DDD.");
            }
        }

        if (quantidadeDigitos < 10) {
            throw new ArgumentException("Informe um telefone válido com 11 a 14 caracteres, incluindo o DDD.");
        }

        _codigo = codigo;
        _nome = nome.Trim();
        _especie = especie;
        _idade = idade;
        _nomeTutor = nomeTutor.Trim();
        _telefoneTutor = telefoneTutor.Trim();
    }
}
