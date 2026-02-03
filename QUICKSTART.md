# 🚀 Guia Rápido de Início - Sistema de Biblioteca Escolar

## ⚡ Instalação Rápida (5 minutos)

### Passo 1: Instalar o XAMPP
1. Baixe o XAMPP em https://www.apachefriends.org/
2. Instale o XAMPP (aceite as configurações padrão)
3. **Inicie o MySQL** no painel de controle do XAMPP

### Passo 2: Criar a Base de Dados
1. Abra seu navegador e acesse: **http://localhost/phpmyadmin**
2. Clique na aba **"SQL"** no topo
3. Abra o arquivo `Database/biblioteca_db.sql` em um editor de texto
4. **Copie todo o conteúdo** do arquivo
5. **Cole** no campo de texto do phpMyAdmin
6. Clique em **"Executar"** (ou "Go")
7. ✅ Você verá a mensagem: "Base de dados biblioteca_db criada com sucesso!"

### Passo 3: Configurar o Projeto
1. Abra o Visual Studio
2. Abra o arquivo `BibliotecaEscolar.sln`
3. Abra o **Package Manager Console** (Tools > NuGet Package Manager > Package Manager Console)
4. Execute:
   ```
   Install-Package MySql.Data -Version 8.0.33
   ```

### Passo 4: Executar
1. Pressione **F5** ou clique em "Start"
2. 🎉 O sistema abrirá no Menu Principal!

## 📋 Credenciais do MySQL (Padrão XAMPP)

Se você usar o XAMPP com configuração padrão, não precisa alterar nada no `App.config`. As configurações já estão corretas:

- **Servidor:** localhost
- **Porta:** 3306
- **Database:** biblioteca_db
- **Usuário:** root
- **Senha:** (vazio)

## 🎯 Como Usar

### Menu Principal
Ao abrir o sistema, você verá:
- 📊 Estatísticas (utilizadores, livros, empréstimos)
- 3 botões coloridos para cada módulo
- Botão vermelho para sair

### 👤 Gestão de Utilizadores
**Para adicionar um novo utilizador:**
1. Clique em **"Utilizadores"**
2. Clique em **"Novo"**
3. Preencha:
   - Nome: João Pedro Silva
   - Email: joao.pedro@escola.pt
   - Telefone: 912345678
   - Tipo: Aluno
   - Número: A20240001
4. Clique em **"Gravar"**
5. ✅ Pronto!

**Para editar:**
1. Clique no utilizador na lista
2. Altere os campos
3. Clique em **"Gravar"**

**Para pesquisar:**
- Digite no campo "Pesquisar" (busca por nome, email ou número)

### 📚 Gestão de Livros
**Para adicionar um novo livro:**
1. Clique em **"Livros"**
2. Clique em **"Novo"**
3. Preencha:
   - Título: Harry Potter e a Câmara Secreta
   - Autor: J.K. Rowling
   - ISBN: 978-9722345690
   - Editora: Presença
   - Ano: 2020
   - Categoria: Fantasia
   - Quantidade Total: 3
   - Quantidade Disponível: 3
   - Localização: Estante D3
   - Estado: Disponivel
4. Clique em **"Gravar"**
5. ✅ Livro adicionado!

### 📖 Registrar um Empréstimo
1. Clique em **"Empréstimos"**
2. No painel **"Novo Empréstimo"**:
   - Selecione o **Utilizador** (ex: João Silva)
   - Selecione o **Livro** (apenas livros disponíveis aparecem)
   - Defina os **Dias** (padrão: 14 dias)
3. Clique em **"Registrar Empréstimo"**
4. ✅ Empréstimo registrado!
5. O livro automaticamente fica com menos 1 unidade disponível

### ✅ Registrar uma Devolução
1. Clique em **"Empréstimos"**
2. Selecione o empréstimo na lista (clique na linha)
3. Os detalhes aparecerão no painel à direita
4. Clique em **"Registrar Devolução"**
5. Confirme
6. ✅ Devolução registrada!
7. O livro automaticamente fica disponível novamente

## 🎨 Recursos Visuais

### Cores dos Empréstimos
Na lista de empréstimos:
- 🔴 **Linha Vermelha:** Empréstimo atrasado
- 🟡 **Linha Amarela:** Devolução em 3 dias ou menos
- ⚪ **Linha Branca:** Empréstimo normal (mais de 3 dias restantes)

### Filtros
- ✅ **"Apenas empréstimos ativos"** (marcado por padrão)
  - Mostra apenas empréstimos não devolvidos
- ⬜ **Desmarcado**
  - Mostra histórico completo (incluindo devolvidos)

## 💡 Dicas Rápidas

### Pesquisa Inteligente
- **Utilizadores:** busca em nome, email E número de identificação
- **Livros:** busca em título, autor, ISBN E categoria
- A pesquisa acontece enquanto você digita (tempo real)

### Atalhos
- **F5:** Executar/Depurar no Visual Studio
- **Ctrl+Shift+B:** Compilar projeto
- **Esc:** Fechar formulários (em alguns casos)

### Dados de Exemplo
O sistema já vem com dados de exemplo:
- 5 utilizadores cadastrados
- 8 livros variados
- 2 empréstimos ativos

Você pode usar esses dados para testar ou excluí-los e começar do zero.

## ❗ Problemas Comuns

### "Erro ao conectar à base de dados"
**Solução:**
1. Abra o XAMPP
2. Verifique se o MySQL está com indicador VERDE
3. Se não estiver, clique em "Start" ao lado de MySQL

### "Livro não disponível"
**Causa:** Todos os exemplares estão emprestados  
**Solução:** Aguarde uma devolução ou adicione mais exemplares do livro

### "Email já está registrado"
**Causa:** Já existe um utilizador com este email  
**Solução:** Use outro email (emails devem ser únicos)

### Formulário não abre
**Solução:**
1. Verifique se há erros no Output do Visual Studio
2. Recompile o projeto (Build > Rebuild Solution)
3. Verifique se o MySql.Data está instalado

## 📊 Primeiros Passos Sugeridos

1. **Explore os dados de exemplo** (já incluídos)
   - Veja os utilizadores
   - Navegue pelos livros
   - Observe os empréstimos ativos

2. **Teste um empréstimo**
   - Registre um novo empréstimo
   - Veja como a quantidade disponível diminui
   - Verifique os dias restantes

3. **Teste uma devolução**
   - Devolva um livro emprestado
   - Veja como a quantidade disponível aumenta
   - Observe o estado mudar para "Devolvido"

4. **Adicione seus dados**
   - Cadastre utilizadores da sua escola
   - Adicione livros do seu acervo
   - Comece a usar o sistema!

## 📚 Próximos Passos

Depois de dominar o básico, consulte:
- **README.md** - Documentação completa
- **ARCHITECTURE.md** - Arquitetura do sistema
- **Database/README_DATABASE.md** - Detalhes da base de dados

## 🆘 Precisa de Ajuda?

1. **Verifique o README.md** - Seção "Resolução de Problemas"
2. **Verifique os logs** do MySQL (se houver erros de database)
3. **Recompile** o projeto no Visual Studio

## ✨ Funcionalidades Principais

✅ Cadastro de Utilizadores (Alunos, Professores, Funcionários)  
✅ Cadastro de Livros com controle de quantidade  
✅ Sistema de Empréstimos com prazo  
✅ Controle de Devoluções  
✅ Identificação automática de atrasos  
✅ Pesquisa em tempo real  
✅ Validações automáticas  
✅ Interface colorida e intuitiva  
✅ Estatísticas no menu principal  

## 🎯 Objetivo do Sistema

Facilitar a gestão de uma biblioteca escolar, permitindo:
- Controlar quem pegou qual livro
- Saber quando devolver
- Identificar atrasos
- Gerenciar o acervo
- Ter estatísticas rápidas

---

**Versão:** 1.0  
**Tempo estimado de setup:** 5 minutos  
**Dificuldade:** ⭐⭐☆☆☆ Fácil

**Pronto para começar? Execute o sistema e explore! 🚀**
