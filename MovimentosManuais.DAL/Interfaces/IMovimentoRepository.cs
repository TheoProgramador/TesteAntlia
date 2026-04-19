using MovimentosManuais.CrossCutting.Entities;
using System.Collections.Generic;

namespace MovimentosManuais.DAL.Interfaces
{
    public interface IMovimentoRepository
    {
        IEnumerable<MovimentoManual> ListarMovimentos();

        void InserirMovimento(MovimentoManual movimento);

        IEnumerable<Produto> ListarProdutos();
        IEnumerable<ProdutoCosif> ListarCosif(string codProduto);
    }
}