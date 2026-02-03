# Arquitetura do Sistema - Biblioteca Escolar

## Visão Geral

O Sistema de Gestão de Biblioteca Escolar foi desenvolvido seguindo o padrão de arquitetura em camadas (3-tier architecture), separando as responsabilidades em:
1. **Presentation Layer** (Camada de Apresentação) - Windows Forms
2. **Business Logic Layer / Data Access Layer** (DAL)
3. **Data Layer** - MySQL Database

## Estrutura de Camadas

### 1. Presentation Layer (UI)

Localização: `BibliotecaEscolar/Forms/`

**Formulários:**
- `FrmMenuPrincipal` - Menu principal com estatísticas
- `FrmUtilizadores` - Gestão de utilizadores (CRUD completo)
- `FrmLivros` - Gestão de livros (CRUD completo)
- `FrmEmprestimos` - Gestão de empréstimos e devoluções

**Responsabilidades:**
- Interação com o usuário
- Validação de entrada (nível UI)
- Formatação de dados para exibição
- Navegação entre formulários

**Design Pattern:** Form-based UI with Event Handlers

### 2. Data Access Layer (DAL)

Localização: `BibliotecaEscolar/DAL/`

**Classes:**
- `UtilizadorDAL` - Acesso a dados de utilizadores
- `LivroDAL` - Acesso a dados de livros
- `EmprestimoDAL` - Acesso a dados de empréstimos

**Responsabilidades:**
- Executar queries SQL
- Mapear dados entre DataReader e objetos Model
- Gerenciar transações
- Tratar exceções de banco de dados

**Padrão:** Repository Pattern (simplificado)

**Métodos Comuns:**
```vb
' CRUD básico
ObterTodos() As List(Of T)
ObterPorId(id As Integer) As T
Inserir(objeto As T) As Boolean
Atualizar(objeto As T) As Boolean
Excluir(id As Integer) As Boolean
Pesquisar(termo As String) As List(Of T)

' Métodos específicos
VerificarEmailExiste(email As String) As Boolean
RegistrarEmprestimo(utilizadorId, livroId, dias) As Boolean
RegistrarDevolucao(emprestimoId) As Boolean
```

### 3. Model Layer

Localização: `BibliotecaEscolar/Models/`

**Classes de Modelo:**
- `Utilizador` - Representa um utilizador da biblioteca
- `Livro` - Representa um livro do catálogo
- `Emprestimo` - Representa um empréstimo

**Responsabilidades:**
- Encapsular dados
- Propriedades calculadas (ex: DiasRestantes, EstaAtrasado)
- Lógica de negócio simples

**Padrão:** Plain Old Objects (POCOs / POVOs)

### 4. Database Layer

Localização: `Database/`

**Componentes:**
- Tabelas (utilizadores, livros, emprestimos)
- Views (vw_emprestimos_ativos, vw_estatisticas_livros)
- Stored Procedures (sp_registrar_emprestimo, sp_registrar_devolucao)
- Triggers e Events (atualização automática de atrasados)

## Fluxo de Dados

### Leitura (Read)
```
[UI Form]
    ↓
[DAL.ObterTodos()]
    ↓
[MySqlCommand.ExecuteReader()]
    ↓
[MySqlDataReader] → [List<Model>]
    ↓
[DataGridView.DataSource]
```

### Escrita (Create/Update)
```
[UI Form - Validação]
    ↓
[Model Object Creation]
    ↓
[DAL.Inserir/Atualizar(model)]
    ↓
[MySqlCommand.ExecuteNonQuery()]
    ↓
[Database Update]
    ↓
[UI Refresh]
```

### Operação de Empréstimo (Transação)
```
[FrmEmprestimos.btnNovoEmprestimo_Click]
    ↓
[Validação de Dados]
    ↓
[EmprestimoDAL.RegistrarEmprestimo()]
    ↓
[Transaction Begin]
    ↓
[INSERT emprestimo] + [UPDATE livro disponibilidade]
    ↓
[Transaction Commit/Rollback]
    ↓
[UI Refresh + CarregarLivrosDisponiveis]
```

## Padrões de Design Utilizados

### 1. Repository Pattern (Simplificado)
As classes DAL atuam como repositórios, encapsulando a lógica de acesso a dados.

### 2. Model-View Pattern
Separação clara entre modelo de dados (Models) e visualização (Forms).

### 3. Singleton-like Connection Management
`DatabaseConnection` gerencia a criação de conexões de forma centralizada.

### 4. Transaction Script
Operações complexas (como empréstimos) usam transações para garantir atomicidade.

### 5. Data Transfer Object (DTO)
As classes Model servem como DTOs entre camadas.

## Diagrama de Componentes

```
┌─────────────────────────────────────────────────┐
│           Presentation Layer (UI)               │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────┐ │
│  │FrmMenu      │  │FrmUtiliz.   │  │FrmLivros│ │
│  │Principal    │  │             │  │         │ │
│  └─────────────┘  └─────────────┘  └─────────┘ │
│           │              │              │        │
└───────────┼──────────────┼──────────────┼────────┘
            │              │              │
            ▼              ▼              ▼
┌─────────────────────────────────────────────────┐
│        Business / Data Access Layer (DAL)       │
│  ┌──────────────┐  ┌──────────┐  ┌───────────┐ │
│  │UtilizadorDAL │  │LivroDAL  │  │Emprestimo │ │
│  │              │  │          │  │DAL        │ │
│  └──────────────┘  └──────────┘  └───────────┘ │
│           │              │              │        │
└───────────┼──────────────┼──────────────┼────────┘
            │              │              │
            ▼              ▼              ▼
┌─────────────────────────────────────────────────┐
│         Database Connection Manager             │
│         ┌─────────────────────────┐             │
│         │  DatabaseConnection     │             │
│         │  GetConnection()        │             │
│         └─────────────────────────┘             │
│                     │                            │
└─────────────────────┼────────────────────────────┘
                      │
                      ▼
┌─────────────────────────────────────────────────┐
│             MySQL Database (XAMPP)              │
│  ┌────────────┐  ┌────────┐  ┌────────────┐    │
│  │utilizadores│  │livros  │  │emprestimos │    │
│  └────────────┘  └────────┘  └────────────┘    │
│                                                  │
│  Views: vw_emprestimos_ativos, vw_estatisticas  │
│  Procedures: sp_registrar_emprestimo/devolucao  │
└─────────────────────────────────────────────────┘
```

## Gerenciamento de Conexões

### DatabaseConnection Class

```vb
Public Class DatabaseConnection
    Private Shared connectionString As String
    
    Public Shared Function GetConnection() As MySqlConnection
        ' Retorna nova conexão
        ' Tratamento de erros
    End Function
    
    Public Shared Function TestConnection() As Boolean
        ' Testa conectividade
    End Function
End Class
```

**Estratégia:** Connection per Request
- Cada operação abre e fecha sua própria conexão
- Using statements garantem disposição adequada
- Evita problemas de concorrência

## Tratamento de Erros

### Níveis de Tratamento:

1. **UI Level:**
   - Validação de campos obrigatórios
   - Validação de formato (email, números)
   - Mensagens amigáveis ao usuário

2. **DAL Level:**
   - Try-Catch em todas as operações de banco
   - Tratamento específico de SqlException
   - Logging de erros (MessageBox)

3. **Database Level:**
   - Foreign Keys para integridade referencial
   - Triggers para regras de negócio
   - Transações para operações atômicas

### Exemplo de Tratamento:

```vb
Public Shared Function Inserir(livro As Livro) As Boolean
    Try
        Using conn As MySqlConnection = DatabaseConnection.GetConnection()
            If conn IsNot Nothing Then
                conn.Open()
                ' SQL operations
                Return True
            End If
        End Using
    Catch ex As MySqlException When ex.Number = 1062
        ' Duplicate entry
        MessageBox.Show("Registro duplicado")
    Catch ex As Exception
        ' General error
        MessageBox.Show("Erro: " & ex.Message)
    End Try
    Return False
End Function
```

## Transações

### Empréstimo de Livro

```vb
Using conn As MySqlConnection = DatabaseConnection.GetConnection()
    conn.Open()
    Using transaction = conn.BeginTransaction()
        Try
            ' 1. Insert empréstimo
            INSERT INTO emprestimos...
            
            ' 2. Update quantidade disponível do livro
            UPDATE livros SET quantidade_disponivel...
            
            ' 3. Update estado do livro se necessário
            UPDATE livros SET estado...
            
            transaction.Commit()
            Return True
        Catch ex As Exception
            transaction.Rollback()
            Throw
        End Try
    End Using
End Using
```

## Segurança

### SQL Injection Prevention
- **Uso de Parâmetros:** Todas as queries usam MySqlParameter
- **Nenhuma concatenação** de strings SQL com input do usuário

### Exemplo:
```vb
' ✅ CORRETO
cmd.Parameters.AddWithValue("@email", txtEmail.Text)

' ❌ ERRADO (nunca fazer)
sql = "SELECT * FROM users WHERE email = '" & txtEmail.Text & "'"
```

### Validação de Dados
- Email: verificação de formato e unicidade
- Números de identificação: verificação de unicidade
- ISBN: verificação de unicidade
- Datas: validação de lógica (devolução após empréstimo)

## Performance

### Otimizações Implementadas:

1. **Indexes no Database:**
   - Primary Keys (AUTO_INCREMENT)
   - Foreign Keys
   - Índices em campos de busca (nome, email, titulo, autor, isbn)

2. **DataGridView Configuration:**
   - AutoGenerateColumns = False
   - Colunas definidas manualmente
   - Binding direto a List<T>

3. **Connection Pooling:**
   - Gerenciado automaticamente pelo MySql.Data

4. **Views no Database:**
   - Queries complexas pré-compiladas
   - Reduz processamento na aplicação

## Extensibilidade

### Facilidade para Adicionar Novos Módulos:

1. **Novo Modelo:**
   - Criar classe em Models/
   - Definir propriedades

2. **Novo DAL:**
   - Criar classe em DAL/
   - Implementar métodos CRUD padrão
   - Adicionar métodos específicos

3. **Novo Formulário:**
   - Criar forms em Forms/
   - Configurar DataGridView
   - Implementar event handlers
   - Chamar métodos DAL

4. **Nova Tabela:**
   - Adicionar CREATE TABLE no SQL
   - Criar Foreign Keys se necessário
   - Adicionar Views/Procedures relacionadas

## Manutenibilidade

### Boas Práticas Implementadas:

1. **Separação de Responsabilidades:**
   - UI não conhece SQL
   - DAL não conhece controles de UI
   - Models são independentes

2. **DRY (Don't Repeat Yourself):**
   - DatabaseConnection centralizado
   - Métodos CRUD reutilizáveis
   - Validações comuns

3. **Nomes Descritivos:**
   - Métodos: ObterTodos, RegistrarEmprestimo
   - Variáveis: utilizadorSelecionado, livroSelecionado
   - Formulários: FrmMenuPrincipal, FrmUtilizadores

4. **Comentários e Documentação:**
   - README.md completo
   - ARCHITECTURE.md (este arquivo)
   - Comentários em código complexo

## Tecnologias e Ferramentas

### Stack Tecnológico:

- **Linguagem:** Visual Basic .NET
- **Framework:** .NET Framework 4.7.2
- **UI Framework:** Windows Forms
- **Database:** MySQL 8.0 (via XAMPP)
- **Data Access:** ADO.NET + MySql.Data 8.0.33
- **IDE:** Visual Studio 2019+
- **Version Control:** Git

### Dependências (NuGet):

```xml
<package id="MySql.Data" version="8.0.33" targetFramework="net472" />
```

## Limitações Conhecidas

1. **Concorrência:** Não há controle de concorrência otimista/pessimista
2. **Autenticação:** Sistema não possui autenticação de usuários
3. **Auditoria:** Não há log de operações (quem alterou o quê e quando)
4. **Relatórios:** Não há geração de relatórios em PDF/Excel
5. **Multi-tenancy:** Sistema single-tenant

## Possíveis Melhorias Futuras

1. **Autenticação e Autorização:**
   - Login de usuários
   - Perfis de acesso (Admin, Bibliotecário, Leitor)
   - Controle de permissões

2. **Auditoria:**
   - Tabela de logs
   - Registro de todas as operações
   - Histórico de alterações

3. **Relatórios:**
   - Relatório de livros mais emprestados
   - Relatório de utilizadores com mais empréstimos
   - Relatório de livros atrasados
   - Exportação para PDF/Excel

4. **Funcionalidades Adicionais:**
   - Reserva de livros
   - Renovação de empréstimos
   - Multas por atraso
   - Sistema de notificações (email/SMS)
   - Leitor de código de barras

5. **UI Melhorias:**
   - Temas personalizáveis
   - Gráficos e dashboards
   - Interface responsiva

6. **Arquitetura:**
   - Implementar padrão MVC completo
   - Adicionar camada de Business Logic separada
   - Implementar Unit of Work pattern
   - Adicionar logging framework (NLog, log4net)

## Conclusão

O sistema foi desenvolvido com foco em:
- ✅ Simplicidade e clareza de código
- ✅ Separação de responsabilidades
- ✅ Facilidade de manutenção
- ✅ Usabilidade
- ✅ Integridade de dados

A arquitetura em camadas permite fácil extensão e manutenção, enquanto mantém o código organizado e testável.

---

**Documento de Arquitetura**  
**Versão:** 1.0  
**Data:** 2024  
**Autor:** Sistema de Gestão de Biblioteca Escolar
