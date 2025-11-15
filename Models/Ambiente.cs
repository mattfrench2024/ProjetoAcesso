namespace ProjetoAcesso.Models
{
    public class Ambiente
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;

        public override string ToString() => $"{Id} - {Nome}";
    }
}
