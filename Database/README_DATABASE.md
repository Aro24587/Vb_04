# Instruções para Configuração da Base de Dados

## Pré-requisitos
- XAMPP instalado
- MySQL em execução no XAMPP

## Passos para Criar a Base de Dados

### Método 1: Usando phpMyAdmin (Recomendado)

1. **Inicie o XAMPP**
   - Abra o painel de controle do XAMPP
   - Clique em "Start" no serviço MySQL

2. **Acesse o phpMyAdmin**
   - Abra seu navegador
   - Acesse: http://localhost/phpmyadmin

3. **Execute o Script SQL**
   - Clique na aba "SQL" no menu superior
   - Abra o arquivo `biblioteca_db.sql` em um editor de texto
   - Copie todo o conteúdo do arquivo
   - Cole no campo de texto do phpMyAdmin
   - Clique no botão "Executar" (Go)

4. **Verificar a Criação**
   - Você deverá ver a mensagem: "Base de dados biblioteca_db criada com sucesso!"
   - No painel esquerdo, deverá aparecer a database `biblioteca_db`
   - Ao expandir, você verá 3 tabelas: `utilizadores`, `livros`, `emprestimos`

### Método 2: Usando Linha de Comando MySQL

1. **Abra o Terminal/Prompt de Comando**

2. **Navegue até o diretório do MySQL do XAMPP**
   ```bash
   cd C:\xampp\mysql\bin
   ```

3. **Execute o MySQL**
   ```bash
   mysql -u root -p
   ```
   (Pressione Enter quando pedir senha, pois o padrão do XAMPP não tem senha)

4. **Execute o Script**
   ```sql
   source C:\caminho\para\o\projeto\Database\biblioteca_db.sql
   ```

### Método 3: Importar pelo phpMyAdmin

1. **Acesse phpMyAdmin**
   - http://localhost/phpmyadmin

2. **Clique na aba "Importar"**

3. **Selecione o arquivo**
   - Clique em "Escolher arquivo"
   - Selecione o arquivo `biblioteca_db.sql`

4. **Clique em "Executar"**

## Verificação da Instalação

Para verificar se a base de dados foi criada corretamente, execute no phpMyAdmin (aba SQL):

```sql
USE biblioteca_db;
SHOW TABLES;
```

Você deve ver:
- emprestimos
- livros
- utilizadores
- vw_emprestimos_ativos (view)
- vw_estatisticas_livros (view)

## Verificar Dados de Exemplo

Execute:
```sql
SELECT COUNT(*) FROM utilizadores;  -- Deve retornar 5
SELECT COUNT(*) FROM livros;        -- Deve retornar 8
SELECT COUNT(*) FROM emprestimos;   -- Deve retornar 2
```

## Estrutura da Base de Dados

### Tabela: utilizadores
- **id**: ID único do utilizador (AUTO_INCREMENT)
- **nome**: Nome completo
- **email**: Email (UNIQUE)
- **telefone**: Número de telefone
- **tipo_utilizador**: Aluno, Professor ou Funcionario
- **numero_identificacao**: Número único de identificação (UNIQUE)
- **data_registo**: Data de registro automático
- **ativo**: Status ativo/inativo

### Tabela: livros
- **id**: ID único do livro (AUTO_INCREMENT)
- **titulo**: Título do livro
- **autor**: Nome do autor
- **isbn**: ISBN do livro (UNIQUE)
- **editora**: Nome da editora
- **ano_publicacao**: Ano de publicação
- **categoria**: Categoria do livro
- **quantidade_total**: Quantidade total de exemplares
- **quantidade_disponivel**: Quantidade disponível para empréstimo
- **localizacao**: Localização física na biblioteca
- **estado**: Disponivel, Emprestado, Manutencao, Indisponivel
- **data_aquisicao**: Data de aquisição
- **observacoes**: Observações adicionais

### Tabela: emprestimos
- **id**: ID único do empréstimo (AUTO_INCREMENT)
- **utilizador_id**: ID do utilizador (FOREIGN KEY)
- **livro_id**: ID do livro (FOREIGN KEY)
- **data_emprestimo**: Data e hora do empréstimo
- **data_devolucao_prevista**: Data prevista para devolução
- **data_devolucao_efetiva**: Data efetiva da devolução (NULL se não devolvido)
- **estado**: Ativo, Devolvido, Atrasado
- **observacoes**: Observações adicionais

## Stored Procedures

### sp_registrar_emprestimo
Registra um novo empréstimo com validações automáticas.

**Parâmetros:**
- IN p_utilizador_id: ID do utilizador
- IN p_livro_id: ID do livro
- IN p_dias_emprestimo: Número de dias do empréstimo
- OUT p_emprestimo_id: ID do empréstimo criado
- OUT p_mensagem: Mensagem de retorno

**Exemplo de uso:**
```sql
CALL sp_registrar_emprestimo(1, 1, 14, @id, @msg);
SELECT @id, @msg;
```

### sp_registrar_devolucao
Registra a devolução de um livro.

**Parâmetros:**
- IN p_emprestimo_id: ID do empréstimo
- OUT p_mensagem: Mensagem de retorno

**Exemplo de uso:**
```sql
CALL sp_registrar_devolucao(1, @msg);
SELECT @msg;
```

## Views

### vw_emprestimos_ativos
View que retorna todos os empréstimos ativos com informações completas.

**Colunas:**
- emprestimo_id, data_emprestimo, data_devolucao_prevista, estado
- utilizador_id, utilizador_nome, numero_identificacao, tipo_utilizador
- livro_id, livro_titulo, livro_autor, isbn
- dias_restantes

**Exemplo:**
```sql
SELECT * FROM vw_emprestimos_ativos;
```

### vw_estatisticas_livros
View com estatísticas de livros por categoria.

**Colunas:**
- categoria
- total_livros
- total_exemplares
- total_disponiveis
- total_emprestados

**Exemplo:**
```sql
SELECT * FROM vw_estatisticas_livros;
```

## Eventos Automáticos

### atualizar_emprestimos_atrasados
Evento que executa diariamente e atualiza o estado dos empréstimos vencidos para "Atrasado".

**Verificar status:**
```sql
SHOW EVENTS;
```

**Habilitar manualmente:**
```sql
SET GLOBAL event_scheduler = ON;
```

## Problemas Comuns

### Erro: "Database biblioteca_db already exists"
**Solução:** Delete a database existente primeiro:
```sql
DROP DATABASE IF EXISTS biblioteca_db;
```
Depois execute o script novamente.

### Erro: "Access denied for user"
**Solução:** Verifique as credenciais. No XAMPP padrão:
- Usuário: root
- Senha: (vazio)

### Erro: "Event scheduler is disabled"
**Solução:** Habilite o event scheduler:
```sql
SET GLOBAL event_scheduler = ON;
```

### Erro em Procedures ou Triggers
**Solução:** Execute o script em partes:
1. Primeiro a criação da database e tabelas
2. Depois os inserts de dados
3. Por último as procedures, views e eventos

## Dados de Teste

O script inclui automaticamente:

**5 Utilizadores:**
- João Silva (Aluno - A20230001)
- Maria Santos (Aluno - A20230002)
- Pedro Costa (Professor - P20230001)
- Ana Rodrigues (Aluno - A20230003)
- Carlos Ferreira (Funcionário - F20230001)

**8 Livros:**
- Os Lusíadas (Literatura Portuguesa)
- O Principezinho (Literatura Infantil)
- 1984 (Ficção)
- O Senhor dos Anéis (Fantasia)
- Harry Potter e a Pedra Filosofal (Fantasia)
- A Menina do Mar (Literatura Infantil)
- Matemática 10º Ano (Manual Escolar)
- História de Portugal (História)

**2 Empréstimos Ativos:**
- João Silva - O Principezinho
- Maria Santos - O Senhor dos Anéis

## Backup da Base de Dados

Para fazer backup:
```bash
mysqldump -u root -p biblioteca_db > backup_biblioteca.sql
```

Para restaurar:
```bash
mysql -u root -p biblioteca_db < backup_biblioteca.sql
```

## Suporte

Se encontrar problemas:
1. Verifique se o MySQL está em execução no XAMPP
2. Confirme que você tem permissões para criar databases
3. Verifique os logs de erro do MySQL (no XAMPP: C:\xampp\mysql\data\mysql_error.log)
4. Certifique-se de que a porta 3306 não está sendo usada por outro serviço

---

**Versão do Script:** 1.0  
**Compatível com:** MySQL 5.7+, MariaDB 10.2+  
**Character Set:** UTF-8 (utf8mb4)
