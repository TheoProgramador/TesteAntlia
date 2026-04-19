using MovimentosManuais.CrossCutting.Entities;
using MovimentosManuais.DAL.Data;
using MovimentosManuais.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Text;

namespace MovimentosManuais.DAL.Repositories
{
    public class MovimentoRepository : IMovimentoRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public MovimentoRepository(
            DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public IEnumerable<MovimentoManual> ListarMovimentos()
        {
            var lista = new List<MovimentoManual>();

            using (var conn = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand(
                "SP_CONSULTAR_MOVIMENTOS",
                conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new MovimentoManual
                        {
                            DatMes = Convert.ToInt32(reader["DAT_MES"]),
                            DatAno = Convert.ToInt32(reader["DAT_ANO"]),
                            CodProduto = reader["COD_PRODUTO"].ToString(),
                            DesProduto = reader["DES_PRODUTO"].ToString(),
                            NumLancamento = Convert.ToInt64(reader["NUM_LANCAMENTO"]),
                            DesDescricao = reader["DES_DESCRICAO"].ToString(),
                            ValValor = Convert.ToDecimal(reader["VAL_VALOR"])
                        });
                    }
                }
            }

            return lista;
        }

        public void InserirMovimento(
            MovimentoManual movimento)
        {
            using (var conn = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand(
                "SP_INSERIR_MOVIMENTO",
                conn))
            {
                cmd.CommandType =
                    CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@DAT_MES",
                    movimento.DatMes);

                cmd.Parameters.AddWithValue(
                    "@DAT_ANO",
                    movimento.DatAno);

                cmd.Parameters.AddWithValue(
                    "@COD_PRODUTO",
                    movimento.CodProduto);

                cmd.Parameters.AddWithValue(
                    "@COD_COSIF",
                    movimento.CodCosif);

                cmd.Parameters.AddWithValue(
                    "@VAL_VALOR",
                    movimento.ValValor);

                cmd.Parameters.AddWithValue(
                    "@DES_DESCRICAO",
                    movimento.DesDescricao);

                cmd.Parameters.AddWithValue(
                    "@COD_USUARIO",
                    movimento.CodUsuario);

                conn.Open();

                cmd.ExecuteNonQuery();
            }
        }

        public IEnumerable<Produto> ListarProdutos()
        {
            var lista = new List<Produto>();

            using (var conn =
                _connectionFactory.CreateConnection())
            using (var cmd =
                new SqlCommand(
                    "SELECT COD_PRODUTO, DES_PRODUTO FROM PRODUTO",
                    conn))
            {
                conn.Open();

                using (var reader =
                    cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Produto
                        {
                            CodProduto =
                                reader["COD_PRODUTO"].ToString(),

                            DesProduto =
                                reader["DES_PRODUTO"].ToString()
                        });
                    }
                }
            }

            return lista;
        }

        public IEnumerable<ProdutoCosif>
            ListarCosif(string codProduto)
        {
            var lista =
                new List<ProdutoCosif>();

            using (var conn =
                _connectionFactory.CreateConnection())
            using (var cmd =
                new SqlCommand(
                @"SELECT COD_PRODUTO,
                         COD_COSIF
                  FROM PRODUTO_COSIF
                  WHERE COD_PRODUTO = @COD_PRODUTO",
                conn))
            {
                cmd.Parameters.AddWithValue(
                    "@COD_PRODUTO",
                    codProduto);

                conn.Open();

                using (var reader =
                    cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new ProdutoCosif
                        {
                            CodProduto =
                                reader["COD_PRODUTO"].ToString(),

                            CodCosif =
                                reader["COD_COSIF"].ToString()
                        });
                    }
                }
            }

            return lista;
        }
    }
}
