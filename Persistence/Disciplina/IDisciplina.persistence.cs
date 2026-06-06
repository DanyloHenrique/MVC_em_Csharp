using Models;

public interface IDisciplinaPersistence
{
    public void Inserir(Disciplina disciplina);

    public HashSet<Disciplina> BuscarTodos();

    public void Deleter(int id);

    public Disciplina? Atualizar(int id, string? nome, int? cargaHoraria);
}