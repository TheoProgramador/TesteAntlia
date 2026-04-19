using MovimentosManuais.BLL.Interfaces;
using MovimentosManuais.DAL.Interfaces;
using MovimentosManuais.CrossCutting.Entities;
using System.Collections.Generic;

namespace MovimentosManuais.BLL.Services
{
    public class MovimentoManualService
        : IMovimentoManualService
    {
        private readonly IMovimentoRepository
            _repository;

        public MovimentoManualService(
            IMovimentoRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<MovimentoManual>
            ListarMovimentos()
        {
            return _repository.ListarMovimentos();
        }

        public void InserirMovimento(
            MovimentoManual movimento)
        {
            _repository.InserirMovimento(
                movimento);
        }

        public IEnumerable<Produto>
            ListarProdutos()
        {
            return _repository.ListarProdutos();
        }

        public IEnumerable<ProdutoCosif>
            ListarCosif(string codProduto)
        {
            return _repository.ListarCosif(
                codProduto);
        }
    }
}
