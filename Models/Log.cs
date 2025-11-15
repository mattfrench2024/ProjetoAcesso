namespace ProjetoAcesso.Models;

public class Log
{
    public DateTime DtAcesso { get; set; }
    public Usuario Usuario { get; set; } = new();
    public bool TipoAcesso { get; set; }
}
