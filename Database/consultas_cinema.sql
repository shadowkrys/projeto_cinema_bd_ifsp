
-- 1. Qual o mapa de ocupação de uma sessão, assento a assento?[cite: 1]
SELECT a.numero_sala, a.fileira, a.numero, a.tipo_assento, 
       IF(i.id_ingresso IS NOT NULL, 'Ocupado', 'Disponível') AS status_assento
FROM ASSENTO a
JOIN SESSAO s ON s.numero_sala = a.numero_sala
LEFT JOIN INGRESSO i ON i.id_sessao = s.id_sessao 
    AND i.sala_assento = a.numero_sala 
    AND i.fileira_assento = a.fileira 
    AND i.numero_assento = a.numero
WHERE s.id_sessao = 1;

-- 2. Qual o faturamento por filme e por sala no mês?[cite: 1]
SELECT f.titulo, s.numero_sala, SUM(i.preco_praticado) AS faturamento_total
FROM INGRESSO i
JOIN SESSAO s ON i.id_sessao = s.id_sessao
JOIN FILME f ON s.id_filme = f.id_filme
WHERE MONTH(i.data_hora_venda) = 11 AND YEAR(i.data_hora_venda) = 2026
GROUP BY f.id_filme, s.numero_sala;

-- 3. Quais sessões ficaram abaixo de 30% de ocupação?[cite: 1]
SELECT s.id_sessao, f.titulo, s.numero_sala, sa.capacidade_total,
       COUNT(i.id_ingresso) AS total_vendidos,
       (COUNT(i.id_ingresso) / sa.capacidade_total) * 100 AS taxa_ocupacao_pct
FROM SESSAO s
JOIN FILME f ON s.id_filme = f.id_filme
JOIN SALA sa ON s.numero_sala = sa.numero_sala
LEFT JOIN INGRESSO i ON s.id_sessao = i.id_sessao
GROUP BY s.id_sessao, f.titulo, s.numero_sala, sa.capacidade_total
HAVING taxa_ocupacao_pct < 30.00;

-- 4. Quais assentos são os mais vendidos de cada sala?[cite: 1]
SELECT a.numero_sala, a.fileira, a.numero, COUNT(i.id_ingresso) AS total_vendas
FROM ASSENTO a
JOIN INGRESSO i ON i.sala_assento = a.numero_sala 
    AND i.fileira_assento = a.fileira 
    AND i.numero_assento = a.numero
GROUP BY a.numero_sala, a.fileira, a.numero
ORDER BY a.numero_sala, total_vendas DESC;

-- 5. Qual o percentual de meia-entrada por filme?
SELECT f.titulo,
       COUNT(i.id_ingresso) AS total_ingressos,
       SUM(CASE WHEN cd.percentual_desconto = 50.00 THEN 1 ELSE 0 END) AS qtd_meia_entrada,
       ROUND(IFNULL((SUM(CASE WHEN cd.percentual_desconto = 50.00 THEN 1 ELSE 0 END) / NULLIF(COUNT(i.id_ingresso), 0)) * 100, 0), 2) AS percentual_meia_entrada
FROM filme f
LEFT JOIN sessao s ON f.id_filme = s.id_filme
LEFT JOIN ingresso i ON s.id_sessao = i.id_sessao
LEFT JOIN categoria_desconto cd ON i.id_categoria = cd.id_categoria
GROUP BY f.id_filme, f.titulo;


-- =============================================================================
-- PERGUNTAS PROPOSTAS PELO GRUPO (Mais 5 Perguntas)
-- =============================================================================

-- 6. Qual o cliente que realizou o maior número de compras de ingressos no período?
SELECT c.nome, c.cpf, COUNT(i.id_ingresso) AS total_ingressos_comprados
FROM CLIENTE c
JOIN INGRESSO i ON c.id_cliente = i.id_cliente
GROUP BY c.id_cliente, c.nome, c.cpf
ORDER BY total_ingressos_comprados DESC
LIMIT 1;

-- 7. Qual a categoria de desconto mais utilizada pelos clientes?
SELECT cd.descricao AS categoria_desconto, COUNT(i.id_ingresso) AS qtd_utilizada
FROM CATEGORIA_DESCONTO cd
JOIN INGRESSO i ON cd.id_categoria = i.id_categoria
GROUP BY cd.id_categoria, cd.descricao
ORDER BY qtd_utilizada DESC;

-- 8. Qual o total de valor reembolsado por motivo de cancelamento?
SELECT c.motivo, COUNT(c.id_cancelamento) AS qtd_cancelamentos, SUM(c.valor_reembolsado) AS total_reembolsado
FROM CANCELAMENTO c
GROUP BY c.motivo;

-- 9. Quais filmes tiveram faturamento total superior a R$ 50,00?
SELECT f.titulo, SUM(i.preco_praticado) AS faturamento
FROM FILME f
JOIN SESSAO s ON f.id_filme = s.id_filme
JOIN INGRESSO i ON s.id_sessao = i.id_sessao
GROUP BY f.id_filme, f.titulo
HAVING faturamento > 50.00;

-- 10. Qual a média de preço praticado dos ingressos por gênero de filme?
SELECT f.genero, AVG(i.preco_praticado) AS media_preco
FROM FILME f
JOIN SESSAO s ON f.id_filme = s.id_filme
JOIN INGRESSO i ON s.id_sessao = i.id_sessao
GROUP BY f.genero;