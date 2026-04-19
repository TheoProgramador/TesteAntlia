using MovimentosManuais.CrossCutting.Entities;
using System.Collections.Generic;

namespace MovimentosManuais.BLL.Interfaces
{
    public interface IMovimentoManualService
    {
        IEnumerable<MovimentoManual>
            ListarMovimentos();

        void InserirMovimento(
            MovimentoManual movimento);

        IEnumerable<Produto>
            ListarProdutos();

        IEnumerable<ProdutoCosif>
            ListarCosif(string codProduto);
    }
}