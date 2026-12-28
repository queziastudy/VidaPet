namespace VidaPet;

public class Recepcionista : Usuario {
    public Recepcionista(string nome) : base(nome) {
    }

    public override string[] ObterOpcoesMenu() {
        string[] opcoes = {
            "1 - Cadastrar veterinário",
            "2 - Cadastrar animal",
            "3 - Agendar consulta",
            "4 - Cancelar consulta",
            "0 - Voltar"
        };

        return opcoes;
    }
}
