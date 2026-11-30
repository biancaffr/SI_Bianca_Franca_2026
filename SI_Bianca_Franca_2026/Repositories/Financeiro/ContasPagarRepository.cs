using Dapper;
using MySql.Data.MySqlClient;
using SI_Bianca_Franca_2026.DTOs.Filtros;
using SI_Bianca_Franca_2026.Models.Financeiro;

namespace SI_Bianca_Franca_2026.Repositories.Financeiro
{
    /// <summary>
    /// Contas a pagar geradas pela NF-e de entrada.
    /// Os métodos de gravação recebem a conexão e a transação de quem chama,
    /// para fazer parte da mesma transação da nota.
    /// </summary>
    public class ContasPagarRepository
    {
        private readonly string _stringConexao;

        public ContasPagarRepository(IConfiguration configuration)
        {
            _stringConexao = configuration.GetConnectionString("DefaultConnection")!;
        }

        private static string SqlBase => @"
            SELECT
                c.id,
                c.nota_numero                   AS NotaNumero,
                c.nota_modelo                   AS NotaModelo,
                c.nota_serie                    AS NotaSerie,
                c.id_fornecedor                 AS IdFornecedor,
                c.id_condicao_pagamento         AS IdCondicaoPagamento,
                c.descricao,
                c.numero_parcela                AS NumeroParcela,
                c.total_parcelas                AS TotalParcelas,
                c.data_emissao                  AS DataEmissao,
                c.data_vencimento               AS DataVencimento,
                c.data_pagamento                AS DataPagamento,
                c.valor_original                AS ValorOriginal,
                c.valor_pago                    AS ValorPago,
                c.valor_desconto                AS ValorDesconto,
                c.valor_juros                   AS ValorJuros,
                c.valor_multa                   AS ValorMulta,
                c.valor_total                   AS ValorTotal,
                c.status,
                c.observacao,
                c.data_criacao                  AS DataCriacao,
                c.data_ultima_alteracao         AS DataUltimaAlteracao,
                c.id_usuario_ultima_alteracao   AS IdUsuarioUltimaAlteracao,
                c.ativo,
                u.nome                          AS NomeUsuarioAlteracao,
                f.nome_razao_social             AS NomeFornecedor,
                cp.condicao_pagamento           AS NomeCondicaoPagamento,
                COALESCE(cp.desconto_percentual, 0)   AS DescontoPercentual,
                COALESCE(cp.multa_percentual, 0)      AS MultaPercentual,
                COALESCE(cp.taxa_juros_percentual, 0) AS JurosPercentual
            FROM contas_pagar c
            INNER JOIN fornecedores f          ON c.id_fornecedor = f.id
            LEFT JOIN condicoes_pagamentos cp  ON c.id_condicao_pagamento = cp.id
            LEFT JOIN usuarios u               ON c.id_usuario_ultima_alteracao = u.id";

        public async Task<List<ContasPagar>> ListarAsync(FiltroBaseDto filtro)
        {
            var where = new List<string>();
            var param = new DynamicParameters();

            // "ativo" = em aberto/pagas (não canceladas); "inativo" = canceladas
            if (filtro.StatusFiltro == "ativo")
                where.Add("c.ativo = TRUE");
            else if (filtro.StatusFiltro == "inativo")
                where.Add("c.ativo = FALSE");

            if (!string.IsNullOrWhiteSpace(filtro.Busca))
            {
                where.Add(@"(c.nota_numero        LIKE @Busca
                          OR c.descricao          LIKE @Busca
                          OR f.nome_razao_social  LIKE @Busca
                          OR c.status             LIKE @Busca)");
                param.Add("Busca", $"%{filtro.Busca}%");
            }

            var whereClause = where.Any()
                ? "WHERE " + string.Join(" AND ", where)
                : string.Empty;

            var sql = $"{SqlBase} {whereClause} ORDER BY c.data_vencimento, c.nota_numero, c.numero_parcela";

            using var conexao = new MySqlConnection(_stringConexao);
            var resultado = await conexao.QueryAsync<ContasPagar>(sql, param);
            return resultado.ToList();
        }

        public async Task<ContasPagar?> PesquisarAsync(int id)
        {
            using var conexao = new MySqlConnection(_stringConexao);
            return await conexao.QueryFirstOrDefaultAsync<ContasPagar>(
                SqlBase + " WHERE c.id = @Id", new { Id = id });
        }

        /// <summary>Grava a baixa (pagamento total ou parcial) da conta.</summary>
        public async Task BaixarAsync(ContasPagar conta)
        {
            using var conexao = new MySqlConnection(_stringConexao);
            await conexao.ExecuteAsync(@"
                UPDATE contas_pagar SET
                    data_pagamento              = @DataPagamento,
                    valor_pago                  = @ValorPago,
                    valor_desconto              = @ValorDesconto,
                    valor_juros                 = @ValorJuros,
                    valor_multa                 = @ValorMulta,
                    valor_total                 = @ValorTotal,
                    status                      = @Status,
                    observacao                  = @Observacao,
                    data_ultima_alteracao       = @DataUltimaAlteracao,
                    id_usuario_ultima_alteracao = @IdUsuarioUltimaAlteracao
                WHERE id = @Id",
                conta);
        }

        /// <summary>Desfaz a baixa: a conta volta a ficar pendente, sem pagamento nem encargos.</summary>
        public async Task EstornarBaixaAsync(int id, int idUsuario)
        {
            using var conexao = new MySqlConnection(_stringConexao);
            await conexao.ExecuteAsync(@"
                UPDATE contas_pagar SET
                    data_pagamento              = NULL,
                    valor_pago                  = 0,
                    valor_desconto              = 0,
                    valor_juros                 = 0,
                    valor_multa                 = 0,
                    valor_total                 = valor_original,
                    status                      = 'PENDENTE',
                    data_ultima_alteracao       = @DataUltimaAlteracao,
                    id_usuario_ultima_alteracao = @IdUsuario
                WHERE id = @Id",
                new { Id = id, IdUsuario = idUsuario, DataUltimaAlteracao = DateTime.Now });
        }

        public async Task InserirAsync(List<ContasPagar> contas,
            MySqlConnection conexao, MySqlTransaction transacao)
        {
            await conexao.ExecuteAsync(@"
                INSERT INTO contas_pagar
                (nota_numero, nota_modelo, nota_serie, id_fornecedor, id_condicao_pagamento,
                 descricao, numero_parcela, total_parcelas, data_emissao, data_vencimento,
                 valor_original, valor_pago, valor_desconto, valor_juros, valor_multa,
                 valor_total, status, observacao,
                 data_criacao, data_ultima_alteracao, id_usuario_ultima_alteracao, ativo)
                VALUES
                (@NotaNumero, @NotaModelo, @NotaSerie, @IdFornecedor, @IdCondicaoPagamento,
                 @Descricao, @NumeroParcela, @TotalParcelas, @DataEmissao, @DataVencimento,
                 @ValorOriginal, @ValorPago, @ValorDesconto, @ValorJuros, @ValorMulta,
                 @ValorTotal, @Status, @Observacao,
                 @DataCriacao, @DataUltimaAlteracao, @IdUsuarioUltimaAlteracao, @Ativo)",
                contas, transacao);
        }

        /// <summary>Indica se alguma conta da nota já teve pagamento (total ou parcial).</summary>
        public async Task<bool> PossuiPagamentoPorNotaAsync(
            string numero, string modelo, string serie, int idFornecedor,
            MySqlConnection conexao, MySqlTransaction transacao)
        {
            var qtde = await conexao.ExecuteScalarAsync<int>(@"
                SELECT COUNT(1) FROM contas_pagar
                WHERE nota_numero = @Numero AND nota_modelo = @Modelo
                  AND nota_serie = @Serie AND id_fornecedor = @IdFornecedor
                  AND (status IN ('PAGO', 'PARCIAL') OR valor_pago > 0)",
                new { Numero = numero, Modelo = modelo, Serie = serie, IdFornecedor = idFornecedor },
                transacao);
            return qtde > 0;
        }

        /// <summary>Cancela as contas em aberto da nota.</summary>
        public async Task CancelarPorNotaAsync(
            string numero, string modelo, string serie, int idFornecedor, int idUsuario,
            MySqlConnection conexao, MySqlTransaction transacao)
        {
            await conexao.ExecuteAsync(@"
                UPDATE contas_pagar SET
                    status                      = 'CANCELADO',
                    ativo                       = FALSE,
                    data_ultima_alteracao       = @DataUltimaAlteracao,
                    id_usuario_ultima_alteracao = @IdUsuario
                WHERE nota_numero = @Numero AND nota_modelo = @Modelo
                  AND nota_serie = @Serie AND id_fornecedor = @IdFornecedor
                  AND status = 'PENDENTE'",
                new
                {
                    DataUltimaAlteracao = DateTime.Now,
                    IdUsuario = idUsuario,
                    Numero = numero,
                    Modelo = modelo,
                    Serie = serie,
                    IdFornecedor = idFornecedor
                },
                transacao);
        }
    }
}
