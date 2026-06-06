using Models;

namespace Service;

public class DisciplinaService(IDisciplinaPersistence disciplinaPersistence)
{
    // private readonly DisciplinaRepository _disciplinaRepository = (DisciplinaRepository)disciplinaPersistence;
    public void Inserir(Disciplina disciplina)
    {
        Console.WriteLine($"{disciplina.Nome} - {disciplina.CargaHoraria}");
        disciplinaPersistence.Inserir(disciplina);
    }

    public HashSet<Disciplina> BuscarTodos()
    {
        return disciplinaPersistence.BuscarTodos();
    }

    public void Deletar(int id)
    {
        disciplinaPersistence.Deleter(id);
    }

    public Disciplina? Atualizar(int id, string? nome, int? cargaHoraria)
    {
        if(string.IsNullOrWhiteSpace(nome) && cargaHoraria == null)
        {
            throw new Exception("Nome e Carga Horário vazios. Impossível atualizar a disciplina");
        }

        return disciplinaPersistence.Atualizar(id, nome, cargaHoraria);
    }
}