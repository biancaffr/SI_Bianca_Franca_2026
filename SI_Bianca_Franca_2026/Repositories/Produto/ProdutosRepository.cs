using MySql.Data.MySqlClient;
using Dapper;
using SI_Bianca_Franca_2026.DTOs.Filtros;
using SI_Bianca_Franca_2026.DTOs.Produto;
using SI_Bianca_Franca_2026.Models.Produto;

namespace SI_Bianca_Franca_2026.Repositories.Produto
{
    public class ProdutosRepository
    {
        private readonly string _stringConexao;

        public ProdutosRepository(IConfiguration configuration)
        {
            _stringConexao = configuration.GetConnectionString("DefaultConnection")!;
        }

        private static string SqlBase => @"
            SELECT
                p.id,
                p.produto,
                p.referencia,
                p.preco_venda               AS PrecoVenda,
                p.estoque_minimo            AS EstoqueMinimo,
                p.peso_bruto                AS PesoBruto,
                p.peso_liquido              AS PesoLiquido,
                p.saldo,
                p.custo_medio               AS CustoMedio,
                p.tipo,
                p.id_categoria              AS IdCategoria,
                p.id_unidade_medida         AS IdUnidadeMedida,
                p.observacao,
                p.data_criacao              AS DataCriacao,
                p.data_ultima_alteracao     AS DataUltimaAlteracao,
                p.id_usuario_ultima_alteracao AS IdUsuarioUltimaAlteracao,
                p.ativo,
                u.nome                      AS NomeUsuarioAlteracao,
                c.id                        AS CategoriaId,
                c.categoria,
                um.id                       AS UnidadeId,
                um.sigla,
                um.unidade_medida           AS UnidadeMedida
            FROM produtos p
            LEFT JOIN usuarios u        ON p.id_usuario_ultima_alteracao = u.id
            INNER JOIN categorias c     ON p.id_categoria = c.id
            INNER JOIN unidades_medida um ON p.id_unidade_medida = um.id";

        private static string SqlPesquisar => SqlBase + " WHERE p.id = @Id";
        private static string SqlPorTipo => SqlBase + " WHERE p.tipo = @Tipo";

        private static Produtos MapearProduto(Produtos produto, Categorias categoria, UnidadesMedida unidade)
        {
            produto.OCategoria = categoria;
            produto.OUnidadeMedida = unidade;
            return produto;
        }

        public async Task<List<Produtos>> ListarAsync(FiltroProdutosDto filtro)
        {
            var where = new List<string>();
            var param = new DynamicParameters();

            if (filtro.StatusFiltro == "ativo")
                where.Add("p.ativo = TRUE");
            else if (filtro.StatusFiltro == "inativo")
                where.Add("p.ativo = FALSE");

            if (filtro.TipoFiltro != "todos")
            {
                where.Add("p.tipo = @Tipo");
                param.Add("Tipo", filtro.TipoFiltro);
            }

            if (!string.IsNullOrWhiteSpace(filtro.Busca))
            {
                where.Add(@"(p.produto     LIKE @Busca
                  OR p.referencia  LIKE @Busca
                  OR c.categoria   LIKE @Busca)");
                param.Add("Busca", $"%{filtro.Busca}%");
            }

            var whereClause = where.Any()
                ? "WHERE " + string.Join(" AND ", where)
                : string.Empty;

            var sql = $"{SqlBase} {whereClause} ORDER BY p.id";

            using var conexao = new MySqlConnection(_stringConexao);
            var resultado = await conexao.QueryAsync<Produtos, Categorias, UnidadesMedida, Produtos>(
                sql, MapearProduto,
                splitOn: "CategoriaId,UnidadeId",
                param: param);
            return resultado.ToList();
        }

        public async Task<Produtos?> PesquisarAsync(int id)
        {
            using var conexao = new MySqlConnection(_stringConexao);
            var resultado = await conexao.QueryAsync<Produtos, Categorias, UnidadesMedida, Produtos>(
                SqlPesquisar, MapearProduto, splitOn: "CategoriaId,UnidadeId", param: new { Id = id });
            return resultado.FirstOrDefault();
        }

        /// <summary>
        /// Movimentações do produto a partir das NF-e de entrada (o banco não tem mais kardex):
        /// toda nota gera uma ENTRADA; nota cancelada gera também um ESTORNO na data do cancelamento.
        /// </summary>
        public async Task<List<MovimentacaoProdutoDTO>> ListarMovimentacoesAsync(int idProduto)
        {
            using var conexao = new MySqlConnection(_stringConexao);
            var resultado = await conexao.QueryAsync<MovimentacaoProdutoDTO>(@"
                SELECT n.data_criacao          AS Data,
                       'ENTRADA'               AS Tipo,
                       n.numero                AS NotaNumero,
                       n.modelo                AS NotaModelo,
                       n.serie                 AS NotaSerie,
                       f.nome_razao_social     AS NomeFornecedor,
                       i.quantidade            AS Quantidade,
                       COALESCE(i.custo_final, 0) AS CustoUnitario
                FROM nfes_entrada_itens i
                INNER JOIN nfes_entrada n ON n.numero = i.nota_numero AND n.modelo = i.nota_modelo
                                         AND n.serie  = i.nota_serie  AND n.id_fornecedor = i.id_fornecedor
                INNER JOIN fornecedores f ON f.id = n.id_fornecedor
                WHERE i.id_produto = @IdProduto

                UNION ALL

                SELECT n.data_ultima_alteracao AS Data,
                       'ESTORNO'               AS Tipo,
                       n.numero, n.modelo, n.serie,
                       f.nome_razao_social,
                       i.quantidade,
                       COALESCE(i.custo_final, 0)
                FROM nfes_entrada_itens i
                INNER JOIN nfes_entrada n ON n.numero = i.nota_numero AND n.modelo = i.nota_modelo
                                         AND n.serie  = i.nota_serie  AND n.id_fornecedor = i.id_fornecedor
                INNER JOIN fornecedores f ON f.id = n.id_fornecedor
                WHERE i.id_produto = @IdProduto AND n.situacao = 'CANCELADA'

                ORDER BY Data, Tipo",
                new { IdProduto = idProduto });
            return resultado.ToList();
        }

        public async Task<int> InserirAsync(Produtos entity)
        {
            using var conexao = new MySqlConnection(_stringConexao);
            string sql = @"INSERT INTO produtos
                           (produto, referencia, preco_venda,
                            estoque_minimo, peso_bruto, peso_liquido, tipo,
                            id_categoria, id_unidade_medida,
                            observacao, data_criacao, data_ultima_alteracao,
                            id_usuario_ultima_alteracao, ativo)
                           VALUES
                           (@Produto, @Referencia, @PrecoVenda,
                            @EstoqueMinimo, @PesoBruto, @PesoLiquido, @Tipo,
                            @IdCategoria, @IdUnidadeMedida,
                            @Observacao, @DataCriacao, @DataUltimaAlteracao,
                            @IdUsuarioUltimaAlteracao, @Ativo);
                           SELECT LAST_INSERT_ID();";
            return await conexao.ExecuteScalarAsync<int>(sql, entity);
        }

        public async Task AtualizarAsync(Produtos entity)
        {
            using var conexao = new MySqlConnection(_stringConexao);
            string sql = @"UPDATE produtos SET
                           produto                       = @Produto,
                           referencia                    = @Referencia,
                           preco_venda                   = @PrecoVenda,
                           estoque_minimo                = @EstoqueMinimo,
                           peso_bruto                    = @PesoBruto,
                           peso_liquido                  = @PesoLiquido,
                           tipo                          = @Tipo,
                           id_categoria                  = @IdCategoria,
                           id_unidade_medida             = @IdUnidadeMedida,
                           observacao                    = @Observacao,
                           data_ultima_alteracao         = @DataUltimaAlteracao,
                           id_usuario_ultima_alteracao   = @IdUsuarioUltimaAlteracao,
                           ativo                         = @Ativo
                           WHERE id = @Id";
            await conexao.ExecuteAsync(sql, entity);
        }

        /// <summary>
        /// Lê saldo e custo médio TRAVANDO a linha do produto (SELECT ... FOR UPDATE) até o fim
        /// da transação, para que duas notas ao mesmo tempo não calculem em cima do mesmo saldo.
        /// </summary>
        public async Task<(decimal Saldo, decimal CustoMedio)> ObterEstoqueParaAtualizarAsync(
            int id, MySqlConnection conexao, MySqlTransaction transacao)
        {
            var produto = await conexao.QueryFirstOrDefaultAsync<Produtos>(
                "SELECT id, saldo AS Saldo, custo_medio AS CustoMedio FROM produtos WHERE id = @Id FOR UPDATE",
                new { Id = id }, transacao)
                ?? throw new Exception("Produto não encontrado.");
            return (produto.Saldo, produto.CustoMedio);
        }

        /// <summary>Atualiza saldo e custo médio (usado apenas pela NF-e de entrada, dentro da transação).</summary>
        public async Task AtualizarEstoqueAsync(int id, decimal saldo, decimal custoMedio,
            MySqlConnection conexao, MySqlTransaction transacao)
        {
            await conexao.ExecuteAsync(@"UPDATE produtos SET
                           saldo       = @Saldo,
                           custo_medio = @CustoMedio
                           WHERE id = @Id",
                new { Id = id, Saldo = saldo, CustoMedio = custoMedio }, transacao);
        }

        public async Task AlterarStatusAsync(int id, bool novoStatus, int idUsuario)
        {
            using var conexao = new MySqlConnection(_stringConexao);
            string sql = @"UPDATE produtos SET
                           ativo                         = @Ativo,
                           data_ultima_alteracao         = @DataUltimaAlteracao,
                           id_usuario_ultima_alteracao   = @IdUsuario
                           WHERE id = @Id";
            await conexao.ExecuteAsync(sql, new
            {
                Ativo = novoStatus,
                DataUltimaAlteracao = DateTime.Now,
                IdUsuario = idUsuario,
                Id = id
            });
        }

        public async Task<bool> EstaEmUsoAsync(int id)
        {
            using var conexao = new MySqlConnection(_stringConexao);
            string sql = @"SELECT COUNT(1) FROM (
                    SELECT id_produto FROM pedidos_itens             WHERE id_produto = @Id
                    UNION ALL
                    SELECT id_produto FROM vendas_itens              WHERE id_produto = @Id
                    UNION ALL
                    SELECT id_produto FROM nfes_itens                WHERE id_produto = @Id
                    UNION ALL
                    SELECT id_produto FROM nfes_entrada_itens        WHERE id_produto = @Id
                    UNION ALL
                    SELECT id_produto FROM ordens_servico_itens      WHERE id_produto = @Id
                ) AS referencias";
            var qtde = await conexao.ExecuteScalarAsync<int>(sql, new { Id = id });
            return qtde > 0;
        }

        public async Task RemoverAsync(int id)
        {
            using var conexao = new MySqlConnection(_stringConexao);
            await conexao.ExecuteAsync("DELETE FROM produtos WHERE id = @Id", new { Id = id });
        }

        public async Task<bool> ExisteProdutoCadastradoAsync(string produto, int ignorarId = 0)
        {
            using var conexao = new MySqlConnection(_stringConexao);
            string sql = "SELECT COUNT(1) FROM produtos WHERE produto = @Produto AND id != @IgnorarId";
            var qtde = await conexao.ExecuteScalarAsync<int>(sql, new { Produto = produto, IgnorarId = ignorarId });
            return qtde > 0;
        }
    }
}