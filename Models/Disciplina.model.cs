using System.Data.Common;

namespace Models;

public class Disciplina(string nome, int cargaHoraria)
{
    public int Id {get;}
    public string Nome {get;set;} = nome;
    public int CargaHoraria {get;set;} = cargaHoraria;

    public Disciplina(int id, string nome, int cargaHoraria) : this(nome, cargaHoraria)
    {
        this.Id = id;
    }

    public override bool Equals(object? obj)
    {
        if (obj is Disciplina d)
        {
            return this.Id.Equals(d.Id);
        }
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(this.Id);
    }

}
