using Microsoft.Data.Sqlite;
using Models;

namespace Persistence;

public class DisciplinaRepository(string connectionString) : IDisciplinaPersistence
{
    private readonly string _connectionString = connectionString;

    public void Inserir(Disciplina disciplina)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var sql = "INSERT INTO Disciplinas(nome, cargaHoraria) values (@nome, @cargaHoraria)";
        using var command = new SqliteCommand(sql, connection);

        command.Parameters.AddWithValue("@nome", disciplina.Nome);
        command.Parameters.AddWithValue("@cargaHoraria", disciplina.CargaHoraria);

        command.ExecuteNonQuery();
    }

    public HashSet<Disciplina> BuscarTodos()
    {
        HashSet<Disciplina> lista = new HashSet<Disciplina>();

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var sql = "SELECT * FROM Disciplinas";
        using var command = new SqliteCommand(sql, connection);

        using (SqliteDataReader reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                var id = reader.GetInt32(0);
                var nome = reader.GetString(1);
                var cargaHoraria = reader.GetInt32(2);

                lista.Add(new Disciplina(id, nome, cargaHoraria));
            }
        }
        return lista;
    }

    public void Deleter(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var sql = "DELETE FROM Disciplinas WHERE id = @id";
        using var command = new SqliteCommand(sql, connection);

        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
    }

    public Disciplina? Atualizar(int id, string? nome, int? cargaHoraria)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        string? nomeAtual = null;
        int? cargaAtual = null;

        var sqlSelect = "SELECT Nome, CargaHoraria FROM Disciplinas WHERE Id = @id";
        using (var cmdSelect = new SqliteCommand(sqlSelect, connection))
        {
            cmdSelect.Parameters.AddWithValue("@id", id);
            using var reader = cmdSelect.ExecuteReader();

            if (!reader.Read()) return null;

            nomeAtual = reader.GetString(0);
            cargaAtual = reader.GetInt32(1);
        }
        string nomeFinal = string.IsNullOrWhiteSpace(nome) ? nomeAtual : nome;
        int cargaFinal = cargaHoraria ?? cargaAtual.Value;

        var sqlUpdate = "UPDATE Disciplinas SET Nome = @nome, CargaHoraria = @carga WHERE Id = @id";
        using (var cmdUpdate = new SqliteCommand(sqlUpdate, connection))
        {
            cmdUpdate.Parameters.AddWithValue("@nome", nomeFinal);
            cmdUpdate.Parameters.AddWithValue("@carga", cargaFinal);
            cmdUpdate.Parameters.AddWithValue("@id", id);

            cmdUpdate.ExecuteNonQuery();
        }

        return new Disciplina(id, nomeFinal, cargaFinal);
    }
}