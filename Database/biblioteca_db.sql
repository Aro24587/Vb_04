-- Script de Criação da Base de Dados: Biblioteca Escolar
-- Sistema de Gestão de Biblioteca Escolar
-- XAMPP MySQL Database Script

-- Criar base de dados
DROP DATABASE IF EXISTS biblioteca_db;
CREATE DATABASE biblioteca_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE biblioteca_db;

-- Tabela de Utilizadores
CREATE TABLE utilizadores (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    email VARCHAR(100) NOT NULL UNIQUE,
    telefone VARCHAR(20),
    tipo_utilizador ENUM('Aluno', 'Professor', 'Funcionario') NOT NULL DEFAULT 'Aluno',
    numero_identificacao VARCHAR(50) NOT NULL UNIQUE,
    data_registo DATETIME DEFAULT CURRENT_TIMESTAMP,
    ativo BOOLEAN DEFAULT TRUE,
    INDEX idx_nome (nome),
    INDEX idx_email (email),
    INDEX idx_numero (numero_identificacao)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Tabela de Livros
CREATE TABLE livros (
    id INT AUTO_INCREMENT PRIMARY KEY,
    titulo VARCHAR(200) NOT NULL,
    autor VARCHAR(150) NOT NULL,
    isbn VARCHAR(20) UNIQUE,
    editora VARCHAR(100),
    ano_publicacao INT,
    categoria VARCHAR(50),
    quantidade_total INT NOT NULL DEFAULT 1,
    quantidade_disponivel INT NOT NULL DEFAULT 1,
    localizacao VARCHAR(50),
    estado ENUM('Disponivel', 'Emprestado', 'Manutencao', 'Indisponivel') NOT NULL DEFAULT 'Disponivel',
    data_aquisicao DATE,
    observacoes TEXT,
    INDEX idx_titulo (titulo),
    INDEX idx_autor (autor),
    INDEX idx_isbn (isbn),
    INDEX idx_estado (estado),
    INDEX idx_categoria (categoria)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Tabela de Empréstimos
CREATE TABLE emprestimos (
    id INT AUTO_INCREMENT PRIMARY KEY,
    utilizador_id INT NOT NULL,
    livro_id INT NOT NULL,
    data_emprestimo DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    data_devolucao_prevista DATE NOT NULL,
    data_devolucao_efetiva DATETIME NULL,
    estado ENUM('Ativo', 'Devolvido', 'Atrasado') NOT NULL DEFAULT 'Ativo',
    observacoes TEXT,
    FOREIGN KEY (utilizador_id) REFERENCES utilizadores(id) ON DELETE RESTRICT ON UPDATE CASCADE,
    FOREIGN KEY (livro_id) REFERENCES livros(id) ON DELETE RESTRICT ON UPDATE CASCADE,
    INDEX idx_utilizador (utilizador_id),
    INDEX idx_livro (livro_id),
    INDEX idx_estado (estado),
    INDEX idx_data_emprestimo (data_emprestimo),
    INDEX idx_data_devolucao_prevista (data_devolucao_prevista)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Inserir dados de exemplo

-- Utilizadores de exemplo
INSERT INTO utilizadores (nome, email, telefone, tipo_utilizador, numero_identificacao) VALUES
('João Silva', 'joao.silva@escola.pt', '912345678', 'Aluno', 'A20230001'),
('Maria Santos', 'maria.santos@escola.pt', '913456789', 'Aluno', 'A20230002'),
('Pedro Costa', 'pedro.costa@escola.pt', '914567890', 'Professor', 'P20230001'),
('Ana Rodrigues', 'ana.rodrigues@escola.pt', '915678901', 'Aluno', 'A20230003'),
('Carlos Ferreira', 'carlos.ferreira@escola.pt', '916789012', 'Funcionario', 'F20230001');

-- Livros de exemplo
INSERT INTO livros (titulo, autor, isbn, editora, ano_publicacao, categoria, quantidade_total, quantidade_disponivel, localizacao, estado) VALUES
('Os Lusíadas', 'Luís de Camões', '978-9722345678', 'Porto Editora', 2020, 'Literatura Portuguesa', 3, 3, 'Estante A1', 'Disponivel'),
('O Principezinho', 'Antoine de Saint-Exupéry', '978-9722345679', 'Presença', 2019, 'Literatura Infantil', 5, 4, 'Estante B2', 'Disponivel'),
('1984', 'George Orwell', '978-9722345680', 'Antígona', 2018, 'Ficção', 2, 2, 'Estante C3', 'Disponivel'),
('O Senhor dos Anéis', 'J.R.R. Tolkien', '978-9722345681', 'Europa-América', 2021, 'Fantasia', 4, 3, 'Estante D1', 'Disponivel'),
('Harry Potter e a Pedra Filosofal', 'J.K. Rowling', '978-9722345682', 'Presença', 2020, 'Fantasia', 6, 5, 'Estante D2', 'Disponivel'),
('A Menina do Mar', 'Sophia de Mello Breyner Andresen', '978-9722345683', 'Porto Editora', 2019, 'Literatura Infantil', 4, 4, 'Estante B1', 'Disponivel'),
('Matemática 10º Ano', 'Vários Autores', '978-9722345684', 'Areal Editores', 2022, 'Manual Escolar', 10, 8, 'Estante E1', 'Disponivel'),
('História de Portugal', 'José Mattoso', '978-9722345685', 'Círculo de Leitores', 2020, 'História', 3, 3, 'Estante F1', 'Disponivel');

-- Empréstimos de exemplo (1 ativo)
INSERT INTO emprestimos (utilizador_id, livro_id, data_emprestimo, data_devolucao_prevista, estado) VALUES
(1, 2, NOW(), DATE_ADD(CURDATE(), INTERVAL 14 DAY), 'Ativo'),
(2, 4, NOW(), DATE_ADD(CURDATE(), INTERVAL 14 DAY), 'Ativo');

-- Atualizar quantidade disponível dos livros emprestados
UPDATE livros SET quantidade_disponivel = quantidade_disponivel - 1 WHERE id IN (2, 4);
UPDATE livros SET estado = 'Emprestado' WHERE id IN (2, 4) AND quantidade_disponivel = 0;

-- Views úteis

-- View para listar empréstimos ativos com informações completas
CREATE VIEW vw_emprestimos_ativos AS
SELECT 
    e.id AS emprestimo_id,
    e.data_emprestimo,
    e.data_devolucao_prevista,
    e.estado,
    u.id AS utilizador_id,
    u.nome AS utilizador_nome,
    u.numero_identificacao,
    u.tipo_utilizador,
    l.id AS livro_id,
    l.titulo AS livro_titulo,
    l.autor AS livro_autor,
    l.isbn,
    DATEDIFF(e.data_devolucao_prevista, CURDATE()) AS dias_restantes
FROM emprestimos e
INNER JOIN utilizadores u ON e.utilizador_id = u.id
INNER JOIN livros l ON e.livro_id = l.id
WHERE e.estado = 'Ativo'
ORDER BY e.data_devolucao_prevista;

-- View para estatísticas de livros
CREATE VIEW vw_estatisticas_livros AS
SELECT 
    categoria,
    COUNT(*) AS total_livros,
    SUM(quantidade_total) AS total_exemplares,
    SUM(quantidade_disponivel) AS total_disponiveis,
    SUM(quantidade_total - quantidade_disponivel) AS total_emprestados
FROM livros
GROUP BY categoria;

-- Stored Procedures

-- Procedure para registrar empréstimo
DELIMITER //
CREATE PROCEDURE sp_registrar_emprestimo(
    IN p_utilizador_id INT,
    IN p_livro_id INT,
    IN p_dias_emprestimo INT,
    OUT p_emprestimo_id INT,
    OUT p_mensagem VARCHAR(255)
)
BEGIN
    DECLARE v_quantidade_disponivel INT;
    DECLARE v_utilizador_ativo BOOLEAN;
    
    -- Verificar se utilizador está ativo
    SELECT ativo INTO v_utilizador_ativo FROM utilizadores WHERE id = p_utilizador_id;
    
    IF v_utilizador_ativo = FALSE THEN
        SET p_mensagem = 'Utilizador não está ativo';
        SET p_emprestimo_id = 0;
    ELSE
        -- Verificar disponibilidade do livro
        SELECT quantidade_disponivel INTO v_quantidade_disponivel FROM livros WHERE id = p_livro_id;
        
        IF v_quantidade_disponivel > 0 THEN
            -- Registrar empréstimo
            INSERT INTO emprestimos (utilizador_id, livro_id, data_emprestimo, data_devolucao_prevista, estado)
            VALUES (p_utilizador_id, p_livro_id, NOW(), DATE_ADD(CURDATE(), INTERVAL p_dias_emprestimo DAY), 'Ativo');
            
            SET p_emprestimo_id = LAST_INSERT_ID();
            
            -- Atualizar quantidade disponível
            UPDATE livros 
            SET quantidade_disponivel = quantidade_disponivel - 1,
                estado = CASE WHEN quantidade_disponivel - 1 = 0 THEN 'Emprestado' ELSE estado END
            WHERE id = p_livro_id;
            
            SET p_mensagem = 'Empréstimo registrado com sucesso';
        ELSE
            SET p_mensagem = 'Livro não disponível';
            SET p_emprestimo_id = 0;
        END IF;
    END IF;
END //
DELIMITER ;

-- Procedure para registrar devolução
DELIMITER //
CREATE PROCEDURE sp_registrar_devolucao(
    IN p_emprestimo_id INT,
    OUT p_mensagem VARCHAR(255)
)
BEGIN
    DECLARE v_livro_id INT;
    DECLARE v_estado VARCHAR(20);
    
    -- Obter informações do empréstimo
    SELECT livro_id, estado INTO v_livro_id, v_estado FROM emprestimos WHERE id = p_emprestimo_id;
    
    IF v_estado = 'Ativo' OR v_estado = 'Atrasado' THEN
        -- Atualizar empréstimo
        UPDATE emprestimos 
        SET data_devolucao_efetiva = NOW(), 
            estado = 'Devolvido'
        WHERE id = p_emprestimo_id;
        
        -- Atualizar disponibilidade do livro
        UPDATE livros 
        SET quantidade_disponivel = quantidade_disponivel + 1,
            estado = 'Disponivel'
        WHERE id = v_livro_id;
        
        SET p_mensagem = 'Devolução registrada com sucesso';
    ELSE
        SET p_mensagem = 'Empréstimo já foi devolvido';
    END IF;
END //
DELIMITER ;

-- Trigger para atualizar estado de empréstimos atrasados
DELIMITER //
CREATE EVENT IF NOT EXISTS atualizar_emprestimos_atrasados
ON SCHEDULE EVERY 1 DAY
DO
BEGIN
    UPDATE emprestimos 
    SET estado = 'Atrasado'
    WHERE estado = 'Ativo' 
    AND data_devolucao_prevista < CURDATE();
END //
DELIMITER ;

-- Habilitar event scheduler
SET GLOBAL event_scheduler = ON;

-- Mensagem de confirmação
SELECT 'Base de dados biblioteca_db criada com sucesso!' AS mensagem;
