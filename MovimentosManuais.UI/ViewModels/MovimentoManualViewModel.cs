using MovimentosManuais.CrossCutting.Entities;
using System.Collections.Generic;

namespace MovimentosManuais.UI.ViewModels
{
    public class MovimentoManualViewModel
    {
        public int DatMes { get; set; }

        public int DatAno { get; set; }

        public string CodProduto { get; set; }

        public string CodCosif { get; set; }

        public decimal ValValor { get; set; }

        public string DesDescricao { get; set; }

        public List<Produto> Produtos { get; set; }

        public List<ProdutoCosif> Cosifs { get; set; }

        public List<MovimentoManual> Movimentos { get; set; }
    }
}