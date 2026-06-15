using SQLite;

namespace MauiAppMinhasCompras.Models
{
    // Classe vira a tabela Produto no banco
    public class Produto
    {
        string _descricao = "";

        // Chave primária; o SQLite gera o Id sozinho
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        // Colunas gravadas no arquivo .db3
        public string Descricao 
        { 
            get => _descricao; 
            set
            {
                if (value == null) 
                    throw new Exception("Informe o nome do produto");

                _descricao = value;
            }
        }
        public double Quantidade { get; set; } 
        public double Preco { get; set; }
        // Só na tela; não vira coluna no banco
        public double Total { get => Quantidade * Preco; }
    }
}
