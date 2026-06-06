using Models;

namespace Persistence;

public class DisciplinaDAL : IDisciplinaPersistence
{
    public HashSet<Disciplina> Repository {get;set;} = [];

    public void Inserir(Disciplina disciplina)
    {
        this.Repository.Add(disciplina);
    }

    public HashSet<Disciplina> BuscarTodos()
    {
        return this.Repository;
    }

    public void Deleter(int id)
    {
        var disciplinaEncontrada = this.Repository.FirstOrDefault(d => d.Id == id);
        if(disciplinaEncontrada != null)
        {
            this.Repository.Remove(disciplinaEncontrada);
        }
    }

    public Disciplina? Atualizar(int id, string? nome, int? cargaHoraria)
    {
        var disciplinaEncontrada = this.Repository.FirstOrDefault(d => d.Id == id);

        if(disciplinaEncontrada == null) return null;

        string nomeFinal = nome ?? disciplinaEncontrada.Nome;
        int cargaFinal = cargaHoraria ?? disciplinaEncontrada.CargaHoraria;

        this.Repository.Remove(disciplinaEncontrada);
        var disciplinaAtualizada = new Disciplina(id, nomeFinal, cargaFinal);
        this.Repository.Add(disciplinaAtualizada);
        return disciplinaAtualizada;
    }
}