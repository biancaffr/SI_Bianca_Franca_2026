-- ============================================
-- Banco de dados: papelariabd
-- ============================================
CREATE DATABASE IF NOT EXISTS papelariabd
  DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE papelariabd;

-- ============================================
-- Tabela: usuarios
-- ============================================
CREATE TABLE IF NOT EXISTS usuarios (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  nome VARCHAR(50) NOT NULL,
  email VARCHAR(50) NOT NULL UNIQUE,
  senha VARCHAR(60) NOT NULL,
  telefone VARCHAR(12) NULL,
  ultimo_acesso DATETIME(6) NULL,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: paises
-- ============================================
CREATE TABLE IF NOT EXISTS paises (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  pais VARCHAR(60) NOT NULL UNIQUE,
  sigla VARCHAR(3) NOT NULL UNIQUE,
  ddi VARCHAR(5) NOT NULL,
  moeda VARCHAR(3) NOT NULL,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: estados
-- ============================================
CREATE TABLE IF NOT EXISTS estados (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  estado VARCHAR(55) NOT NULL,
  uf VARCHAR(2) NOT NULL,
  id_pais INT NOT NULL,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  UNIQUE KEY uk_estado_id_pais (estado, id_pais),
  UNIQUE KEY uk_uf_id_pais (uf, id_pais),
  FOREIGN KEY (id_pais) REFERENCES paises(id) ON DELETE CASCADE,
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: cidades
-- ============================================
CREATE TABLE IF NOT EXISTS cidades (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  cidade VARCHAR(55) NOT NULL,
  id_estado INT NOT NULL,
  codigo_ibge VARCHAR(7) NOT NULL UNIQUE,
  ddd VARCHAR(2) NOT NULL,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  UNIQUE KEY uk_cidade_id_estado (cidade, id_estado),
  FOREIGN KEY (id_estado) REFERENCES estados(id) ON DELETE CASCADE,
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: metodos_pagamento
-- ============================================
CREATE TABLE IF NOT EXISTS metodos_pagamento (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  sigla VARCHAR(5) NOT NULL UNIQUE,
  metodo VARCHAR(50) NOT NULL,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  CONSTRAINT ck_metodos_pagamento_metodo CHECK (LENGTH(TRIM(metodo)) > 0),
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: condicoes_pagamentos
-- ============================================
CREATE TABLE IF NOT EXISTS condicoes_pagamentos (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  condicao_pagamento VARCHAR(50) NOT NULL UNIQUE,
  desconto_percentual DECIMAL(5,2) NOT NULL DEFAULT 0,
  multa_percentual DECIMAL(5,2) NOT NULL DEFAULT 0,
  taxa_juros_percentual DECIMAL(5,2) NOT NULL DEFAULT 0,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  CONSTRAINT ck_condicoes_pagamentos_desconto CHECK ((desconto_percentual >= 0) AND (desconto_percentual <= 100)),
  CONSTRAINT ck_condicoes_pagamentos_juros CHECK ((taxa_juros_percentual >= 0) AND (taxa_juros_percentual <= 100)),
  CONSTRAINT ck_condicoes_pagamentos_multa CHECK ((multa_percentual >= 0) AND (multa_percentual <= 100)),
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: condicoes_pagamentos_parcelas
-- ============================================
CREATE TABLE IF NOT EXISTS condicoes_pagamentos_parcelas (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  id_condicao_pagamento INT NOT NULL,
  numero_parcela INT NOT NULL,
  percentual DECIMAL(9,6) NOT NULL,
  prazo_dias INT NOT NULL,
  id_metodo_pagamento INT NOT NULL,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  UNIQUE KEY uk_condicoes_pagamentos_parcelas (id_condicao_pagamento, numero_parcela),
  CONSTRAINT ck_condicoes_pagamentos_parcelas_numero CHECK (numero_parcela > 0),
  CONSTRAINT ck_condicoes_pagamentos_parcelas_percentual CHECK ((percentual > 0) AND (percentual <= 100)),
  CONSTRAINT ck_condicoes_pagamentos_parcelas_prazo CHECK (prazo_dias >= 0),
  FOREIGN KEY (id_condicao_pagamento) REFERENCES condicoes_pagamentos(id),
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id),
  FOREIGN KEY (id_metodo_pagamento) REFERENCES metodos_pagamento(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: clientes
-- ============================================
CREATE TABLE IF NOT EXISTS clientes (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  tipo_pessoa ENUM('FISICA', 'JURIDICA') NOT NULL,
  nome_razao_social VARCHAR(60) NOT NULL,
  cpf_cnpj VARCHAR(14) NULL UNIQUE,
  rg_ie VARCHAR(15) NULL,
  apelido_nome_fantasia VARCHAR(40) NULL,
  id_cidade INT NOT NULL,
  bairro VARCHAR(50) NULL,
  logradouro VARCHAR(50) NULL,
  numero VARCHAR(5) NULL,
  complemento VARCHAR(50) NULL,
  cep VARCHAR(8) NULL,
  telefone VARCHAR(12) NULL,
  email VARCHAR(50) NULL,
  limite_credito DECIMAL(7,2) NOT NULL DEFAULT 0,
  id_condicao_pagamento INT NULL,
  observacao TEXT NULL,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  CONSTRAINT ck_clientes_cpf_cnpj CHECK ((cpf_cnpj IS NULL) OR (LENGTH(TRIM(cpf_cnpj)) > 0)),
  CONSTRAINT ck_clientes_limite_credito CHECK (limite_credito >= 0),
  CONSTRAINT ck_clientes_nome CHECK (LENGTH(TRIM(nome_razao_social)) > 0),
  FOREIGN KEY (id_cidade) REFERENCES cidades(id),
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id),
  FOREIGN KEY (id_condicao_pagamento) REFERENCES condicoes_pagamentos(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: emitentes
-- ============================================
CREATE TABLE IF NOT EXISTS emitentes (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  tipo_pessoa ENUM('FISICA', 'JURIDICA') NOT NULL,
  nome_razao_social VARCHAR(60) NOT NULL,
  cpf_cnpj VARCHAR(14) NULL UNIQUE,
  rg_ie VARCHAR(15) NULL,
  apelido_nome_fantasia VARCHAR(40) NULL,
  id_cidade INT NOT NULL,
  bairro VARCHAR(50) NULL,
  logradouro VARCHAR(50) NULL,
  numero VARCHAR(5) NULL,
  complemento VARCHAR(50) NULL,
  cep VARCHAR(8) NULL,
  telefone VARCHAR(12) NULL,
  email VARCHAR(50) NULL,
  inscricao_municipal VARCHAR(15) NULL,
  regime_tributario ENUM('SIMPLES_NACIONAL', 'SIMPLES_NACIONAL_EXCESSO', 'LUCRO_PRESUMIDO', 'LUCRO_REAL', 'MEI') NULL,
  observacao TEXT NULL,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  CONSTRAINT ck_emitentes_cpf_cnpj CHECK ((cpf_cnpj IS NULL) OR (LENGTH(TRIM(cpf_cnpj)) > 0)),
  CONSTRAINT ck_emitentes_nome CHECK (LENGTH(TRIM(nome_razao_social)) > 0),
  FOREIGN KEY (id_cidade) REFERENCES cidades(id),
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: fornecedores
-- ============================================
CREATE TABLE IF NOT EXISTS fornecedores (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  tipo_pessoa ENUM('FISICA', 'JURIDICA') NOT NULL,
  nome_razao_social VARCHAR(60) NOT NULL,
  cpf_cnpj VARCHAR(14) NULL UNIQUE,
  rg_ie VARCHAR(15) NULL,
  apelido_nome_fantasia VARCHAR(40) NULL,
  id_cidade INT NOT NULL,
  bairro VARCHAR(50) NULL,
  logradouro VARCHAR(50) NULL,
  numero VARCHAR(5) NULL,
  complemento VARCHAR(50) NULL,
  cep VARCHAR(8) NULL,
  telefone VARCHAR(12) NULL,
  email VARCHAR(50) NULL,
  observacao TEXT NULL,
  id_condicao_pagamento INT NOT NULL,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  CONSTRAINT ck_fornecedores_cpf_cnpj CHECK ((cpf_cnpj IS NULL) OR (LENGTH(TRIM(cpf_cnpj)) > 0)),
  CONSTRAINT ck_fornecedores_nome CHECK (LENGTH(TRIM(nome_razao_social)) > 0),
  FOREIGN KEY (id_cidade) REFERENCES cidades(id),
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id),
  FOREIGN KEY (id_condicao_pagamento) REFERENCES condicoes_pagamentos(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: transportadoras
-- ============================================
CREATE TABLE IF NOT EXISTS transportadoras (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  tipo_pessoa ENUM('FISICA', 'JURIDICA') NOT NULL,
  nome_razao_social VARCHAR(60) NOT NULL,
  cpf_cnpj VARCHAR(14) NULL UNIQUE,
  rg_ie VARCHAR(15) NULL,
  apelido_nome_fantasia VARCHAR(40) NULL,
  id_cidade INT NOT NULL,
  bairro VARCHAR(50) NULL,
  logradouro VARCHAR(50) NULL,
  numero VARCHAR(5) NULL,
  complemento VARCHAR(50) NULL,
  cep VARCHAR(8) NULL,
  telefone VARCHAR(12) NULL,
  email VARCHAR(50) NULL,
  rntrc VARCHAR(8) NULL,
  observacao TEXT NULL,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  CONSTRAINT ck_transportadoras_cpf_cnpj CHECK ((cpf_cnpj IS NULL) OR (LENGTH(TRIM(cpf_cnpj)) > 0)),
  CONSTRAINT ck_transportadoras_nome CHECK (LENGTH(TRIM(nome_razao_social)) > 0),
  FOREIGN KEY (id_cidade) REFERENCES cidades(id),
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: veiculos
-- ============================================
CREATE TABLE IF NOT EXISTS veiculos (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  id_transportadora INT NULL,
  id_estado INT NOT NULL,
  placa VARCHAR(7) NOT NULL,
  rntrc VARCHAR(8) NULL,
  renavam VARCHAR(11) NULL,
  tipo_veiculo VARCHAR(50) NULL,
  marca_modelo VARCHAR(50) NULL,
  observacao TEXT NULL,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  CONSTRAINT ck_veiculos_placa CHECK (LENGTH(TRIM(placa)) > 0),
  FOREIGN KEY (id_transportadora) REFERENCES transportadoras(id),
  FOREIGN KEY (id_estado) REFERENCES estados(id),
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: categorias
-- ============================================
CREATE TABLE IF NOT EXISTS categorias (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  categoria VARCHAR(30) NOT NULL UNIQUE,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: unidades_medida
-- ============================================
CREATE TABLE IF NOT EXISTS unidades_medida (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  sigla VARCHAR(5) NOT NULL UNIQUE,
  unidade_medida VARCHAR(30) NOT NULL,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  CONSTRAINT ck_unidades_medida_descricao CHECK (LENGTH(TRIM(unidade_medida)) > 0),
  CONSTRAINT ck_unidades_medida_sigla CHECK (LENGTH(TRIM(sigla)) > 0),
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: produtos
-- ============================================
CREATE TABLE IF NOT EXISTS produtos (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  produto VARCHAR(70) NOT NULL,
  referencia VARCHAR(20) NULL,
  preco_venda DECIMAL(7,2) NULL,
  estoque_minimo DECIMAL(12,6) NOT NULL DEFAULT 0,
  peso_bruto DECIMAL(15,6) NOT NULL DEFAULT 0,
  peso_liquido DECIMAL(15,6) NOT NULL DEFAULT 0,
  saldo DECIMAL(17,6) NOT NULL DEFAULT 0,
  custo_medio DECIMAL(17,6) NOT NULL DEFAULT 0,
  tipo ENUM('PRODUTO_FINAL', 'MATERIA_PRIMA') NOT NULL DEFAULT 'PRODUTO_FINAL',
  id_categoria INT NOT NULL,
  id_unidade_medida INT NOT NULL,
  observacao TEXT NULL,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  FOREIGN KEY (id_categoria) REFERENCES categorias(id),
  FOREIGN KEY (id_unidade_medida) REFERENCES unidades_medida(id),
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: nfes_entrada
-- ============================================
CREATE TABLE IF NOT EXISTS nfes_entrada (
  numero VARCHAR(9) NOT NULL,
  modelo VARCHAR(2) NOT NULL DEFAULT '55',
  serie VARCHAR(3) NOT NULL DEFAULT '1',
  id_fornecedor INT NOT NULL,
  id_transportadora INT NULL,
  id_condicao_pagamento INT NULL,
  data_emissao DATE NOT NULL,
  data_chegada DATE NULL,
  tipo_frete ENUM('CIF', 'FOB', 'SEM') NOT NULL DEFAULT 'CIF',
  valor_produtos DECIMAL(17,6) NOT NULL DEFAULT 0,
  valor_frete DECIMAL(17,6) NOT NULL DEFAULT 0,
  valor_seguro DECIMAL(17,6) NOT NULL DEFAULT 0,
  valor_outras_despesas DECIMAL(17,6) NOT NULL DEFAULT 0,
  valor_desconto DECIMAL(17,6) NOT NULL DEFAULT 0,
  valor_total DECIMAL(17,6) NOT NULL DEFAULT 0,
  observacao TEXT NULL,
  situacao ENUM('PENDENTE', 'CONFIRMADA', 'CANCELADA') NOT NULL DEFAULT 'PENDENTE',
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  PRIMARY KEY (numero, modelo, serie, id_fornecedor),
  CONSTRAINT ck_nfes_entrada_data_chegada CHECK ((data_chegada IS NULL) OR (data_chegada >= data_emissao)),
  CONSTRAINT ck_nfes_entrada_valor_desconto CHECK (valor_desconto >= 0),
  CONSTRAINT ck_nfes_entrada_valor_frete CHECK (valor_frete >= 0),
  CONSTRAINT ck_nfes_entrada_valor_outras CHECK (valor_outras_despesas >= 0),
  CONSTRAINT ck_nfes_entrada_valor_produtos CHECK (valor_produtos >= 0),
  CONSTRAINT ck_nfes_entrada_valor_seguro CHECK (valor_seguro >= 0),
  CONSTRAINT ck_nfes_entrada_valor_total CHECK (valor_total >= 0),
  FOREIGN KEY (id_fornecedor) REFERENCES fornecedores(id),
  FOREIGN KEY (id_transportadora) REFERENCES transportadoras(id),
  FOREIGN KEY (id_condicao_pagamento) REFERENCES condicoes_pagamentos(id),
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: contas_pagar
-- ============================================
CREATE TABLE IF NOT EXISTS contas_pagar (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  nota_numero VARCHAR(9) NULL,
  nota_modelo VARCHAR(2) NULL,
  nota_serie VARCHAR(3) NULL,
  id_fornecedor INT NOT NULL,
  id_condicao_pagamento INT NULL,
  descricao VARCHAR(150) NOT NULL,
  numero_parcela SMALLINT NOT NULL DEFAULT 1,
  total_parcelas SMALLINT NOT NULL DEFAULT 1,
  data_emissao DATE NULL,
  data_vencimento DATE NOT NULL,
  data_pagamento DATE NULL,
  valor_original DECIMAL(7,2) NOT NULL,
  valor_pago DECIMAL(7,2) NOT NULL DEFAULT 0,
  valor_desconto DECIMAL(7,2) NOT NULL DEFAULT 0,
  valor_juros DECIMAL(7,2) NOT NULL DEFAULT 0,
  valor_multa DECIMAL(7,2) NOT NULL DEFAULT 0,
  valor_total DECIMAL(7,2) NOT NULL,
  `status` ENUM('PENDENTE', 'PAGO', 'PARCIAL', 'CANCELADO') NOT NULL DEFAULT 'PENDENTE',
  observacao TEXT NULL,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  CONSTRAINT ck_contas_pagar_numero_parcela CHECK (numero_parcela > 0),
  CONSTRAINT ck_contas_pagar_valor_original CHECK (valor_original >= 0),
  CONSTRAINT ck_contas_pagar_valor_pago CHECK (valor_pago >= 0),
  CONSTRAINT ck_contas_pagar_valor_total CHECK (valor_total >= 0),
  FOREIGN KEY (nota_numero, nota_modelo, nota_serie, id_fornecedor) REFERENCES nfes_entrada(numero, modelo, serie, id_fornecedor),
  FOREIGN KEY (id_fornecedor) REFERENCES fornecedores(id),
  FOREIGN KEY (id_condicao_pagamento) REFERENCES condicoes_pagamentos(id),
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: nfes_entrada_itens
-- ============================================
CREATE TABLE IF NOT EXISTS nfes_entrada_itens (
  nota_numero VARCHAR(9) NOT NULL,
  nota_modelo VARCHAR(2) NOT NULL,
  nota_serie VARCHAR(3) NOT NULL,
  id_fornecedor INT NOT NULL,
  id_produto INT NOT NULL,
  sequencia SMALLINT NOT NULL,
  quantidade DECIMAL(17,6) NOT NULL,
  valor_unitario DECIMAL(17,6) NOT NULL,
  valor_desconto DECIMAL(17,6) NOT NULL DEFAULT 0,
  percentual_desconto DECIMAL(5,2) NOT NULL DEFAULT 0,
  valor_total DECIMAL(17,6) NOT NULL,
  rateio_frete DECIMAL(17,6) NOT NULL DEFAULT 0,
  rateio_seguro DECIMAL(17,6) NOT NULL DEFAULT 0,
  rateio_outras DECIMAL(17,6) NOT NULL DEFAULT 0,
  custo_final DECIMAL(17,6) NULL,
  custo_medio DECIMAL(12,6) NULL,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  PRIMARY KEY (nota_numero, nota_modelo, nota_serie, id_fornecedor, id_produto, sequencia),
  CONSTRAINT ck_nfes_entrada_itens_percentual CHECK ((percentual_desconto >= 0) AND (percentual_desconto <= 100)),
  CONSTRAINT ck_nfes_entrada_itens_quantidade CHECK (quantidade > 0),
  CONSTRAINT ck_nfes_entrada_itens_sequencia CHECK (sequencia > 0),
  CONSTRAINT ck_nfes_entrada_itens_valor_desconto CHECK (valor_desconto >= 0),
  CONSTRAINT ck_nfes_entrada_itens_valor_total CHECK (valor_total >= 0),
  CONSTRAINT ck_nfes_entrada_itens_valor_unitario CHECK (valor_unitario >= 0),
  FOREIGN KEY (nota_numero, nota_modelo, nota_serie, id_fornecedor) REFERENCES nfes_entrada(numero, modelo, serie, id_fornecedor) ON DELETE CASCADE,
  FOREIGN KEY (id_produto) REFERENCES produtos(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: vendas
-- ============================================
CREATE TABLE IF NOT EXISTS vendas (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  id_emitente INT NOT NULL,
  id_cliente INT NOT NULL,
  data_venda DATETIME(6) NOT NULL,
  valor_total DECIMAL(7,2) NOT NULL DEFAULT 0,
  observacao TEXT NULL,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  CONSTRAINT ck_vendas_valor_total CHECK (valor_total >= 0),
  FOREIGN KEY (id_emitente) REFERENCES emitentes(id),
  FOREIGN KEY (id_cliente) REFERENCES clientes(id),
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: nfes_saida
-- ============================================
CREATE TABLE IF NOT EXISTS nfes_saida (
  numero VARCHAR(9) NOT NULL,
  modelo VARCHAR(2) NOT NULL DEFAULT '55',
  serie VARCHAR(3) NOT NULL DEFAULT '1',
  id_emitente INT NOT NULL,
  id_cliente INT NOT NULL,
  id_transportadora INT NULL,
  id_venda INT NULL,
  id_condicao_pagamento INT NULL,
  data_emissao DATE NOT NULL,
  data_saida DATE NULL,
  tipo_frete ENUM('CIF', 'FOB', 'SEM') NOT NULL DEFAULT 'CIF',
  valor_produtos DECIMAL(17,6) NOT NULL DEFAULT 0,
  valor_frete DECIMAL(17,6) NOT NULL DEFAULT 0,
  valor_seguro DECIMAL(17,6) NOT NULL DEFAULT 0,
  valor_outras_despesas DECIMAL(17,6) NOT NULL DEFAULT 0,
  valor_desconto DECIMAL(17,6) NOT NULL DEFAULT 0,
  valor_total DECIMAL(17,6) NOT NULL DEFAULT 0,
  observacao TEXT NULL,
  situacao ENUM('PENDENTE', 'CONFIRMADA', 'CANCELADA') NOT NULL DEFAULT 'PENDENTE',
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  PRIMARY KEY (numero, modelo, serie, id_emitente),
  CONSTRAINT ck_nfes_saida_data_saida CHECK ((data_saida IS NULL) OR (data_saida >= data_emissao)),
  CONSTRAINT ck_nfes_saida_valor_desconto CHECK (valor_desconto >= 0),
  CONSTRAINT ck_nfes_saida_valor_frete CHECK (valor_frete >= 0),
  CONSTRAINT ck_nfes_saida_valor_outras CHECK (valor_outras_despesas >= 0),
  CONSTRAINT ck_nfes_saida_valor_produtos CHECK (valor_produtos >= 0),
  CONSTRAINT ck_nfes_saida_valor_seguro CHECK (valor_seguro >= 0),
  CONSTRAINT ck_nfes_saida_valor_total CHECK (valor_total >= 0),
  FOREIGN KEY (id_emitente) REFERENCES emitentes(id),
  FOREIGN KEY (id_cliente) REFERENCES clientes(id),
  FOREIGN KEY (id_transportadora) REFERENCES transportadoras(id),
  FOREIGN KEY (id_venda) REFERENCES vendas(id),
  FOREIGN KEY (id_condicao_pagamento) REFERENCES condicoes_pagamentos(id),
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: contas_receber
-- ============================================
CREATE TABLE IF NOT EXISTS contas_receber (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  nota_numero VARCHAR(9) NULL,
  nota_modelo VARCHAR(2) NULL,
  nota_serie VARCHAR(3) NULL,
  id_emitente INT NULL,
  id_cliente INT NOT NULL,
  id_venda INT NULL,
  id_condicao_pagamento INT NULL,
  descricao VARCHAR(150) NOT NULL,
  numero_parcela SMALLINT NOT NULL DEFAULT 1,
  total_parcelas SMALLINT NOT NULL DEFAULT 1,
  data_emissao DATE NULL,
  data_vencimento DATE NOT NULL,
  data_recebimento DATE NULL,
  valor_original DECIMAL(7,2) NOT NULL,
  valor_recebido DECIMAL(7,2) NOT NULL DEFAULT 0,
  valor_desconto DECIMAL(7,2) NOT NULL DEFAULT 0,
  valor_juros DECIMAL(7,2) NOT NULL DEFAULT 0,
  valor_multa DECIMAL(7,2) NOT NULL DEFAULT 0,
  valor_total DECIMAL(7,2) NOT NULL,
  `status` ENUM('PENDENTE', 'RECEBIDO', 'PARCIAL', 'CANCELADO') NOT NULL DEFAULT 'PENDENTE',
  observacao TEXT NULL,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  CONSTRAINT ck_contas_receber_numero_parcela CHECK (numero_parcela > 0),
  CONSTRAINT ck_contas_receber_valor_original CHECK (valor_original >= 0),
  CONSTRAINT ck_contas_receber_valor_recebido CHECK (valor_recebido >= 0),
  CONSTRAINT ck_contas_receber_valor_total CHECK (valor_total >= 0),
  FOREIGN KEY (nota_numero, nota_modelo, nota_serie, id_emitente) REFERENCES nfes_saida(numero, modelo, serie, id_emitente),
  FOREIGN KEY (id_cliente) REFERENCES clientes(id),
  FOREIGN KEY (id_venda) REFERENCES vendas(id),
  FOREIGN KEY (id_condicao_pagamento) REFERENCES condicoes_pagamentos(id),
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: nfes_saida_itens
-- ============================================
CREATE TABLE IF NOT EXISTS nfes_saida_itens (
  nota_numero VARCHAR(9) NOT NULL,
  nota_modelo VARCHAR(2) NOT NULL,
  nota_serie VARCHAR(3) NOT NULL,
  id_emitente INT NOT NULL,
  id_produto INT NOT NULL,
  sequencia SMALLINT NOT NULL,
  quantidade DECIMAL(17,6) NOT NULL,
  valor_unitario DECIMAL(17,6) NOT NULL,
  valor_desconto DECIMAL(17,6) NOT NULL DEFAULT 0,
  percentual_desconto DECIMAL(5,2) NOT NULL DEFAULT 0,
  valor_total DECIMAL(17,6) NOT NULL,
  rateio_frete DECIMAL(17,6) NOT NULL DEFAULT 0,
  rateio_seguro DECIMAL(17,6) NOT NULL DEFAULT 0,
  rateio_outras DECIMAL(17,6) NOT NULL DEFAULT 0,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  PRIMARY KEY (nota_numero, nota_modelo, nota_serie, id_emitente, id_produto, sequencia),
  CONSTRAINT ck_nfes_saida_itens_percentual CHECK ((percentual_desconto >= 0) AND (percentual_desconto <= 100)),
  CONSTRAINT ck_nfes_saida_itens_quantidade CHECK (quantidade > 0),
  CONSTRAINT ck_nfes_saida_itens_sequencia CHECK (sequencia > 0),
  CONSTRAINT ck_nfes_saida_itens_valor_desconto CHECK (valor_desconto >= 0),
  CONSTRAINT ck_nfes_saida_itens_valor_total CHECK (valor_total >= 0),
  CONSTRAINT ck_nfes_saida_itens_valor_unitario CHECK (valor_unitario >= 0),
  FOREIGN KEY (nota_numero, nota_modelo, nota_serie, id_emitente) REFERENCES nfes_saida(numero, modelo, serie, id_emitente) ON DELETE CASCADE,
  FOREIGN KEY (id_produto) REFERENCES produtos(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: pedidos
-- ============================================
CREATE TABLE IF NOT EXISTS pedidos (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  id_cliente INT NOT NULL,
  id_emitente INT NOT NULL,
  data_pedido DATETIME(6) NOT NULL,
  data_previsao_entrega DATETIME(6) NULL,
  data_entrega DATETIME(6) NULL,
  `status` ENUM('AGUARDANDO_APROVACAO_ARTE', 'ARTE_APROVADA', 'EM_PRODUCAO', 'PRONTO_RETIRADA', 'ENVIADO', 'ENTREGUE', 'CANCELADO') NOT NULL DEFAULT 'AGUARDANDO_APROVACAO_ARTE',
  id_venda INT NULL,
  valor_total DECIMAL(7,2) NOT NULL DEFAULT 0,
  observacao TEXT NULL,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  CONSTRAINT ck_pedidos_valor_total CHECK (valor_total >= 0),
  FOREIGN KEY (id_cliente) REFERENCES clientes(id),
  FOREIGN KEY (id_emitente) REFERENCES emitentes(id),
  FOREIGN KEY (id_venda) REFERENCES vendas(id),
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: ordens_servico
-- ============================================
CREATE TABLE IF NOT EXISTS ordens_servico (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  id_pedido INT NOT NULL,
  id_emitente INT NOT NULL,
  id_cliente INT NOT NULL,
  data_abertura DATETIME(6) NOT NULL,
  data_previsao_conclusao DATETIME(6) NULL,
  data_conclusao DATETIME(6) NULL,
  `status` ENUM('ABERTA', 'EM_ANDAMENTO', 'AGUARDANDO_MATERIAL', 'CONCLUIDA', 'CANCELADA') NOT NULL DEFAULT 'ABERTA',
  valor_total DECIMAL(7,2) NOT NULL DEFAULT 0,
  observacao TEXT NULL,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  CONSTRAINT ck_ordens_servico_valor_total CHECK (valor_total >= 0),
  FOREIGN KEY (id_pedido) REFERENCES pedidos(id),
  FOREIGN KEY (id_emitente) REFERENCES emitentes(id),
  FOREIGN KEY (id_cliente) REFERENCES clientes(id),
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: pedidos_itens
-- ============================================
CREATE TABLE IF NOT EXISTS pedidos_itens (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  id_pedido INT NOT NULL,
  id_produto INT NOT NULL,
  descricao_personalizacao TEXT NULL,
  quantidade DECIMAL(12,6) NOT NULL,
  valor_unitario DECIMAL(9,6) NOT NULL,
  valor_desconto DECIMAL(9,6) NOT NULL DEFAULT 0,
  valor_total DECIMAL(9,6) NOT NULL,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  CONSTRAINT ck_pedidos_itens_quantidade CHECK (quantidade > 0),
  CONSTRAINT ck_pedidos_itens_valor_desconto CHECK (valor_desconto >= 0),
  CONSTRAINT ck_pedidos_itens_valor_total CHECK (valor_total >= 0),
  CONSTRAINT ck_pedidos_itens_valor_unitario CHECK (valor_unitario >= 0),
  FOREIGN KEY (id_pedido) REFERENCES pedidos(id),
  FOREIGN KEY (id_produto) REFERENCES produtos(id),
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: ordens_servico_itens
-- ============================================
CREATE TABLE IF NOT EXISTS ordens_servico_itens (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  id_ordem_servico INT NOT NULL,
  id_pedido_item INT NOT NULL,
  id_produto INT NOT NULL,
  descricao_personalizacao TEXT NULL,
  quantidade DECIMAL(12,6) NOT NULL,
  valor_unitario DECIMAL(9,6) NOT NULL,
  valor_desconto DECIMAL(9,6) NOT NULL DEFAULT 0,
  valor_total DECIMAL(9,6) NOT NULL,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  CONSTRAINT ck_ordens_servico_itens_quantidade CHECK (quantidade > 0),
  CONSTRAINT ck_ordens_servico_itens_valor_desconto CHECK (valor_desconto >= 0),
  CONSTRAINT ck_ordens_servico_itens_valor_total CHECK (valor_total >= 0),
  CONSTRAINT ck_ordens_servico_itens_valor_unitario CHECK (valor_unitario >= 0),
  FOREIGN KEY (id_ordem_servico) REFERENCES ordens_servico(id),
  FOREIGN KEY (id_pedido_item) REFERENCES pedidos_itens(id),
  FOREIGN KEY (id_produto) REFERENCES produtos(id),
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Tabela: vendas_itens
-- ============================================
CREATE TABLE IF NOT EXISTS vendas_itens (
  id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  id_venda INT NOT NULL,
  id_produto INT NOT NULL,
  quantidade DECIMAL(12,6) NOT NULL,
  valor_unitario DECIMAL(9,6) NOT NULL,
  valor_desconto DECIMAL(9,6) NOT NULL DEFAULT 0,
  valor_total DECIMAL(9,6) NOT NULL,
  data_criacao DATETIME(6) NOT NULL,
  data_ultima_alteracao DATETIME(6) NOT NULL,
  id_usuario_ultima_alteracao INT NOT NULL,
  ativo BOOLEAN NOT NULL DEFAULT TRUE,
  CONSTRAINT ck_vendas_itens_quantidade CHECK (quantidade > 0),
  CONSTRAINT ck_vendas_itens_valor_desconto CHECK (valor_desconto >= 0),
  CONSTRAINT ck_vendas_itens_valor_total CHECK (valor_total >= 0),
  CONSTRAINT ck_vendas_itens_valor_unitario CHECK (valor_unitario >= 0),
  FOREIGN KEY (id_venda) REFERENCES vendas(id),
  FOREIGN KEY (id_produto) REFERENCES produtos(id),
  FOREIGN KEY (id_usuario_ultima_alteracao) REFERENCES usuarios(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- Dados iniciais
-- ============================================

-- usuarios
INSERT INTO usuarios (id, nome, email, senha, telefone, ultimo_acesso, data_criacao, data_ultima_alteracao, ativo) VALUES
(1,'Admin','admin@sistema.com','admin',NULL,NULL,'2026-06-06 13:05:42.000000','2026-06-06 13:05:42.000000',1);

-- paises
INSERT INTO paises (id, pais, sigla, ddi, moeda, data_criacao, data_ultima_alteracao, id_usuario_ultima_alteracao, ativo) VALUES
(1,'BRASIL','BRA','+55','BRL','2026-06-06 17:23:28.000000','2026-07-01 22:00:08.002273',1,1),
(2,'ARGENTINA','ARG','+54','ARS','2026-06-06 17:23:28.000000','2026-07-01 22:24:10.880668',1,1),
(4,'URUGUAI','URY','+598','UYU','2026-06-06 17:23:28.000000','2026-07-01 22:24:18.817307',1,1),
(5,'CHILE','CHL','+56','CLP','2026-06-06 17:23:28.000000','2026-07-01 22:24:21.783065',1,1),
(6,'ITÁLIA','ITA','+39','BRL','2026-06-06 17:25:14.264832','2026-07-01 22:24:24.625419',1,1),
(7,'ESTADOS UNIDOS DA AMÉRICA','EUA','+1','USD','2026-06-20 14:46:38.735292','2026-07-01 22:25:16.166459',1,0);

-- estados
INSERT INTO estados (id, estado, uf, id_pais, data_criacao, data_ultima_alteracao, id_usuario_ultima_alteracao, ativo) VALUES
(1,'PARANÁ','PR',1,'2026-06-06 17:23:29.000000','2026-07-01 22:24:32.167954',1,1),
(2,'SÃO PAULO','SP',1,'2026-06-06 17:23:29.000000','2026-07-01 22:24:34.220652',1,1),
(3,'RIO DE JANEIRO','RJ',1,'2026-06-06 17:23:29.000000','2026-07-01 22:24:36.680990',1,1),
(4,'SANTA CATARINA','SC',1,'2026-06-06 17:23:29.000000','2026-07-01 22:24:39.403625',1,1),
(5,'RIO GRANDE DO SUL','RS',1,'2026-06-06 17:23:29.000000','2026-07-01 22:24:41.364757',1,1),
(6,'NEVADA','NV',7,'2026-06-20 14:48:20.318190','2026-07-01 22:24:43.446936',1,1);

-- cidades
INSERT INTO cidades (id, cidade, id_estado, codigo_ibge, ddd, data_criacao, data_ultima_alteracao, id_usuario_ultima_alteracao, ativo) VALUES
(1,'FOZ DO IGUAÇU',1,'4108304','45','2026-06-06 17:23:32.000000','2026-07-01 22:24:47.774263',1,1),
(2,'SÃO PAULO',2,'3550308','11','2026-06-06 17:23:32.000000','2026-07-01 22:24:49.725661',1,1),
(3,'RIO DE JANEIRO',3,'3304557','21','2026-06-06 17:23:32.000000','2026-07-01 22:24:52.100559',1,1),
(4,'FLORIANÓPOLIS',4,'4205407','48','2026-06-06 17:23:32.000000','2026-07-01 22:24:54.399986',1,1),
(5,'PORTO ALEGRE',5,'4314902','51','2026-06-06 17:23:32.000000','2026-07-01 22:24:59.567803',1,1),
(6,'MISSAL',1,'4116059','45','2026-06-19 15:24:04.584654','2026-07-01 22:24:57.265059',1,1),
(7,'LAS VEGAS',6,'2496','72','2026-07-01 18:00:21.690597','2026-07-01 22:25:01.666761',1,1);

-- metodos_pagamento
INSERT INTO metodos_pagamento (id, sigla, metodo, data_criacao, data_ultima_alteracao, id_usuario_ultima_alteracao, ativo) VALUES
(1,'BOL','BOLETO','2026-06-27 14:14:01.664741','2026-07-01 22:33:34.191149',1,1),
(2,'PIX','PIX','2026-06-27 14:14:09.328622','2026-07-01 22:33:36.977446',1,1),
(3,'CRED','CARTÃO DE CRÉDITO','2026-06-27 14:15:05.729610','2026-07-01 22:33:39.378429',1,1),
(4,'DIN','DINHEIRO','2026-07-04 14:16:06.882509','2026-07-04 14:16:06.882511',1,1);

-- condicoes_pagamentos
INSERT INTO condicoes_pagamentos (id, condicao_pagamento, desconto_percentual, multa_percentual, taxa_juros_percentual, data_criacao, data_ultima_alteracao, id_usuario_ultima_alteracao, ativo) VALUES
(1,'À VISTA DINHEIRO',5.00,0.00,0.00,'2026-07-04 14:47:35.495814','2026-07-04 14:47:35.495816',1,1),
(2,'À VISTA PIX',3.00,0.00,0.00,'2026-07-04 15:13:18.348925','2026-07-04 15:13:18.348926',1,1),
(3,'2X SEM JUROS',0.00,2.00,0.00,'2026-07-04 15:15:04.603859','2026-07-04 15:24:40.933148',1,1),
(5,'30/60/90 BOLETO BANCÁRIO',2.00,5.00,2.00,'2026-10-09 20:03:32.535174','2026-11-27 19:30:14.491658',1,1),
(6,'7 14 21 BOLETO BANCARIO',2.00,5.00,2.00,'2026-11-27 20:09:54.745932','2026-11-27 20:09:54.745935',1,1);

-- condicoes_pagamentos_parcelas
INSERT INTO condicoes_pagamentos_parcelas (id, id_condicao_pagamento, numero_parcela, percentual, prazo_dias, id_metodo_pagamento, data_criacao, data_ultima_alteracao, id_usuario_ultima_alteracao, ativo) VALUES
(1,1,1,100.000000,0,4,'2026-07-04 14:47:35.503002','2026-07-04 14:47:35.503003',1,1),
(2,2,1,100.000000,0,2,'2026-07-04 15:13:18.355493','2026-07-04 15:13:18.355493',1,1),
(4,3,1,50.000000,30,3,'2026-07-04 15:24:41.516425','2026-07-04 15:24:41.516427',1,1),
(5,3,2,50.000000,60,3,'2026-07-04 15:24:41.516428','2026-07-04 15:24:41.516428',1,1),
(13,5,1,33.333400,30,1,'2026-11-27 19:30:14.562682','2026-11-27 19:30:14.562684',1,1),
(14,5,2,33.333300,60,1,'2026-11-27 19:30:14.562745','2026-11-27 19:30:14.562745',1,1),
(15,5,3,33.333300,90,1,'2026-11-27 19:30:14.562746','2026-11-27 19:30:14.562746',1,1),
(16,6,1,33.333300,7,1,'2026-11-27 20:09:54.797272','2026-11-27 20:09:54.797275',1,1),
(17,6,2,33.333300,14,1,'2026-11-27 20:09:54.797310','2026-11-27 20:09:54.797311',1,1),
(18,6,3,33.333400,21,1,'2026-11-27 20:09:54.797311','2026-11-27 20:09:54.797312',1,1);

-- clientes
INSERT INTO clientes (id, tipo_pessoa, nome_razao_social, cpf_cnpj, rg_ie, apelido_nome_fantasia, id_cidade, bairro, logradouro, numero, complemento, cep, telefone, email, limite_credito, id_condicao_pagamento, observacao, data_criacao, data_ultima_alteracao, id_usuario_ultima_alteracao, ativo) VALUES
(1,'FISICA','JOÃO DA SILVA','12345678901','123456789','JOÃO',1,'CENTRO','RUA DAS FLORES','100',NULL,'85851000','45999990001','joao@email.com',1000.00,3,NULL,'2026-06-13 13:11:06.000000','2026-07-04 21:13:42.476130',1,1),
(2,'JURIDICA','EMPRESA ALPHA LTDA','11222333000181','111222333','ALPHA',2,'JARDIM AMÉRICA','AV. PAULISTA','200','SALA 1','01310100','11999990002','alpha@empresa.com',500.00,NULL,NULL,'2026-06-13 13:11:06.000000','2026-07-01 22:25:33.894235',1,1),
(3,'FISICA','MARIA OLIVEIRA','23456789012','234567890','MARIA',3,'COPACABANA','RUA BARATA RIBEIRO','300',NULL,'22011010','21999990003','maria@email.com',2000.00,NULL,NULL,'2026-06-13 13:11:06.000000','2026-07-01 22:25:36.837355',1,1),
(4,'JURIDICA','BETA COMÉRCIO S.A.','22333444000192','222333444','BETA',4,'CENTRO','RUA FELIPE SCHMIDT','400',NULL,'88010000','48999990004','beta@comercio.com',200.00,NULL,NULL,'2026-06-13 13:11:06.000000','2026-07-01 22:25:43.172153',1,1),
(5,'FISICA','CARLOS PEREIRA','34567890123','345678901','CARLOS',5,'MOINHOS DE VENTO','RUA PADRE CHAGAS','500','APTO 2','90570080','51999990005','carlos@email.com',500.00,1,NULL,'2026-06-13 13:11:06.000000','2026-07-04 21:13:58.427860',1,1),
(6,'JURIDICA','GAMA SERVIÇOS EIRELI','33444555000103','333444555','GAMA',1,'VILA PORTES','AV. DAS CATARATAS','600',NULL,'85853000','45999990006','gama@servicos.com',3000.00,NULL,NULL,'2026-06-13 13:11:06.000000','2026-07-01 22:25:49.317100',1,1),
(7,'FISICA','ANA COSTA','45678901234','456789012','ANA',2,'VILA MARIANA','RUA DOMINGOS DE MORAIS','700',NULL,'04010000','11999990007','ana@email.com',1500.00,2,NULL,'2026-06-13 13:11:06.000000','2026-07-04 21:14:07.089817',1,1),
(8,'JURIDICA','DELTA TECNOLOGIA ME','44555666000114','444555666','DELTA',3,'BARRA DA TIJUCA','AV. DAS AMÉRICAS','800','BLOCO B','22640102','21999990008','delta@tech.com',1300.00,NULL,NULL,'2026-06-13 13:11:06.000000','2026-07-01 22:25:54.078247',1,1),
(9,'FISICA','PEDRO SANTOS','56789012345','567890123','PEDRO',4,'TRINDADE','RUA JOÃO PINTO','900',NULL,'88036001','48999990009','pedro@email.com',800.00,NULL,NULL,'2026-06-13 13:11:06.000000','2026-07-01 22:25:56.678273',1,0),
(10,'JURIDICA','ÉPSILON DISTRIBUIDORA LTDA','55666777000125','555666777','ÉPSILON',5,'CENTRO HISTÓRICO','RUA DOS ANDRADAS','10',NULL,'90020006','51999990010','epsilon@distrib.com',4000.00,NULL,NULL,'2026-06-13 13:11:06.000000','2026-07-01 22:25:59.621545',1,1),
(11,'FISICA','BIANCA EDUARDA FRANÇA','11111111111',NULL,NULL,6,'RENASCER','RUA MACHADO','123',NULL,'85890000','45988334455','bianca@gmail.com',1000.00,NULL,NULL,'2026-06-13 14:33:42.732966','2026-07-01 22:26:01.717398',1,0),
(12,'FISICA','BIANCA EDUARDA FRANÇA','2222222222',NULL,NULL,6,NULL,NULL,NULL,NULL,NULL,NULL,NULL,0.00,NULL,NULL,'2026-06-19 15:25:49.424420','2026-07-01 22:26:04.988791',1,1),
(13,'JURIDICA','CENTRO UNIVERSITÁRIO DINÂMICA DAS CATARATAS','01208350000100',NULL,'UDC',1,'CENTRO','RUA CASTELO BRANCO','440',NULL,'85852150','35236900','UDC@UDC.EDU.BR',0.00,NULL,NULL,'2026-06-27 16:51:20.735478','2026-07-01 22:26:07.100994',1,1);

-- emitentes
INSERT INTO emitentes (id, tipo_pessoa, nome_razao_social, cpf_cnpj, rg_ie, apelido_nome_fantasia, id_cidade, bairro, logradouro, numero, complemento, cep, telefone, email, inscricao_municipal, regime_tributario, observacao, data_criacao, data_ultima_alteracao, id_usuario_ultima_alteracao, ativo) VALUES
(1,'JURIDICA','EMITENTE ALFA COMÉRCIO LTDA','70777888000197','700777888','ALFA COM.',1,'CENTRO','RUA ALMIRANTE BARROSO','111',NULL,'85851000','45977770001','alfa@comercio.com','123456','SIMPLES_NACIONAL',NULL,'2026-06-14 20:08:41.000000','2026-07-04 15:28:52.258662',1,1),
(2,'JURIDICA','BETA INDÚSTRIA S.A.','80888999000108','800888999','BETA IND.',2,'SANTO ANDRÉ','AV. INDUSTRIAL','222','BLOCO A','09030000','11977770002','beta@industria.com','234567','LUCRO_REAL',NULL,'2026-06-14 20:08:41.000000','2026-07-04 15:29:02.262137',1,1),
(3,'FISICA','CLÁUDIO FERREIRA','01234567890','012345678','CLÁUDIO',5,'MENINO DEUS','RUA BARÃO DE ITAPARA','333',NULL,'90130051','51977770003','claudio@email.com',NULL,NULL,NULL,'2026-06-14 20:08:41.000000','2026-07-04 15:29:05.639588',1,1),
(4,'JURIDICA','GAMA SERVIÇOS ME','91999000000119','910999000','GAMA SVC.',4,'COQUEIROS','RUA ARARANGUÁ','444',NULL,'88080000','48977770004','gama@servicos.com','345678','MEI',NULL,'2026-06-14 20:08:41.000000','2026-07-04 15:29:09.108182',1,1),
(5,'JURIDICA','DELTA CONSTRUÇÕES EIRELI','82888111000120','820888111','DELTA CONST.',3,'BOTAFOGO','RUA VOLUNTÁRIOS DA PÁTRIA','555',NULL,'22270010','21977770005','delta@obras.com','456789','LUCRO_PRESUMIDO',NULL,'2026-06-14 20:08:41.000000','2026-07-04 15:29:14.557589',1,1),
(6,'FISICA','SIMONE MARTINS','11234567891','112345678','SIMONE',1,'TRÊS LAGOAS','AV. JK','666','APTO 3','85860000','45977770006','simone@email.com',NULL,NULL,NULL,'2026-06-14 20:08:41.000000','2026-07-04 15:29:18.151423',1,1),
(7,'JURIDICA','ÉPSILON CONSULTORIA LTDA','73777666000131','730777666','ÉPSILON CON.',2,'PINHEIROS','RUA DOS PINHEIROS','777','SALA 5','05422000','11977770007','epsilon@consult.com','567890','SIMPLES_NACIONAL_EXCESSO',NULL,'2026-06-14 20:08:41.000000','2026-07-04 15:29:20.964299',1,1),
(8,'JURIDICA','ZETA ATACADO S.A.','64666555000142','640666555','ZETA ATAC.',5,'BOM FIM','RUA JOÃO ALFREDO','888',NULL,'90050230','51977770008','zeta@atacado.com','678901','LUCRO_REAL',NULL,'2026-06-14 20:08:41.000000','2026-07-04 15:29:23.518867',1,0),
(9,'FISICA','RICARDO SOUZA','21234567892','212345678','RICARDO',3,'TIJUCA','RUA CONDE DE BONFIM','999',NULL,'20520050','21977770009','ricardo@email.com',NULL,NULL,NULL,'2026-06-14 20:08:41.000000','2026-07-04 15:29:25.901400',1,1),
(10,'JURIDICA','ETA IMPORTAÇÕES ME','55444333000153','550444333','ETA IMPORT.',4,'CENTRO','RUA TRAJANO','10','GALPÃO 2','88010010','48977770010','eta@importa.com','789012','LUCRO_PRESUMIDO',NULL,'2026-06-14 20:08:41.000000','2026-07-04 15:29:28.605454',1,1);

-- fornecedores
INSERT INTO fornecedores (id, tipo_pessoa, nome_razao_social, cpf_cnpj, rg_ie, apelido_nome_fantasia, id_cidade, bairro, logradouro, numero, complemento, cep, telefone, email, observacao, id_condicao_pagamento, data_criacao, data_ultima_alteracao, id_usuario_ultima_alteracao, ativo) VALUES
(1,'JURIDICA','FORNECEDOR ALFA LTDA','10111222000131','100111222','ALFA',2,'LAPA','RUA GUAICURUS','101',NULL,'01212000','11988880001','alfa@fornecedor.com',NULL,5,'2026-06-13 13:11:23.000000','2026-07-04 15:27:43.176768',1,1),
(2,'JURIDICA','BETA INSUMOS S.A.','20222333000142','200222333','BETA',1,'VILA INDUSTRIAL','AV. PARANÁ','202','GALPÃO 1','85852000','45988880002','beta@insumos.com',NULL,3,'2026-06-13 13:11:23.000000','2026-07-04 15:27:57.581792',1,1),
(3,'FISICA','ROBERTO LIMA','67890123456','678901234','ROBERTO',5,'PETRÓPOLIS','RUA MOSTARDEIRO','303',NULL,'90430001','51988880003','roberto@email.com',NULL,1,'2026-06-13 13:11:23.000000','2026-07-04 15:28:20.737790',1,1),
(4,'JURIDICA','GAMA MATERIAIS EIRELI','30333444000153','300333444','GAMA MAT.',3,'MADUREIRA','RUA CAROLINA MACHADO','404',NULL,'21310000','21988880004','gama@materiais.com',NULL,1,'2026-06-13 13:11:23.000000','2026-07-04 15:28:23.860246',1,1),
(5,'FISICA','FERNANDA ROCHA','78901234567','789012345','FERNANDA',4,'AGRONÔMICA','RUA ESTEVES JÚNIOR','505','CASA','88015130','48988880005','fernanda@email.com',NULL,1,'2026-06-13 13:11:23.000000','2026-07-04 15:28:27.616603',1,1),
(6,'JURIDICA','DELTA PEÇAS ME','40444555000164','400444555','DELTA PEÇAS',1,'CENTRO','RUA ALMIRANTE BARROSO','606',NULL,'85851000','45988880006','delta@pecas.com',NULL,3,'2026-06-13 13:11:23.000000','2026-07-04 15:28:29.793428',1,1),
(7,'FISICA','LUCAS MENDES','89012345678','890123456','LUCAS',2,'SANTANA','RUA VOLUNTÁRIOS DA PÁTRIA','707',NULL,'02010000','11988880007','lucas@email.com',NULL,1,'2026-06-13 13:11:23.000000','2026-07-04 15:28:32.211187',1,1),
(8,'JURIDICA','ÉPSILON EMBALAGENS LTDA','50555666000175','500555666','ÉPSILON EMB',5,'HUMAITÁ','RUA GENERAL LIMA E SILVA','808',NULL,'90050170','51988880008','epsilon@embalagens.com',NULL,5,'2026-06-13 13:11:23.000000','2026-07-04 15:28:34.542138',1,1),
(9,'JURIDICA','ZETA LOGÍSTICA S.A.','60666777000186','600666777','ZETA LOG.',3,'JACAREPAGUÁ','ESTRADA DO CAFUNDÁ','909','DOCK 3','22750000','21988880009','zeta@logistica.com',NULL,1,'2026-06-13 13:11:23.000000','2026-07-04 15:28:43.574589',1,0),
(10,'FISICA','PATRÍCIA ALVES','90123456789','901234567','PATRÍCIA',4,'ESTREITO','RUA LAURO LINHARES','10',NULL,'88075000','48988880010','patricia@email.com',NULL,1,'2026-06-13 13:11:23.000000','2026-07-04 15:28:37.772954',1,1),
(11,'JURIDICA','CENTRO UNIVERSITÁRIO DINÂMICA DAS CATARATAS','01208350000100',NULL,'UDC',1,'CENTRO','RUA CASTELO BRANCO','349',NULL,'85852010','435236900','UDC@UDC.EDU.BR',NULL,6,'2026-11-27 20:10:06.688332','2026-11-27 20:10:06.688333',1,1);

-- transportadoras
INSERT INTO transportadoras (id, tipo_pessoa, nome_razao_social, cpf_cnpj, rg_ie, apelido_nome_fantasia, id_cidade, bairro, logradouro, numero, complemento, cep, telefone, email, rntrc, observacao, data_criacao, data_ultima_alteracao, id_usuario_ultima_alteracao, ativo) VALUES
(1,'JURIDICA','TRANSPORTADORA ALFA LTDA','46444222000164','460444222','ALFA TRANS.',1,'VILA PORTES','AV. DAS CATARATAS','111',NULL,'85853000','45966660001','alfa@trans.com','77536741',NULL,'2026-06-13 13:21:51.000000','2026-07-04 15:29:36.718804',1,1),
(2,'JURIDICA','BETA CARGAS S.A.','37333111000175','370333111','BETA CARGAS',2,'INTERLAGOS','AV. INTERLAGOS','222','PÁTIO 1','04661000','11966660002','beta@cargas.com','00151829',NULL,'2026-06-13 13:21:51.000000','2026-07-04 15:29:38.988653',1,1);

-- unidades_medida
INSERT INTO unidades_medida (id, sigla, unidade_medida, data_criacao, data_ultima_alteracao, id_usuario_ultima_alteracao, ativo) VALUES
(1,'UN','UNIDADE','2026-06-12 20:25:13.000000','2026-07-04 15:31:37.925652',1,1),
(2,'FL','FOLHA','2026-06-12 20:25:13.000000','2026-07-04 15:31:40.689328',1,1),
(3,'MT','METRO','2026-06-12 20:25:13.000000','2026-07-04 15:31:43.179129',1,1),
(4,'CM','CENTÍMETRO','2026-06-12 20:25:13.000000','2026-07-04 15:31:46.237315',1,1),
(5,'M2','METRO QUADRADO','2026-06-12 20:25:13.000000','2026-07-04 15:31:49.128799',1,1),
(6,'PCT','PACOTE','2026-06-12 20:25:13.000000','2026-07-04 15:31:51.477914',1,1),
(7,'RL','ROLO','2026-06-12 20:25:13.000000','2026-07-04 15:31:53.739576',1,1),
(8,'RES','RESMA','2026-10-09 19:44:43.247295','2026-10-09 19:44:43.247296',1,1),
(9,'LT','LATA','2026-11-06 20:12:57.260660','2026-11-06 20:12:57.260663',1,1);
