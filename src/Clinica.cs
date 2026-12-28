namespace VidaPet;

public class Clinica {
    private readonly List<Animal> _animais = new List<Animal>();
    private readonly List<Veterinario> _veterinarios = new List<Veterinario>();
    private readonly List<Consulta> _consultas = new List<Consulta>();
    private int _proximoCodigoAnimal = 1;
    private int _proximoCodigoConsulta = 1;

    public Animal CadastrarAnimal(string nome, Especie especie, int idade, string nomeTutor, string telefoneTutor) {
        Animal animal = new Animal(_proximoCodigoAnimal, nome, especie, idade, nomeTutor, telefoneTutor);
        _animais.Add(animal);
        _proximoCodigoAnimal++;
        return animal;
    }

    public void CadastrarVeterinario(Veterinario veterinario) {
        if (veterinario == null) {
            throw new ArgumentNullException(nameof(veterinario));
        }

        foreach (Veterinario item in _veterinarios) {
            if (item.Crmv.Equals(veterinario.Crmv, StringComparison.OrdinalIgnoreCase)) {
                throw new InvalidOperationException("CRMV já cadastrado. Informe outro CRMV.");
            }
        }

        _veterinarios.Add(veterinario);
    }

    public List<Animal> ListarAnimais() {
        return new List<Animal>(_animais);
    }

    public List<Veterinario> ListarVeterinarios() {
        return new List<Veterinario>(_veterinarios);
    }

    public Animal BuscarAnimal(int codigo) {
        foreach (Animal animal in _animais) {
            if (animal.Codigo == codigo) {
                return animal;
            }
        }

        throw new KeyNotFoundException("Animal não encontrado. Confira o código.");
    }

    public Veterinario BuscarVeterinario(string crmv) {
        if (string.IsNullOrWhiteSpace(crmv)) {
            throw new ArgumentException("Informe o CRMV do veterinário.");
        }

        foreach (Veterinario veterinario in _veterinarios) {
            if (veterinario.Crmv.Equals(crmv.Trim(), StringComparison.OrdinalIgnoreCase)) {
                return veterinario;
            }
        }

        throw new KeyNotFoundException("Veterinário não encontrado. Confira o CRMV.");
    }

    public Consulta BuscarConsulta(int codigo) {
        foreach (Consulta consulta in _consultas) {
            if (consulta.Codigo == codigo) {
                return consulta;
            }
        }

        throw new KeyNotFoundException("Consulta não encontrada. Confira o código.");
    }

    public Consulta AgendarConsulta(Animal animal, Veterinario veterinario, DateTime dataHora) {
        if (!_animais.Contains(animal)) {
            throw new InvalidOperationException("Cadastre o animal antes de agendar.");
        }

        if (!_veterinarios.Contains(veterinario)) {
            throw new InvalidOperationException("Cadastre o veterinário antes de agendar.");
        }

        ValidarAgendamento(veterinario, dataHora);

        Consulta consulta = new Consulta(_proximoCodigoConsulta, animal, veterinario, dataHora);
        _consultas.Add(consulta);
        _proximoCodigoConsulta++;
        return consulta;
    }

    public List<Consulta> ListarConsultasAgendadas() {
        List<Consulta> agendadas = new List<Consulta>();

        foreach (Consulta consulta in _consultas) {
            if (consulta.Situacao == SituacaoConsulta.Agendada) {
                agendadas.Add(consulta);
            }
        }

        return agendadas;
    }

    public List<Consulta> ListarConsultasDoVeterinario(Veterinario veterinario) {
        List<Consulta> agendadas = new List<Consulta>();

        foreach (Consulta consulta in _consultas) {
            if (consulta.Veterinario == veterinario && consulta.Situacao == SituacaoConsulta.Agendada) {
                agendadas.Add(consulta);
            }
        }

        return agendadas;
    }

    public List<Consulta> ConsultarAgendaDoDia(Veterinario veterinario) {
        List<Consulta> agenda = new List<Consulta>();

        foreach (Consulta consulta in ListarConsultasDoVeterinario(veterinario)) {
            if (consulta.DataHora.Date == DateTime.Today) {
                agenda.Add(consulta);
            }
        }

        return agenda;
    }

    private void ValidarAgendamento(Veterinario veterinario, DateTime dataHora) {
        if (dataHora < DateTime.Now) {
            throw new ArgumentException("A consulta não pode ser agendada no passado.");
        }

        if (dataHora.DayOfWeek == DayOfWeek.Saturday || dataHora.DayOfWeek == DayOfWeek.Sunday) {
            throw new ArgumentException("Agende de segunda a sexta-feira.");
        }

        if (dataHora.TimeOfDay < TimeSpan.FromHours(8) ||
            dataHora.TimeOfDay > TimeSpan.FromHours(18) - TimeSpan.FromMinutes(Consulta.DuracaoMinutos)) {
            throw new ArgumentException("Agende entre 08:00 e 17:30, considerando os 30 minutos de atendimento.");
        }

        DateTime horarioFinal = dataHora.AddMinutes(Consulta.DuracaoMinutos);

        foreach (Consulta consulta in ListarConsultasDoVeterinario(veterinario)) {
            if (dataHora < consulta.ObterHorarioFinal() && horarioFinal > consulta.DataHora) {
                throw new InvalidOperationException("O veterinário já possui uma consulta nesse intervalo. Escolha outro horário.");
            }
        }
    }
}
