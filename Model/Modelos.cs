using SQLite;
using SQLiteNetExtensions.Attributes;

namespace TDE3.Model
{
    [Table("Cliente")]
    public class CCliente
    {
        [PrimaryKey, AutoIncrement]
        public int CodigoCliente { get; set; }

        [MaxLength(50)]
        public string Nome { get; set; }

        // RG: INT(10)
        public long RG { get; set; }

        [MaxLength(14)]
        public string Telefone { get; set; }

        [OneToMany(CascadeOperations = CascadeOperation.CascadeRead)]
        public List<CCompra> Compras { get; set; }
    }

    [Table("Produto")]
    public class CProduto
    {
        [PrimaryKey, AutoIncrement]
        public int CodigoProduto { get; set; }

        [MaxLength(50)]
        public string NomeProduto { get; set; }

        [MaxLength(50)]
        public string Tipo { get; set; }

        // MONEY
        public decimal Preco { get; set; }

        public int QtdEstoque { get; set; }

        public override string ToString() => $"{CodigoProduto} - {NomeProduto}";
    }

    [Table("Compra")]
    public class CCompra
    {
        [PrimaryKey, AutoIncrement]
        public int CodigoCompra { get; set; }

        public DateTime DataCompra { get; set; }

        // MONEY
        public decimal ValorTotal { get; set; }

        [ForeignKey(typeof(CCliente))]
        public int CodigoCliente { get; set; }

        [ManyToOne]
        public CCliente Cliente { get; set; }

        [OneToMany(CascadeOperations = CascadeOperation.CascadeRead)]
        public List<CItemCompra> Itens { get; set; }
    }

    [Table("ItemCompra")]
    public class CItemCompra
    {
        [PrimaryKey, AutoIncrement]
        public int CodigoItem { get; set; }

        [ForeignKey(typeof(CProduto))]
        public int CodigoProduto { get; set; }

        [ForeignKey(typeof(CCompra))]
        public int CodigoCompra { get; set; }

        public int Quantidade { get; set; }

        // MONEY
        public decimal ValorParcial { get; set; }
    }

    // Classe auxiliar apenas para exibicao dos itens na CollectionView (nao e tabela)
    public class CItemView
    {
        public int CodigoProduto { get; set; }
        public string NomeProduto { get; set; }
        public int Quantidade { get; set; }
        public decimal ValorParcial { get; set; }
    }
}
