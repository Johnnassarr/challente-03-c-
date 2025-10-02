namespace Mottu.PatioAPI.Models
{
    public class Movimentacao
    {
        public int Id { get; set; }
        public int MotoId { get; set; }
        public int PessoaId { get; set; }
        public string Destino { get; set; } = string.Empty;
        public DateTime Entrada { get; set; } = DateTime.Now;
        public DateTime? Saida { get; set; }

        // Navegação (opcional - para facilitar relacionamentos)
        public Moto? Moto { get; set; }
        public Pessoa? Pessoa { get; set; }
    }
}