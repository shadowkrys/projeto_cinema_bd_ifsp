-- Banco de dados: `db_cinema_ifsp`
--
SET NAMES utf8mb4;

CREATE DATABASE IF NOT EXISTS `db_cinema_ifsp` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE `db_cinema_ifsp`;

-- --------------------------------------------------------

--
-- Estrutura para tabela `assento`
--

CREATE TABLE `assento` (
  `numero_sala` int(11) NOT NULL,
  `fileira` char(2) NOT NULL,
  `numero` int(11) NOT NULL,
  `tipo_assento` varchar(20) NOT NULL
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Despejando dados para a tabela `assento`
--

INSERT INTO `assento` (`numero_sala`, `fileira`, `numero`, `tipo_assento`) VALUES
(1, 'A', 1, 'Normal'),
(1, 'A', 2, 'Normal'),
(1, 'A', 3, 'Normal'),
(1, 'A', 4, 'VIP'),
(1, 'A', 5, 'VIP'),
(1, 'B', 1, 'Normal'),
(1, 'B', 2, 'Normal'),
(1, 'B', 3, 'Normal'),
(1, 'B', 4, 'PCD'),
(1, 'B', 5, 'PCD'),
(2, 'A', 1, 'Normal'),
(2, 'A', 2, 'Normal'),
(2, 'A', 3, 'Normal'),
(2, 'A', 4, 'Normal'),
(2, 'A', 5, 'Normal'),
(2, 'B', 1, 'VIP'),
(2, 'B', 2, 'VIP'),
(2, 'B', 3, 'VIP'),
(2, 'B', 4, 'PCD'),
(2, 'B', 5, 'PCD'),
(3, 'A', 1, 'Normal'),
(3, 'A', 2, 'Normal'),
(3, 'A', 3, 'Normal'),
(3, 'A', 4, 'Normal'),
(3, 'A', 5, 'VIP'),
(4, 'A', 1, 'Normal'),
(4, 'A', 2, 'Normal'),
(4, 'A', 3, 'Normal'),
(4, 'A', 4, 'Normal'),
(4, 'A', 5, 'VIP'),
(5, 'A', 1, 'VIP'),
(5, 'A', 2, 'VIP'),
(5, 'A', 3, 'VIP'),
(5, 'A', 4, 'VIP'),
(5, 'A', 5, 'VIP'),
(6, 'A', 1, 'Normal'),
(6, 'A', 2, 'Normal'),
(6, 'A', 3, 'Normal'),
(6, 'A', 4, 'PCD'),
(6, 'A', 5, 'PCD');

-- --------------------------------------------------------

--
-- Estrutura para tabela `cancelamento`
--

CREATE TABLE `cancelamento` (
  `id_cancelamento` int(11) NOT NULL,
  `data_hora_cancelamento` datetime NOT NULL,
  `motivo` varchar(150) NOT NULL,
  `valor_reembolsado` decimal(10,2) NOT NULL CHECK (`valor_reembolsado` >= 0),
  `id_ingresso` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Despejando dados para a tabela `cancelamento`
--

INSERT INTO `cancelamento` (`id_cancelamento`, `data_hora_cancelamento`, `motivo`, `valor_reembolsado`, `id_ingresso`) VALUES
(1, '2026-11-19 20:00:00', 'Cliente desistiu da sessão por motivos de força maior.', 30.00, 1),
(2, '2026-11-19 21:00:00', 'Erro na compra do horário pelo site.', 15.00, 2);

-- --------------------------------------------------------

--
-- Estrutura para tabela `categoria_desconto`
--

CREATE TABLE `categoria_desconto` (
  `id_categoria` int(11) NOT NULL,
  `descricao` varchar(50) NOT NULL,
  `percentual_desconto` decimal(5,2) NOT NULL CHECK (`percentual_desconto` >= 0 and `percentual_desconto` <= 100)
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Despejando dados para a tabela `categoria_desconto`
--

INSERT INTO `categoria_desconto` (`id_categoria`, `descricao`, `percentual_desconto`) VALUES
(1, 'Inteira', 0.00),
(2, 'Meia-Entrada (Estudante/PCD)', 50.00),
(3, 'Professor da Rede Pública', 50.00),
(4, 'Cortesia / Promocional', 100.00);

-- --------------------------------------------------------

--
-- Estrutura para tabela `cliente`
--

CREATE TABLE `cliente` (
  `id_cliente` int(11) NOT NULL,
  `nome` varchar(100) NOT NULL,
  `cpf` varchar(14) NOT NULL,
  `email` varchar(100) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Despejando dados para a tabela `cliente`
--

INSERT INTO `cliente` (`id_cliente`, `nome`, `cpf`, `email`) VALUES
(1, 'Carlos Silva', '111.222.333-44', 'carlos@email.com'),
(2, 'Ana Souza', '222.333.444-55', 'ana@email.com'),
(3, 'Marcos Oliveira', '333.444.555-66', 'marcos@email.com'),
(4, 'Beatriz Lima', '444.555.666-77', 'bia@email.com'),
(5, 'Lucas Mendes', '555.666.777-88', 'lucas@email.com'),
(6, 'Juliana Costa', '666.777.888-99', 'juliana@email.com'),
(7, 'Rafael Rocha', '777.888.999-00', 'rafael@email.com'),
(8, 'Mariana Dias', '888.999.000-11', 'mariana@email.com'),
(9, 'Gabriel Martins', '999.000.111-22', 'gabriel@email.com'),
(10, 'Fernanda Souza', '123.456.789-00', 'fernanda.semcompras@email.com');

-- --------------------------------------------------------

--
-- Estrutura para tabela `filme`
--

CREATE TABLE `filme` (
  `id_filme` int(11) NOT NULL,
  `titulo` varchar(100) NOT NULL,
  `genero` varchar(50) NOT NULL,
  `duracao_min` int(11) NOT NULL CHECK (`duracao_min` > 0),
  `classificacao_etaria` varchar(10) NOT NULL
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Despejando dados para a tabela `filme`
--

INSERT INTO `filme` (`id_filme`, `titulo`, `genero`, `duracao_min`, `classificacao_etaria`) VALUES
(1, 'Duna: Parte 2', 'Ficção Científica', 166, '14 anos'),
(2, 'O Menino e a Garça', 'Animação', 124, '10 anos'),
(3, 'Pobres Criaturas', 'Comédia Dramática', 141, '18 anos'),
(4, 'Oppenheimer', 'Biografia', 180, '16 anos'),
(5, 'Batman: O Cavaleiro das Trevas', 'Ação', 152, '12 anos'),
(6, 'Interestelar', 'Ficção Científica', 169, '10 anos'),
(7, 'Homem-Aranha: Através do Aranhaverso', 'Animação', 140, 'Livre'),
(8, 'Parasita', 'Suspense', 132, '16 anos'),
(9, 'A Substância', 'Terror', 141, '18 anos'),
(10, 'Deadpool & Wolverine', 'Ação', 128, '16 anos');

-- --------------------------------------------------------

--
-- Estrutura para tabela `forma_pagamento`
--

CREATE TABLE `forma_pagamento` (
  `id_pagamento` int(11) NOT NULL,
  `descricao` varchar(40) NOT NULL
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Despejando dados para a tabela `forma_pagamento`
--

INSERT INTO `forma_pagamento` (`id_pagamento`, `descricao`) VALUES
(1, 'Cartão de Crédito'),
(2, 'Cartão de Débito'),
(3, 'Pix'),
(4, 'Dinheiro');

-- --------------------------------------------------------

--
-- Estrutura para tabela `ingresso`
--

CREATE TABLE `ingresso` (
  `id_ingresso` int(11) NOT NULL,
  `preco_praticado` decimal(10,2) NOT NULL CHECK (`preco_praticado` >= 0),
  `canal_venda` varchar(20) NOT NULL,
  `data_hora_venda` datetime NOT NULL,
  `id_sessao` int(11) NOT NULL,
  `sala_assento` int(11) NOT NULL,
  `fileira_assento` char(2) NOT NULL,
  `numero_assento` int(11) NOT NULL,
  `id_cliente` int(11) NOT NULL,
  `id_categoria` int(11) NOT NULL,
  `id_pagamento` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Despejando dados para a tabela `ingresso`
--

INSERT INTO `ingresso` (`id_ingresso`, `preco_praticado`, `canal_venda`, `data_hora_venda`, `id_sessao`, `sala_assento`, `fileira_assento`, `numero_assento`, `id_cliente`, `id_categoria`, `id_pagamento`) VALUES
(1, 30.00, 'Site', '2026-11-18 10:00:00', 1, 1, 'A', 1, 1, 1, 3),
(2, 15.00, 'Bilheteria', '2026-11-18 11:30:00', 1, 1, 'A', 2, 2, 2, 4),
(3, 30.00, 'Site', '2026-11-18 12:00:00', 1, 1, 'A', 3, 3, 1, 1),
(4, 45.00, 'Site', '2026-11-18 13:15:00', 1, 1, 'A', 4, 4, 1, 1),
(5, 15.00, 'Bilheteria', '2026-11-18 14:20:00', 1, 1, 'A', 5, 5, 2, 2),
(6, 35.00, 'Site', '2026-11-18 15:00:00', 2, 1, 'B', 1, 6, 1, 3),
(7, 17.50, 'Site', '2026-11-18 15:05:00', 2, 1, 'B', 2, 7, 2, 3),
(8, 35.00, 'Bilheteria', '2026-11-19 09:00:00', 2, 1, 'B', 3, 8, 1, 4),
(9, 28.00, 'Site', '2026-11-19 10:10:00', 3, 2, 'A', 1, 9, 1, 3),
(10, 14.00, 'Bilheteria', '2026-11-19 11:00:00', 3, 2, 'A', 2, 1, 2, 2),
(11, 28.00, 'Site', '2026-11-19 12:30:00', 3, 2, 'A', 3, 2, 1, 1),
(12, 0.00, 'Bilheteria', '2026-11-19 13:00:00', 3, 2, 'A', 4, 3, 4, 4),
(13, 32.00, 'Site', '2026-11-19 14:00:00', 4, 3, 'A', 1, 4, 1, 3),
(14, 16.00, 'Site', '2026-11-19 14:30:00', 4, 3, 'A', 2, 5, 2, 3),
(15, 30.00, 'Bilheteria', '2026-11-19 15:00:00', 5, 4, 'A', 1, 6, 1, 4),
(16, 15.00, 'Site', '2026-11-19 16:00:00', 5, 4, 'A', 2, 7, 2, 1),
(17, 40.00, 'Site', '2026-11-19 17:00:00', 6, 5, 'A', 1, 8, 1, 1),
(18, 40.00, 'Site', '2026-11-19 17:30:00', 6, 5, 'A', 2, 9, 1, 3),
(19, 30.00, 'Bilheteria', '2026-11-19 18:00:00', 7, 6, 'A', 1, 1, 1, 4),
(20, 15.00, 'Site', '2026-11-19 18:30:00', 7, 6, 'A', 2, 2, 2, 3);

-- --------------------------------------------------------

--
-- Estrutura para tabela `sala`
--

CREATE TABLE `sala` (
  `numero_sala` int(11) NOT NULL,
  `capacidade_total` int(11) NOT NULL CHECK (`capacidade_total` > 0),
  `tipo_tecnologia` varchar(30) NOT NULL
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Despejando dados para a tabela `sala`
--

INSERT INTO `sala` (`numero_sala`, `capacidade_total`, `tipo_tecnologia`) VALUES
(1, 50, 'IMAX'),
(2, 40, '3D'),
(3, 40, '2D Digital'),
(4, 30, '2D Digital'),
(5, 30, 'VIP'),
(6, 25, 'Macro XE');

-- --------------------------------------------------------

--
-- Estrutura para tabela `sessao`
--

CREATE TABLE `sessao` (
  `id_sessao` int(11) NOT NULL,
  `data_hora` datetime NOT NULL,
  `idioma_audio` varchar(20) NOT NULL,
  `preco_base` decimal(10,2) NOT NULL CHECK (`preco_base` >= 0),
  `id_filme` int(11) NOT NULL,
  `numero_sala` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Despejando dados para a tabela `sessao`
--

INSERT INTO `sessao` (`id_sessao`, `data_hora`, `idioma_audio`, `preco_base`, `id_filme`, `numero_sala`) VALUES
(1, '2026-11-20 14:00:00', 'Dublado', 30.00, 1, 1),
(2, '2026-11-20 17:30:00', 'Legendado', 35.00, 1, 1),
(3, '2026-11-20 19:00:00', 'Dublado', 28.00, 2, 2),
(4, '2026-11-20 21:30:00', 'Legendado', 32.00, 3, 3),
(5, '2026-11-21 15:00:00', 'Dublado', 30.00, 4, 4),
(6, '2026-11-21 18:00:00', 'Legendado', 40.00, 5, 5),
(7, '2026-11-21 20:30:00', 'Dublado', 30.00, 6, 6),
(8, '2026-11-22 14:30:00', 'Dublado', 25.00, 7, 2),
(9, '2026-11-22 17:00:00', 'Legendado', 30.00, 8, 3),
(10, '2026-11-25 22:00:00', 'Legendado', 35.00, 9, 1);

-- --------------------------------------------------------

--
-- Estrutura para tabela `telefone_cliente`
--

CREATE TABLE `telefone_cliente` (
  `id_cliente` int(11) NOT NULL,
  `telefone` varchar(20) NOT NULL
) ENGINE=InnoDB DEFAULT CHARACTER SET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Despejando dados para a tabela `telefone_cliente`
--

INSERT INTO `telefone_cliente` (`id_cliente`, `telefone`) VALUES
(1, '(19) 3422-1111'),
(1, '(19) 99111-2222'),
(2, '(19) 98222-3333'),
(3, '(19) 97333-4444'),
(4, '(19) 96444-5555'),
(5, '(19) 95555-6666'),
(6, '(19) 94666-7777'),
(7, '(19) 93777-8888'),
(8, '(19) 92888-9999'),
(9, '(19) 91999-0000'),
(10, '(19) 90000-1111');

--
-- Índices para tabelas despejadas
--

--
-- Índices de tabela `assento`
--
ALTER TABLE `assento`
  ADD PRIMARY KEY (`numero_sala`,`fileira`,`numero`);

--
-- Índices de tabela `cancelamento`
--
ALTER TABLE `cancelamento`
  ADD PRIMARY KEY (`id_cancelamento`),
  ADD UNIQUE KEY `id_ingresso` (`id_ingresso`);

--
-- Índices de tabela `categoria_desconto`
--
ALTER TABLE `categoria_desconto`
  ADD PRIMARY KEY (`id_categoria`);

--
-- Índices de tabela `cliente`
--
ALTER TABLE `cliente`
  ADD PRIMARY KEY (`id_cliente`),
  ADD UNIQUE KEY `cpf` (`cpf`);

--
-- Índices de tabela `filme`
--
ALTER TABLE `filme`
  ADD PRIMARY KEY (`id_filme`);

--
-- Índices de tabela `forma_pagamento`
--
ALTER TABLE `forma_pagamento`
  ADD PRIMARY KEY (`id_pagamento`);

--
-- Índices de tabela `ingresso`
--
ALTER TABLE `ingresso`
  ADD PRIMARY KEY (`id_ingresso`),
  ADD UNIQUE KEY `UQ_SESSAO_ASSENTO` (`id_sessao`,`sala_assento`,`fileira_assento`,`numero_assento`),
  ADD KEY `FK_ING_ASSENTO` (`sala_assento`,`fileira_assento`,`numero_assento`),
  ADD KEY `FK_ING_CLIENTE` (`id_cliente`),
  ADD KEY `FK_ING_CATEGORIA` (`id_categoria`),
  ADD KEY `FK_ING_PAGAMENTO` (`id_pagamento`);

--
-- Índices de tabela `sala`
--
ALTER TABLE `sala`
  ADD PRIMARY KEY (`numero_sala`);

--
-- Índices de tabela `sessao`
--
ALTER TABLE `sessao`
  ADD PRIMARY KEY (`id_sessao`),
  ADD KEY `FK_SESSAO_FILME` (`id_filme`),
  ADD KEY `FK_SESSAO_SALA` (`numero_sala`);

--
-- Índices de tabela `telefone_cliente`
--
ALTER TABLE `telefone_cliente`
  ADD PRIMARY KEY (`id_cliente`,`telefone`);

--
-- AUTO_INCREMENT para tabelas despejadas
--

--
-- AUTO_INCREMENT de tabela `cancelamento`
--
ALTER TABLE `cancelamento`
  MODIFY `id_cancelamento` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT de tabela `categoria_desconto`
--
ALTER TABLE `categoria_desconto`
  MODIFY `id_categoria` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT de tabela `cliente`
--
ALTER TABLE `cliente`
  MODIFY `id_cliente` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT de tabela `filme`
--
ALTER TABLE `filme`
  MODIFY `id_filme` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT de tabela `forma_pagamento`
--
ALTER TABLE `forma_pagamento`
  MODIFY `id_pagamento` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT de tabela `ingresso`
--
ALTER TABLE `ingresso`
  MODIFY `id_ingresso` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=21;

--
-- AUTO_INCREMENT de tabela `sessao`
--
ALTER TABLE `sessao`
  MODIFY `id_sessao` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- Restrições para tabelas despejadas
--

--
-- Restrições para tabelas `assento`
--
ALTER TABLE `assento`
  ADD CONSTRAINT `FK_ASSENTO_SALA` FOREIGN KEY (`numero_sala`) REFERENCES `sala` (`numero_sala`) ON DELETE CASCADE;

--
-- Restrições para tabelas `cancelamento`
--
ALTER TABLE `cancelamento`
  ADD CONSTRAINT `FK_CANC_INGRESSO` FOREIGN KEY (`id_ingresso`) REFERENCES `ingresso` (`id_ingresso`);

--
-- Restrições para tabelas `ingresso`
--
ALTER TABLE `ingresso`
  ADD CONSTRAINT `FK_ING_ASSENTO` FOREIGN KEY (`sala_assento`,`fileira_assento`,`numero_assento`) REFERENCES `assento` (`numero_sala`, `fileira`, `numero`),
  ADD CONSTRAINT `FK_ING_CATEGORIA` FOREIGN KEY (`id_categoria`) REFERENCES `categoria_desconto` (`id_categoria`),
  ADD CONSTRAINT `FK_ING_CLIENTE` FOREIGN KEY (`id_cliente`) REFERENCES `cliente` (`id_cliente`),
  ADD CONSTRAINT `FK_ING_PAGAMENTO` FOREIGN KEY (`id_pagamento`) REFERENCES `forma_pagamento` (`id_pagamento`),
  ADD CONSTRAINT `FK_ING_SESSAO` FOREIGN KEY (`id_sessao`) REFERENCES `sessao` (`id_sessao`);

--
-- Restrições para tabelas `sessao`
--
ALTER TABLE `sessao`
  ADD CONSTRAINT `FK_SESSAO_FILME` FOREIGN KEY (`id_filme`) REFERENCES `filme` (`id_filme`),
  ADD CONSTRAINT `FK_SESSAO_SALA` FOREIGN KEY (`numero_sala`) REFERENCES `sala` (`numero_sala`);

--
-- Restrições para tabelas `telefone_cliente`
--
ALTER TABLE `telefone_cliente`
  ADD CONSTRAINT `FK_TEL_CLIENTE` FOREIGN KEY (`id_cliente`) REFERENCES `cliente` (`id_cliente`) ON DELETE CASCADE;
