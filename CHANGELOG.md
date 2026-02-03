# Changelog - Sistema de Gestão de Biblioteca Escolar

Todas as mudanças notáveis neste projeto serão documentadas neste arquivo.

## [1.0.0] - 2024-02-03

### 🎉 Versão Inicial - Release Completo

#### ✨ Funcionalidades Adicionadas

**Gestão de Utilizadores:**
- Cadastro completo de utilizadores (Alunos, Professores, Funcionários)
- Sistema CRUD completo (Create, Read, Update, Delete)
- Pesquisa em tempo real por nome, email ou número de identificação
- Validação de email único
- Validação de número de identificação único
- Controle de status (ativo/inativo)
- Campos: nome, email, telefone, tipo, número de identificação
- Interface com DataGridView e formulário de edição

**Gestão de Livros:**
- Cadastro completo de livros com todos os campos relevantes
- Sistema CRUD completo
- Pesquisa em tempo real por título, autor, ISBN ou categoria
- Controle de quantidade total e disponível
- Controle automático de estado (Disponível, Emprestado, Manutenção, Indisponível)
- Validação de ISBN único
- Campos: título, autor, ISBN, editora, ano, categoria, quantidades, localização, estado, data de aquisição, observações
- Interface com DataGridView e formulário completo de edição

**Gestão de Empréstimos:**
- Registro de novos empréstimos com seleção de utilizador e livro
- Configuração de dias de empréstimo (padrão: 14 dias)
- Sistema de devolução de livros
- Visualização de empréstimos ativos e histórico completo
- Cálculo automático de dias restantes
- Identificação visual de empréstimos atrasados (linha vermelha)
- Alerta visual para devoluções próximas (linha amarela)
- Atualização automática de quantidade disponível dos livros
- Filtro para exibir apenas empréstimos ativos
- Painel de detalhes do empréstimo selecionado
- Botão de atualização manual de estados

**Menu Principal:**
- Dashboard com estatísticas principais
- Contadores de utilizadores, livros e empréstimos ativos
- Navegação por botões coloridos
- Design moderno e intuitivo

#### 🗄️ Base de Dados

**Estrutura:**
- Tabela `utilizadores` com 8 campos e índices otimizados
- Tabela `livros` com 13 campos e índices otimizados
- Tabela `emprestimos` com 8 campos e relacionamentos (Foreign Keys)
- Views:
  - `vw_emprestimos_ativos` - Lista de empréstimos ativos com JOINs
  - `vw_estatisticas_livros` - Estatísticas por categoria
- Stored Procedures:
  - `sp_registrar_emprestimo` - Registra empréstimo com validações
  - `sp_registrar_devolucao` - Registra devolução com atualizações automáticas
- Event Scheduler:
  - `atualizar_emprestimos_atrasados` - Execução diária automática

**Dados de Exemplo:**
- 5 utilizadores (mix de alunos, professores e funcionário)
- 8 livros de categorias variadas
- 2 empréstimos ativos para demonstração

#### 🏗️ Arquitetura

**Camadas Implementadas:**
- Presentation Layer (Windows Forms)
- Data Access Layer (DAL)
- Model Layer (POCOs)
- Database Layer (MySQL)

**Classes Principais:**
- `DatabaseConnection` - Gerenciador de conexões
- `UtilizadorDAL` - Acesso a dados de utilizadores
- `LivroDAL` - Acesso a dados de livros
- `EmprestimoDAL` - Acesso a dados de empréstimos
- `Utilizador`, `Livro`, `Emprestimo` - Classes de modelo

**Padrões de Design:**
- Repository Pattern (simplificado)
- Model-View Pattern
- Transaction Script para operações complexas
- Connection per Request

#### 🔒 Segurança

- Prevenção de SQL Injection (uso de parâmetros)
- Validação de entrada em todos os formulários
- Tratamento de erros em todas as operações
- Foreign Keys para integridade referencial
- Transações para operações atômicas

#### 🎨 Interface do Usuário

**Design:**
- Paleta de cores moderna e intuitiva
- Layout responsivo e organizado
- Ícones emoji para melhor UX
- Mensagens de confirmação e validação
- Indicadores visuais de status

**Cores por Módulo:**
- Utilizadores: Azul (#3498DB)
- Livros: Verde (#2ECC71)
- Empréstimos: Laranja (#E67E22)
- Ações de risco: Vermelho (#E74C3C)

#### 📝 Documentação

**Arquivos de Documentação:**
- `README.md` - Documentação completa e detalhada
- `QUICKSTART.md` - Guia rápido de início (5 minutos)
- `ARCHITECTURE.md` - Documentação técnica da arquitetura
- `Database/README_DATABASE.md` - Guia da base de dados
- `CHANGELOG.md` - Este arquivo

**Comentários no Código:**
- Documentação inline onde necessário
- Explicações de lógica complexa
- Instruções de configuração

#### 🔧 Configuração

**App.config:**
- Connection string configurada para XAMPP padrão
- Suporte para ajuste fácil de credenciais
- Provider configuration para MySql.Data

**Packages:**
- MySql.Data 8.0.33
- .NET Framework 4.7.2

#### ✅ Validações Implementadas

**Utilizadores:**
- Campo nome obrigatório
- Email obrigatório e formato válido
- Email único no sistema
- Número de identificação obrigatório e único
- Verificação antes de exclusão (Foreign Key)

**Livros:**
- Título obrigatório
- Autor obrigatório
- ISBN único (se fornecido)
- Quantidade disponível não pode exceder total
- Verificação antes de exclusão (Foreign Key)

**Empréstimos:**
- Utilizador deve estar ativo
- Livro deve estar disponível
- Dias de empréstimo deve ser maior que zero
- Data de devolução não pode ser anterior ao empréstimo
- Verificação de estado antes de permitir devolução

#### 🐛 Tratamento de Erros

- Mensagens amigáveis ao usuário
- Tratamento de erros de conexão
- Tratamento de Foreign Key violations
- Tratamento de Unique constraint violations
- Rollback automático em transações com falha

#### 📊 Funcionalidades Automáticas

- Atualização automática de quantidade disponível ao emprestar
- Atualização automática de quantidade ao devolver
- Atualização automática de estado do livro
- Cálculo automático de dias restantes
- Atualização automática de empréstimos atrasados (diária)
- Refresh automático das listas após operações

#### 🎯 Recursos Especiais

- Pesquisa em tempo real (sem necessidade de clicar em botão)
- Coloração condicional de linhas no grid
- Validação em tempo real
- Feedback visual imediato
- Contadores dinâmicos
- Seleção automática em combos
- DatePicker com checkbox para campos opcionais

#### 📦 Estrutura de Arquivos

```
BibliotecaEscolar/
├── Database/
│   ├── biblioteca_db.sql
│   └── README_DATABASE.md
├── BibliotecaEscolar/
│   ├── Models/
│   │   ├── Utilizador.vb
│   │   ├── Livro.vb
│   │   └── Emprestimo.vb
│   ├── DAL/
│   │   ├── UtilizadorDAL.vb
│   │   ├── LivroDAL.vb
│   │   └── EmprestimoDAL.vb
│   ├── Forms/
│   │   ├── FrmMenuPrincipal.*
│   │   ├── FrmUtilizadores.*
│   │   ├── FrmLivros.*
│   │   └── FrmEmprestimos.*
│   ├── My Project/
│   ├── DatabaseConnection.vb
│   ├── ApplicationEvents.vb
│   ├── App.config
│   └── packages.config
├── README.md
├── QUICKSTART.md
├── ARCHITECTURE.md
├── CHANGELOG.md
├── .gitignore
└── BibliotecaEscolar.sln
```

### 🚀 Requisitos do Sistema

**Software Necessário:**
- Visual Studio 2019 ou superior
- .NET Framework 4.7.2 ou superior
- XAMPP (MySQL 5.7+ ou MariaDB 10.2+)
- Windows 7 ou superior

**Pacotes NuGet:**
- MySql.Data 8.0.33

### 📈 Métricas do Projeto

**Linhas de Código:**
- VB.NET: ~1,500 linhas
- SQL: ~400 linhas
- XML (configs e resx): ~1,000 linhas

**Arquivos:**
- Total de arquivos: 40+
- Formulários: 4
- Classes DAL: 3
- Classes Model: 3

**Tabelas de Database:**
- 3 tabelas principais
- 2 views
- 2 stored procedures
- 1 event scheduler

### 🎓 Uso Educacional

Este projeto é ideal para:
- Aprender VB.NET e Windows Forms
- Entender arquitetura em camadas
- Praticar ADO.NET e acesso a dados
- Aprender MySQL e stored procedures
- Estudar padrões de design

### 📋 Tarefas Concluídas

- [x] Estrutura da base de dados
- [x] Script SQL com dados de exemplo
- [x] Classes de modelo
- [x] Camada de acesso a dados (DAL)
- [x] Gerenciador de conexões
- [x] Menu principal com estatísticas
- [x] Formulário de utilizadores (CRUD)
- [x] Formulário de livros (CRUD)
- [x] Formulário de empréstimos
- [x] Sistema de validações
- [x] Tratamento de erros
- [x] Transações para operações críticas
- [x] Interface visual moderna
- [x] Documentação completa
- [x] Guia rápido de início
- [x] Documentação de arquitetura
- [x] Arquivo .gitignore
- [x] Dados de exemplo

### 🔜 Melhorias Futuras Planejadas

Ver seção "Possíveis Melhorias Futuras" no arquivo ARCHITECTURE.md.

Principais sugestões:
- Sistema de autenticação
- Auditoria de operações
- Geração de relatórios
- Reserva de livros
- Sistema de notificações
- Multas por atraso
- Interface web

---

## Formato do Changelog

Este changelog segue [Keep a Changelog](https://keepachangelog.com/pt-BR/1.0.0/),
e este projeto adere ao [Semantic Versioning](https://semver.org/lang/pt-BR/).

### Tipos de Mudanças
- **Added** (Adicionado) - para novas funcionalidades
- **Changed** (Modificado) - para mudanças em funcionalidades existentes
- **Deprecated** (Obsoleto) - para funcionalidades que serão removidas
- **Removed** (Removido) - para funcionalidades removidas
- **Fixed** (Corrigido) - para correção de bugs
- **Security** (Segurança) - em caso de vulnerabilidades

---

**Versão Atual:** 1.0.0  
**Data de Release:** 2024-02-03  
**Status:** Stable Release 🎉
