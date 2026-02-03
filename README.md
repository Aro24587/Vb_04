# Sistema de Gestão de Biblioteca Escolar

Sistema completo de gestão de biblioteca escolar desenvolvido em VB.NET com Windows Forms e MySQL (XAMPP).

## 📋 Características

### Funcionalidades Principais

1. **Gestão de Utilizadores**
   - Cadastro completo (Alunos, Professores, Funcionários)
   - Pesquisa por nome, email ou número de identificação
   - Controle de status (ativo/inativo)
   - Validação de emails e números únicos

2. **Gestão de Livros**
   - Cadastro completo com todos os dados do livro
   - Controle de quantidade total e disponível
   - Pesquisa por título, autor, ISBN ou categoria
   - Controle de estado (Disponível, Emprestado, Manutenção, Indisponível)
   - Data de aquisição e localização física

3. **Gestão de Empréstimos**
   - Registro de novos empréstimos
   - Controle de devolução
   - Visualização de empréstimos ativos e histórico completo
   - Cálculo automático de dias restantes
   - Identificação visual de empréstimos atrasados (cor vermelha)
   - Alerta para devoluções próximas (cor amarela)
   - Atualização automática de estados atrasados

### Recursos Técnicos

- **Arquitetura em Camadas**: Separação entre UI, DAL (Data Access Layer) e Models
- **Base de Dados MySQL**: Com procedures, views e triggers
- **Validações Completas**: Em todos os formulários
- **Transações**: Para garantir integridade dos dados
- **Interface Moderna**: Com cores e layout intuitivo

## 🚀 Instalação e Configuração

### Pré-requisitos

1. **Visual Studio 2019 ou superior** com suporte para VB.NET
2. **XAMPP** (para MySQL)
3. **.NET Framework 4.7.2** ou superior

### Passo 1: Configurar o MySQL (XAMPP)

1. Instale e inicie o **XAMPP**
2. Inicie o serviço **MySQL** pelo painel de controle do XAMPP
3. Acesse o **phpMyAdmin** (http://localhost/phpmyadmin)
4. Execute o script SQL localizado em `Database/biblioteca_db.sql`
   - Isso criará a base de dados `biblioteca_db` com todas as tabelas, dados de exemplo e procedures

### Passo 2: Configurar a Connection String

1. Abra o arquivo `BibliotecaEscolar/App.config`
2. Ajuste a connection string conforme sua instalação do MySQL:

```xml
<add name="BibliotecaDB" 
     connectionString="Server=localhost;Port=3306;Database=biblioteca_db;Uid=root;Pwd=;CharSet=utf8mb4;SslMode=none;" 
     providerName="MySql.Data.MySqlClient" />
```

**Parâmetros importantes:**
- `Server`: normalmente `localhost` ou `127.0.0.1`
- `Port`: porta padrão do MySQL é `3306`
- `Database`: `biblioteca_db` (criada pelo script SQL)
- `Uid`: usuário do MySQL (padrão XAMPP: `root`)
- `Pwd`: senha do MySQL (padrão XAMPP: vazio)

### Passo 3: Instalar o NuGet Package MySql.Data

No Visual Studio:
1. Abra o **Package Manager Console** (Tools > NuGet Package Manager > Package Manager Console)
2. Execute o comando:
```
Install-Package MySql.Data -Version 8.0.33
```

Ou use a interface gráfica:
1. Clique com o botão direito no projeto
2. Selecione **Manage NuGet Packages**
3. Procure por `MySql.Data` e instale a versão 8.0.33

### Passo 4: Compilar e Executar

1. Abra a solução `BibliotecaEscolar.sln` no Visual Studio
2. Compile o projeto (Build > Build Solution) ou pressione `Ctrl+Shift+B`
3. Execute o projeto (Debug > Start Debugging) ou pressione `F5`

## 📊 Estrutura da Base de Dados

### Tabelas Principais

1. **utilizadores**
   - Armazena informações de alunos, professores e funcionários
   - Campos: id, nome, email, telefone, tipo_utilizador, numero_identificacao, data_registo, ativo

2. **livros**
   - Catálogo completo de livros da biblioteca
   - Campos: id, titulo, autor, isbn, editora, ano_publicacao, categoria, quantidade_total, quantidade_disponivel, localizacao, estado, data_aquisicao, observacoes

3. **emprestimos**
   - Histórico de todos os empréstimos
   - Campos: id, utilizador_id, livro_id, data_emprestimo, data_devolucao_prevista, data_devolucao_efetiva, estado, observacoes

### Stored Procedures

- `sp_registrar_emprestimo`: Registra um novo empréstimo com validações
- `sp_registrar_devolucao`: Registra a devolução de um livro

### Views

- `vw_emprestimos_ativos`: Listagem de empréstimos ativos com joins
- `vw_estatisticas_livros`: Estatísticas por categoria

### Eventos Automáticos

- Atualização automática de empréstimos atrasados (executa diariamente)

## 🎯 Como Usar o Sistema

### Menu Principal

Ao iniciar o sistema, você verá o **Menu Principal** com:
- Estatísticas gerais (utilizadores, livros, empréstimos ativos)
- Botões para acessar cada módulo
- Botão para sair do sistema

### Gestão de Utilizadores

1. Clique em **Utilizadores** no menu principal
2. Para adicionar: Clique em **Novo**, preencha os dados e clique em **Gravar**
3. Para editar: Selecione um utilizador na lista, altere os dados e clique em **Gravar**
4. Para excluir: Selecione um utilizador e clique em **Excluir**
5. Para pesquisar: Digite no campo de pesquisa (busca por nome, email ou número)

### Gestão de Livros

1. Clique em **Livros** no menu principal
2. Operações semelhantes aos utilizadores
3. Campos importantes:
   - Quantidade Total: total de exemplares do livro
   - Quantidade Disponível: exemplares disponíveis para empréstimo
   - Estado: será atualizado automaticamente ao emprestar/devolver

### Gestão de Empréstimos

1. Clique em **Empréstimos** no menu principal

**Para registrar um novo empréstimo:**
1. Selecione o **Utilizador**
2. Selecione o **Livro** (apenas livros disponíveis aparecem)
3. Defina os **Dias de Empréstimo** (padrão: 14 dias)
4. Clique em **Registrar Empréstimo**

**Para registrar uma devolução:**
1. Selecione o empréstimo na lista
2. Clique em **Registrar Devolução**
3. Confirme a operação

**Recursos visuais:**
- Linhas vermelhas: empréstimos atrasados
- Linhas amarelas: devolução em 3 dias ou menos
- Checkbox "Apenas empréstimos ativos": filtra a visualização

## 🛠️ Estrutura do Projeto

```
BibliotecaEscolar/
├── Database/
│   └── biblioteca_db.sql          # Script de criação da base de dados
├── BibliotecaEscolar/
│   ├── Models/                    # Classes de modelo
│   │   ├── Utilizador.vb
│   │   ├── Livro.vb
│   │   └── Emprestimo.vb
│   ├── DAL/                       # Data Access Layer
│   │   ├── UtilizadorDAL.vb
│   │   ├── LivroDAL.vb
│   │   └── EmprestimoDAL.vb
│   ├── Forms/                     # Formulários
│   │   ├── FrmMenuPrincipal.vb
│   │   ├── FrmUtilizadores.vb
│   │   ├── FrmLivros.vb
│   │   └── FrmEmprestimos.vb
│   ├── DatabaseConnection.vb      # Gerenciador de conexão
│   ├── ApplicationEvents.vb       # Eventos da aplicação
│   ├── App.config                 # Configurações (Connection String)
│   └── packages.config            # Pacotes NuGet
└── BibliotecaEscolar.sln          # Solução Visual Studio
```

## 🔧 Resolução de Problemas

### Erro: "Não foi possível conectar à base de dados"

**Soluções:**
1. Verifique se o XAMPP está em execução
2. Verifique se o serviço MySQL está ativo no XAMPP
3. Confirme que a base de dados `biblioteca_db` foi criada
4. Verifique as credenciais no arquivo `App.config`
5. Teste a conexão no phpMyAdmin

### Erro: "Could not load file or assembly MySql.Data"

**Solução:**
1. Instale o pacote NuGet MySql.Data:
   ```
   Install-Package MySql.Data -Version 8.0.33
   ```

### Erro ao executar o script SQL

**Solução:**
1. Execute o script linha por linha ou em blocos
2. Verifique se o usuário tem permissões para criar databases
3. Certifique-se de que não existe uma database `biblioteca_db` anterior

### Empréstimos não aparecem como atrasados

**Solução:**
1. Clique no botão **Atualizar** no formulário de empréstimos
2. O sistema atualiza automaticamente ao carregar

## 📝 Dados de Exemplo

O script SQL inclui dados de exemplo:
- 5 utilizadores (alunos, professores, funcionário)
- 8 livros de várias categorias
- 2 empréstimos ativos

Estes dados podem ser usados para testar o sistema.

## 🎨 Paleta de Cores

- **Utilizadores**: Azul (#3498DB)
- **Livros**: Verde (#2ECC71)
- **Empréstimos**: Laranja (#E67E22)
- **Sair/Excluir**: Vermelho (#E74C3C)
- **Fechar**: Cinza (#7F8C8D)

## 📄 Licença

Este projeto é um sistema educacional para gestão de bibliotecas escolares.

## 👨‍💻 Desenvolvimento

Sistema desenvolvido em VB.NET com Windows Forms, utilizando:
- ADO.NET para acesso a dados
- MySql.Data para conexão com MySQL
- Padrão de arquitetura em camadas (3-tier)
- Windows Forms para interface gráfica

## 🆘 Suporte

Para problemas ou dúvidas:
1. Verifique a seção de Resolução de Problemas
2. Revise as configurações do App.config
3. Confirme que o XAMPP e MySQL estão funcionando corretamente
4. Verifique os logs de erro no MySQL (se houver)

---

**Versão:** 1.0.0  
**Data:** 2024  
**Tecnologias:** VB.NET, Windows Forms, MySQL, ADO.NET, XAMPP
