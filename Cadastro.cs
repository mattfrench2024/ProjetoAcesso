using ProjetoAcesso.Models;
using Microsoft.Data.SqlClient;

namespace ProjetoAcesso;

public class Cadastro
{
    public List<Usuario> Usuarios { get; private set; } = new();
    public List<Ambiente> Ambientes { get; private set; } = new();

    // ============================
    // DOWNLOAD (carrega dados)
    // ============================
    public void Download()
    {
        using var con = Database.GetConnection();
        con.Open();

        Usuarios.Clear();
        Ambientes.Clear();

        // Carrega usuários
        using (var cmd = new SqlCommand("SELECT IdUsuario, Nome FROM Usuarios", con))
        using (var dr = cmd.ExecuteReader())
        {
            while (dr.Read())
            {
                Usuarios.Add(new Usuario
                {
                    Id = dr.GetInt32(0),
                    Nome = dr.GetString(1)
                });
            }
        }

        // Carrega ambientes
        using (var cmd = new SqlCommand("SELECT IdAmbiente, Nome FROM Ambientes", con))
        using (var dr = cmd.ExecuteReader())
        {
            while (dr.Read())
            {
                Ambientes.Add(new Ambiente
                {
                    Id = dr.GetInt32(0),
                    Nome = dr.GetString(1)
                });
            }
        }
    }

    public void Upload()
    {
        // nada a fazer, pois CRUD já grava no banco
    }

    // ============================
    // USUÁRIOS
    // ============================

    public void AdicionarUsuario(Usuario u)
    {
        using var con = Database.GetConnection();
        con.Open();

        var cmd = new SqlCommand("INSERT INTO Usuarios (Nome) VALUES (@n); SELECT SCOPE_IDENTITY();", con);
        cmd.Parameters.AddWithValue("@n", u.Nome);

        u.Id = Convert.ToInt32(cmd.ExecuteScalar());
        Usuarios.Add(u);

        Console.WriteLine("Usuário cadastrado.");
    }

    public Usuario? PesquisarUsuario(int id)
        => Usuarios.FirstOrDefault(x => x.Id == id);

    public bool RemoverUsuario(int id)
    {
        var user = PesquisarUsuario(id);
        if (user is null)
        {
            Console.WriteLine("Usuário não existe.");
            return false;
        }

        using var con = Database.GetConnection();
        con.Open();

        var cmdCheck = new SqlCommand("SELECT COUNT(*) FROM Permissoes WHERE IdUsuario = @id", con);
        cmdCheck.Parameters.AddWithValue("@id", id);

        if ((int)cmdCheck.ExecuteScalar() > 0)
        {
            Console.WriteLine("Usuário possui permissões. Remova antes.");
            return false;
        }

        var cmd = new SqlCommand("DELETE FROM Usuarios WHERE IdUsuario=@id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();

        Usuarios.Remove(user);

        Console.WriteLine("Usuário removido.");
        return true;
    }

    // ============================
    // AMBIENTES
    // ============================

    public void AdicionarAmbiente(Ambiente a)
    {
        using var con = Database.GetConnection();
        con.Open();

        var cmd = new SqlCommand("INSERT INTO Ambientes (Nome) VALUES (@n); SELECT SCOPE_IDENTITY();", con);
        cmd.Parameters.AddWithValue("@n", a.Nome);

        a.Id = Convert.ToInt32(cmd.ExecuteScalar());
        Ambientes.Add(a);

        Console.WriteLine("Ambiente cadastrado.");
    }

    public Ambiente? PesquisarAmbiente(int id)
        => Ambientes.FirstOrDefault(x => x.Id == id);

    public bool RemoverAmbiente(int id)
    {
        var amb = PesquisarAmbiente(id);
        if (amb is null)
        {
            Console.WriteLine("Ambiente não existe.");
            return false;
        }

        using var con = Database.GetConnection();
        con.Open();

        var cmdDelPerm = new SqlCommand("DELETE FROM Permissoes WHERE IdAmbiente=@id", con);
        cmdDelPerm.Parameters.AddWithValue("@id", id);
        cmdDelPerm.ExecuteNonQuery();

        var cmdLogs = new SqlCommand("DELETE FROM Logs WHERE IdAmbiente=@id", con);
        cmdLogs.Parameters.AddWithValue("@id", id);
        cmdLogs.ExecuteNonQuery();

        var cmdAmb = new SqlCommand("DELETE FROM Ambientes WHERE IdAmbiente=@id", con);
        cmdAmb.Parameters.AddWithValue("@id", id);
        cmdAmb.ExecuteNonQuery();

        Ambientes.Remove(amb);

        Console.WriteLine("Ambiente removido.");
        return true;
    }

    // ============================
    // PERMISSÕES
    // ============================

    public void ConcederPermissao(int idUsuario, int idAmbiente)
    {
        using var con = Database.GetConnection();
        con.Open();

        var cmd = new SqlCommand("INSERT INTO Permissoes VALUES (@u,@a)", con);
        cmd.Parameters.AddWithValue("@u", idUsuario);
        cmd.Parameters.AddWithValue("@a", idAmbiente);

        try
        {
            cmd.ExecuteNonQuery();
            Console.WriteLine("Permissão concedida.");
        }
        catch
        {
            Console.WriteLine("Usuário já possui permissão.");
        }
    }

    public void RevogarPermissao(int idUsuario, int idAmbiente)
    {
        using var con = Database.GetConnection();
        con.Open();

        var cmd = new SqlCommand(
            "DELETE FROM Permissoes WHERE IdUsuario=@u AND IdAmbiente=@a",
            con
        );

        cmd.Parameters.AddWithValue("@u", idUsuario);
        cmd.Parameters.AddWithValue("@a", idAmbiente);

        if (cmd.ExecuteNonQuery() > 0)
            Console.WriteLine("Permissão revogada.");
        else
            Console.WriteLine("Permissão não encontrada.");
    }

    // ============================
    // REGISTRAR ACESSO
    // ============================

    public void RegistrarAcesso(int idUsuario, int idAmbiente)
    {
        using var con = Database.GetConnection();
        con.Open();

        var cmdPerm = new SqlCommand(
            "SELECT COUNT(*) FROM Permissoes WHERE IdUsuario=@u AND IdAmbiente=@a",
            con
        );

        cmdPerm.Parameters.AddWithValue("@u", idUsuario);
        cmdPerm.Parameters.AddWithValue("@a", idAmbiente);

        bool autorizado = ((int)cmdPerm.ExecuteScalar() > 0);

        var cmd = new SqlCommand(
            "INSERT INTO Logs (IdAmbiente, IdUsuario, TipoAcesso) VALUES (@a,@u,@t)",
            con
        );

        cmd.Parameters.AddWithValue("@a", idAmbiente);
        cmd.Parameters.AddWithValue("@u", idUsuario);
        cmd.Parameters.AddWithValue("@t", autorizado);

        cmd.ExecuteNonQuery();

        Console.WriteLine(autorizado ? "Acesso AUTORIZADO." : "Acesso NEGADO.");
    }

    // ============================
    // LISTAR LOGS
    // ============================

    public void ListarLogs(int idAmbiente)
    {
        using var con = Database.GetConnection();
        con.Open();

        var cmd = new SqlCommand(
            @"SELECT L.IdLog, U.Nome, L.DtAcesso, L.TipoAcesso
              FROM Logs L
              JOIN Usuarios U ON U.IdUsuario = L.IdUsuario
              WHERE L.IdAmbiente = @a
              ORDER BY L.IdLog DESC",
            con
        );

        cmd.Parameters.AddWithValue("@a", idAmbiente);

        using var dr = cmd.ExecuteReader();

        Console.WriteLine("\nLOGS:");

        while (dr.Read())
        {
            Console.WriteLine(
                $"{dr.GetInt32(0)} - {dr.GetString(1)} - {dr.GetDateTime(2)} - {(dr.GetBoolean(3) ? "AUTORIZADO" : "NEGADO")}"
            );
        }
    }
}
