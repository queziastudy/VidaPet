using System.Globalization;

namespace VidaPet;

public class Program {
    public static void Main() {
        Clinica clinica = new Clinica();
        Usuario recepcionista = new Recepcionista("Recepção");

        try {
            while (true) {
                Console.WriteLine("\n========== VIDAPET ==========");
                Console.WriteLine("1 - Recepcionista");
                Console.WriteLine("2 - Veterinário");
                Console.WriteLine("0 - Sair");
                int perfil = LerInteiro("Escolha o perfil: ");
                if (perfil == 0) {
                    return;
                }
                if (perfil == 1) ExecutarMenu(recepcionista, clinica);
                else if (perfil == 2) {
                    Veterinario? veterinario = SelecionarVeterinario(clinica, false);
                    if (veterinario != null) ExecutarMenu(veterinario, clinica);
                } else Console.WriteLine("Opção inválida. Escolha 0, 1 ou 2.");
            }
        } catch (EndOfStreamException) {
            Console.WriteLine("\nEntrada encerrada. Saindo do VidaPet...");
        }
    }

    private static void ExecutarMenu(Usuario usuario, Clinica clinica) {
        while (true) {
            Console.WriteLine($"\n=== Menu - {usuario.Nome} ===");

            foreach (string opcao in usuario.ObterOpcoesMenu())
                Console.WriteLine(opcao);

            int escolha = LerInteiro("Escolha uma opção: ");
            if (escolha == 0) {
                return;
            }

            try {
                if (usuario is Recepcionista) {
                    switch (escolha) {
                        case 1: CadastrarVeterinario(clinica); break;
                        case 2: CadastrarAnimal(clinica); break;
                        case 3: AgendarConsulta(clinica); break;
                        case 4: CancelarConsulta(clinica); break;
                        default: Console.WriteLine("Opção inválida. Escolha uma opção do menu."); break;
                    }
                } else if (usuario is Veterinario veterinario) {
                    switch (escolha) {
                        case 1: ExibirConsultas(clinica.ConsultarAgendaDoDia(veterinario)); break;
                        case 2: RegistrarConsultaRealizada(clinica, veterinario); break;
                        default: Console.WriteLine("Opção inválida. Escolha uma opção do menu."); break;
                    }
                }
            } catch (ArgumentException ex) {
                Console.WriteLine($"Erro: {ex.Message}");
            } catch (InvalidOperationException ex) {
                Console.WriteLine($"Erro: {ex.Message}");
            } catch (KeyNotFoundException ex) {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }
    }

    private static void CadastrarVeterinario(Clinica clinica) {
        Console.WriteLine("\n=== CADASTRO DE VETERINÁRIO ===");

        string nome;
        do {
            nome = LerTexto("Nome do veterinário (0 - Voltar): ");
            if (nome == "0") {
                return;
            }
            if (string.IsNullOrWhiteSpace(nome)) {
                Console.WriteLine("Informe um nome válido.");
            }
        } while (string.IsNullOrWhiteSpace(nome));

        do {
            string crmv = LerTexto("CRMV (0 - Voltar): ");
            if (crmv == "0") {
                return;
            }
            try {
                Veterinario veterinario = new Veterinario(nome, crmv);
                clinica.CadastrarVeterinario(veterinario);
                Console.WriteLine($"Veterinário {veterinario.Nome}, CRMV {veterinario.Crmv}, cadastrado com sucesso!");
                return;
            } catch (ArgumentException ex) {
                Console.WriteLine($"Erro: {ex.Message}");
            } catch (InvalidOperationException ex) {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        } while (true);
    }

    private static void CadastrarAnimal(Clinica clinica) {
        Console.WriteLine("\n=== CADASTRO DE ANIMAL ===");

        string nome;
        do {
            nome = LerTexto("Nome do animal (0 - Voltar): ");
            if (nome == "0") {
                return;
            }
            if (string.IsNullOrWhiteSpace(nome)) {
                Console.WriteLine("Informe o nome do animal.");
            }
        } while (string.IsNullOrWhiteSpace(nome));

        int especie;
        do {
            especie = LerInteiro("Espécie (1 - Cão | 2 - Gato): ");
            if (especie != 1 && especie != 2) {
                Console.WriteLine("Escolha 1 ou 2.");
            }
        } while (especie != 1 && especie != 2);

        int idade;
        do {
            idade = LerInteiro("Idade em anos completos: ");
            if (idade < 0) {
                Console.WriteLine("A idade não pode ser negativa.");
            }
        } while (idade < 0);

        string tutor;
        do {
            tutor = LerTexto("Nome do tutor: ");
            if (string.IsNullOrWhiteSpace(tutor)) {
                Console.WriteLine("Informe o nome do tutor.");
            }
        } while (string.IsNullOrWhiteSpace(tutor));

        do {
            string telefone = LerTexto("Telefone do tutor (0 - Voltar): ");
            if (telefone == "0") {
                return;
            }
            try {
                Animal animal = clinica.CadastrarAnimal(nome, especie == 1 ? Especie.Cao : Especie.Gato, idade, tutor, telefone);
                Console.WriteLine($"Animal {animal.Nome} cadastrado com sucesso! Código: {animal.Codigo}.");
                return;
            } catch (ArgumentException ex) {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        } while (true);
    }

    private static void AgendarConsulta(Clinica clinica) {
        Console.WriteLine("\n=== AGENDAMENTO DE CONSULTA ===");

        if (clinica.ListarAnimais().Count == 0) {
            Console.WriteLine("Nenhum animal cadastrado.");
            if (Confirmar("Cadastrar animal agora?")) CadastrarAnimal(clinica);
            return;
        }
        if (clinica.ListarVeterinarios().Count == 0) {
            Console.WriteLine("Nenhum veterinário cadastrado.");
            if (Confirmar("Cadastrar veterinário agora?")) CadastrarVeterinario(clinica);
            return;
        }

        Animal? animal = SelecionarAnimal(clinica);
        if (animal == null) {
            return;
        }
        Veterinario? veterinario = SelecionarVeterinario(clinica, true);
        if (veterinario == null) {
            return;
        }

        do {
            try {
                DateTime? dataHora = LerDataHora();
                if (dataHora == null) {
                    return;
                }
                Consulta consulta = clinica.AgendarConsulta(animal, veterinario, dataHora.Value);
                Console.WriteLine($"Consulta {consulta.Codigo} agendada com sucesso!");
                ExibirConsultas(new List<Consulta> { consulta });
                return;
            } catch (ArgumentException ex) {
                Console.WriteLine($"Erro: {ex.Message}");
            } catch (InvalidOperationException ex) {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        } while (true);
    }

    private static Animal? SelecionarAnimal(Clinica clinica) {
        while (true) {
            Console.WriteLine("\n=== ANIMAIS CADASTRADOS ===");
            foreach (Animal animal in clinica.ListarAnimais())
                Console.WriteLine($"{animal.Codigo} - {animal.Nome} (Tutor: {animal.NomeTutor})");
            int codigo = LerInteiro("\nCódigo do animal (0 - Voltar): ");
            if (codigo == 0) {
                return null;
            }
            try {
                return clinica.BuscarAnimal(codigo);
            } catch (KeyNotFoundException ex) {
                Console.WriteLine($"Erro: {ex.Message}");
                if (Confirmar("Cadastrar un novo animal?")) {
                    CadastrarAnimal(clinica);
                    return null;
                }
            }
        }
    }

    private static Veterinario? SelecionarVeterinario(Clinica clinica, bool permiteCadastro) {
        if (clinica.ListarVeterinarios().Count == 0) {
            Console.WriteLine("Nenhum veterinário cadastrado. Solicite o cadastro à recepção.");
            return null;
        }
        while (true) {
            Console.WriteLine("\n=== VETERINÁRIOS CADASTRADOS ===");
            if (permiteCadastro)
                foreach (Veterinario v in clinica.ListarVeterinarios())
                    Console.WriteLine($"{v.Crmv} - {v.Nome}");
            string crmv = LerTexto("\nCRMV (Enter vazio para voltar): ");
            if (crmv == "") {
                return null;
            }
            try {
                return clinica.BuscarVeterinario(crmv);
            } catch (KeyNotFoundException ex) {
                Console.WriteLine($"Erro: {ex.Message}");
                if (permiteCadastro && Confirmar("Acessar o cadastro de veterinários?")) {
                    CadastrarVeterinario(clinica);
                    return null;
                }
            }
        }
    }

    private static void CancelarConsulta(Clinica clinica) {
        Console.WriteLine("\n=== CANCELAMENTO DE CONSULTA ===");

        List<Consulta> agendadas = clinica.ListarConsultasAgendadas();
        ExibirConsultas(agendadas);
        if (agendadas.Count == 0) {
            return;
        }
        Consulta? consulta = SelecionarConsulta(clinica, null);
        if (consulta == null) {
            return;
        }
        if (Confirmar($"Cancelar a consulta {consulta.Codigo}?")) {
            consulta.Cancelar();
            Console.WriteLine("Consulta cancelada com sucesso. Horário liberado.");
        } else Console.WriteLine("Cancelamento não confirmado. Nenhuma alteração realizada.");
    }

    private static void RegistrarConsultaRealizada(Clinica clinica, Veterinario veterinario) {
        Console.WriteLine("\n=== REGISTRO DE CONSULTA REALIZADA ===");

        List<Consulta> agendadas = clinica.ListarConsultasDoVeterinario(veterinario);
        ExibirConsultas(agendadas);
        if (agendadas.Count == 0) {
            return;
        }
        Consulta? consulta = SelecionarConsulta(clinica, veterinario);
        if (consulta == null) {
            return;
        }
        ExibirConsultas(new List<Consulta> { consulta });
        string observacoes = LerTexto("Observações do atendimento: ");
        if (Confirmar("Confirmar conclusão do atendimento?")) {
            consulta.Realizar(veterinario, observacoes);
            Console.WriteLine("Consulta registrada como realizada com sucesso!");
        } else Console.WriteLine("Conclusão não confirmada. Nenhuma alteração realizada.");
    }

    private static Consulta? SelecionarConsulta(Clinica clinica, Veterinario? veterinario) {
        while (true) {
            int codigo = LerInteiro("Código da consulta (0 - Voltar): ");
            if (codigo == 0) {
                return null;
            }
            try {
                Consulta consulta = clinica.BuscarConsulta(codigo);
                if (consulta.Situacao != SituacaoConsulta.Agendada) {
                    throw new InvalidOperationException("A consulta não está agendada. Escolha outra consulta.");
                }
                if (veterinario != null && consulta.Veterinario != veterinario) {
                    throw new InvalidOperationException("A consulta não pertence à sua agenda. Escolha outra consulta.");
                }
                return consulta;
            } catch (KeyNotFoundException ex) {
                Console.WriteLine($"Erro: {ex.Message}");
            } catch (InvalidOperationException ex) {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }
    }

    private static void ExibirConsultas(List<Consulta> consultas) {
        if (consultas.Count == 0) {
            Console.WriteLine("Não há consultas agendadas.");
            return;
        }
        foreach (Consulta consulta in consultas.OrderBy(c => c.DataHora))
            Console.WriteLine($"{consulta.Codigo} | {consulta.DataHora:dd/MM/yyyy HH:mm} | " +
                $"Animal: {consulta.Animal.Nome} | Veterinário: {consulta.Veterinario.Nome} | {consulta.Situacao}");
    }

    private static string LerTexto(string mensagem) {
        Console.Write(mensagem);
        string? texto = Console.ReadLine();

        if (texto == null) {
            throw new EndOfStreamException();
        }

        return texto.Trim();
    }

    private static int LerInteiro(string mensagem) {
        while (true) {
            if (int.TryParse(LerTexto(mensagem), out int valor)) {
                return valor;
            }
            Console.WriteLine("Entrada inválida. Informe um número inteiro.");
        }
    }

    private static DateTime? LerDataHora() {
        while (true) {
            string entrada = LerTexto("Data e hora (dd/MM/yyyy HH:mm | 0 - Voltar): ");
            if (entrada == "0") {
                return null;
            }
            if (DateTime.TryParseExact(entrada, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dataHora)) {
                return dataHora;
            }
            Console.WriteLine("Data ou hora inválida. Utilize dd/MM/yyyy HH:mm.");
        }
    }

    private static bool Confirmar(string mensagem) {
        while (true) {
            string resposta = LerTexto(mensagem + " (S/N): ").ToUpperInvariant();
            if (resposta == "S") {
                return true;
            }
            if (resposta == "N") {
                return false;
            }
            Console.WriteLine("Informe S para sim ou N para não.");
        }
    }
}
