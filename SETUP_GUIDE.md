# 📖 Guia Completo de Instalação - Passo a Passo

Este guia irá levá-lo através de cada passo da instalação do Sistema de Gestão de Biblioteca Escolar.

## 📋 Índice
1. [Pré-requisitos](#pré-requisitos)
2. [Instalação do XAMPP](#instalação-do-xampp)
3. [Configuração do MySQL](#configuração-do-mysql)
4. [Criação da Base de Dados](#criação-da-base-de-dados)
5. [Configuração do Visual Studio](#configuração-do-visual-studio)
6. [Instalação do Projeto](#instalação-do-projeto)
7. [Primeira Execução](#primeira-execução)
8. [Verificação](#verificação)
9. [Resolução de Problemas](#resolução-de-problemas)

---

## Pré-requisitos

Antes de começar, certifique-se de ter:
- ✅ Windows 7 ou superior
- ✅ Conexão com a internet (para download)
- ✅ Pelo menos 2 GB de espaço em disco
- ✅ Permissões de administrador no computador

---

## Instalação do XAMPP

### Passo 1: Download do XAMPP

1. Abra seu navegador
2. Acesse: https://www.apachefriends.org/
3. Clique em **"Download"**
4. Escolha a versão para Windows
5. Aguarde o download (aproximadamente 150 MB)

### Passo 2: Instalação

1. **Execute** o arquivo baixado (`xampp-windows-x64-X.X.X-X-VS16-installer.exe`)
2. Se aparecer aviso do Windows Defender, clique em **"Executar mesmo assim"**
3. Se o UAC pedir confirmação, clique em **"Sim"**

### Passo 3: Wizard de Instalação

**Tela 1 - Setup:**
- Clique em **"Next"**

**Tela 2 - Select Components:**
- Deixe marcado: ✅ MySQL
- Deixe marcado: ✅ phpMyAdmin
- Você pode desmarcar os outros se quiser economizar espaço
- Clique em **"Next"**

**Tela 3 - Installation Folder:**
- Deixe como padrão: `C:\xampp`
- Clique em **"Next"**

**Tela 4 - Language:**
- Escolha o idioma (English é recomendado)
- Clique em **"Next"**

**Tela 5 - Ready to Install:**
- Clique em **"Next"**
- Aguarde a instalação (pode levar 5-10 minutos)

**Tela Final:**
- Desmarque "Do you want to start the Control Panel now?" (vamos fazer isso depois)
- Clique em **"Finish"**

### Passo 4: Primeiro Uso do XAMPP

1. Abra o **XAMPP Control Panel**
   - Procure no Menu Iniciar por "XAMPP"
   - Ou execute `C:\xampp\xampp-control.exe`

2. Na janela do XAMPP Control Panel:
   - Localize a linha **MySQL**
   - Clique em **"Start"** ao lado de MySQL
   - Aguarde até o fundo ficar **verde** e mostrar a porta (3306)
   - Status deve mostrar: "Running"

3. **IMPORTANTE:** Se o MySQL não iniciar:
   - Verifique se a porta 3306 está livre
   - Feche Skype (usa porta 3306)
   - Ou mude a porta do MySQL no Config

---

## Configuração do MySQL

### Verificar se o MySQL está Funcionando

1. Com o MySQL rodando no XAMPP (fundo verde)
2. Abra seu navegador
3. Digite na barra de endereços: `http://localhost/phpmyadmin`
4. Pressione Enter

**Você deve ver:**
- A interface do phpMyAdmin
- Menu lateral com databases
- Área central com informações do servidor

Se você ver isso, o MySQL está funcionando perfeitamente! ✅

---

## Criação da Base de Dados

### Método 1: Via phpMyAdmin (Recomendado)

**Passo 1: Acessar phpMyAdmin**
1. Abra: http://localhost/phpmyadmin
2. Você verá o painel principal

**Passo 2: Abrir o Script SQL**
1. No seu computador, navegue até a pasta do projeto
2. Entre na pasta `Database`
3. Abra o arquivo `biblioteca_db.sql` com um editor de texto:
   - Bloco de Notas (Notepad)
   - Notepad++
   - Visual Studio Code
   - Ou qualquer editor

**Passo 3: Copiar o Script**
1. Selecione **TODO** o conteúdo do arquivo (Ctrl+A)
2. Copie (Ctrl+C)

**Passo 4: Executar no phpMyAdmin**
1. No phpMyAdmin, clique na aba **"SQL"** (no topo)
2. Você verá uma caixa de texto grande
3. Cole o conteúdo copiado (Ctrl+V)
4. Role até o final para confirmar que tudo foi colado
5. Clique no botão **"Executar"** (ou "Go") no canto inferior direito

**Passo 5: Verificar Sucesso**
- Você deve ver mensagens verdes de sucesso
- A última mensagem deve ser: "Base de dados biblioteca_db criada com sucesso!"
- No menu lateral esquerdo, clique em **"Atualizar"**
- Você verá **biblioteca_db** na lista de databases

**Passo 6: Explorar a Database**
1. Clique em **biblioteca_db** no menu lateral
2. Você deve ver 3 tabelas:
   - ✅ emprestimos
   - ✅ livros
   - ✅ utilizadores

Clique em cada uma para ver os dados de exemplo!

### Método 2: Via Linha de Comando (Alternativo)

Se preferir usar o terminal:

```bash
# 1. Abra o Prompt de Comando como Administrador

# 2. Navegue até o diretório MySQL do XAMPP
cd C:\xampp\mysql\bin

# 3. Execute o MySQL
mysql -u root -p

# 4. Pressione Enter quando pedir senha (padrão é vazio)

# 5. Execute o comando SOURCE
source C:\caminho\completo\para\o\projeto\Database\biblioteca_db.sql

# 6. Verifique
SHOW DATABASES;
USE biblioteca_db;
SHOW TABLES;
```

---

## Configuração do Visual Studio

### Passo 1: Instalar o Visual Studio

**Se você já tem o Visual Studio:**
- Pule para o Passo 2

**Se não tem:**
1. Acesse: https://visualstudio.microsoft.com/downloads/
2. Baixe o **Visual Studio Community** (gratuito)
3. Execute o instalador
4. Na tela de Workloads, selecione:
   - ✅ **.NET desktop development**
5. Clique em **"Install"**
6. Aguarde (pode levar 30-60 minutos)

### Passo 2: Verificar Componentes VB.NET

1. Abra o Visual Studio
2. Vá em **Tools** > **Get Tools and Features**
3. Verifique se está marcado:
   - ✅ **.NET desktop development**
   - ✅ **Visual Basic support**
4. Se não estiver, marque e clique em **"Modify"**

---

## Instalação do Projeto

### Passo 1: Obter os Arquivos do Projeto

**Opção A: Via Git**
```bash
git clone [url-do-repositorio]
cd BibliotecaEscolar
```

**Opção B: Download ZIP**
1. Baixe o arquivo ZIP do projeto
2. Extraia para uma pasta (ex: `C:\Projetos\BibliotecaEscolar`)

### Passo 2: Abrir o Projeto no Visual Studio

1. Abra o Visual Studio
2. Clique em **"Open a project or solution"**
3. Navegue até a pasta do projeto
4. Selecione o arquivo `BibliotecaEscolar.sln`
5. Clique em **"Open"**

### Passo 3: Restaurar Pacotes NuGet

**O Visual Studio pode fazer isso automaticamente, mas se não:**

1. No Visual Studio, vá em **Tools**
2. Selecione **NuGet Package Manager**
3. Clique em **Package Manager Console**
4. Na console que abrir na parte inferior, digite:
   ```
   Install-Package MySql.Data -Version 8.0.33
   ```
5. Pressione Enter
6. Aguarde a instalação (alguns segundos)
7. Você verá "Successfully installed..." quando terminar

### Passo 4: Verificar a Connection String

1. No **Solution Explorer** (painel direito), localize:
   - `BibliotecaEscolar` (projeto)
   - `App.config`
2. Clique duplo em `App.config`
3. Localize a seção `<connectionStrings>`
4. Verifique se está assim:
   ```xml
   <add name="BibliotecaDB" 
        connectionString="Server=localhost;Port=3306;Database=biblioteca_db;Uid=root;Pwd=;CharSet=utf8mb4;SslMode=none;" 
        providerName="MySql.Data.MySqlClient" />
   ```

**Se sua instalação do MySQL for diferente, ajuste:**
- `Server`: endereço do servidor (geralmente localhost)
- `Port`: porta do MySQL (geralmente 3306)
- `Uid`: usuário (padrão XAMPP: root)
- `Pwd`: senha (padrão XAMPP: vazio)

### Passo 5: Compilar o Projeto

1. No Visual Studio, vá em **Build** (menu superior)
2. Clique em **Build Solution** (ou pressione Ctrl+Shift+B)
3. Aguarde a compilação
4. Na janela **Output** (parte inferior), você deve ver:
   ```
   ========== Build: 1 succeeded, 0 failed, 0 up-to-date, 0 skipped ==========
   ```

**Se houver erros:**
- Verifique se o MySql.Data foi instalado
- Verifique se todos os arquivos foram copiados corretamente
- Veja a seção "Resolução de Problemas"

---

## Primeira Execução

### Executar o Projeto

1. **Certifique-se** de que o MySQL está rodando no XAMPP (fundo verde)
2. No Visual Studio, pressione **F5** (ou clique no botão verde "Start")
3. Aguarde alguns segundos

**O que deve acontecer:**
- Uma janela de splash pode aparecer
- A janela principal do sistema abre
- Você vê o **Menu Principal** com:
  - Título "Sistema de Gestão de Biblioteca Escolar"
  - Estatísticas (números)
  - 3 botões coloridos (Utilizadores, Livros, Empréstimos)
  - Botão vermelho "Sair"

**Se o sistema abrir, PARABÉNS! 🎉**

---

## Verificação

### Teste 1: Verificar Estatísticas

No Menu Principal, você deve ver:
- Total de Utilizadores: 5
- Total de Livros: 8
- Empréstimos Ativos: 2

Se você vir esses números, a conexão com o banco está OK!

### Teste 2: Navegar pelos Módulos

**Utilizadores:**
1. Clique no botão **"Utilizadores"**
2. Você deve ver uma lista com 5 utilizadores
3. Clique em **"Fechar"**

**Livros:**
1. Clique no botão **"Livros"**
2. Você deve ver uma lista com 8 livros
3. Clique em **"Fechar"**

**Empréstimos:**
1. Clique no botão **"Empréstimos"**
2. Você deve ver 2 empréstimos ativos
3. Clique em **"Fechar"**

### Teste 3: Criar um Novo Utilizador

1. Abra **"Utilizadores"**
2. Clique em **"Novo"**
3. Preencha:
   - Nome: Seu Nome
   - Email: seunome@teste.pt
   - Telefone: 999999999
   - Tipo: Aluno
   - Número: A20240999
4. Clique em **"Gravar"**
5. Você deve ver a mensagem: "Utilizador inserido com sucesso!"
6. O novo utilizador aparece na lista

**Se funcionou, TUDO ESTÁ PERFEITO! ✅**

---

## Resolução de Problemas

### Problema: "Erro ao conectar à base de dados"

**Causa:** MySQL não está rodando ou configuração incorreta

**Soluções:**
1. Abra o XAMPP Control Panel
2. Verifique se MySQL está com fundo VERDE
3. Se não estiver, clique em "Start"
4. Se não iniciar:
   - Verifique se a porta 3306 está livre
   - Feche o Skype (usa porta 3306)
   - Reinicie o computador
   - Reinstale o XAMPP

### Problema: "Could not load file or assembly MySql.Data"

**Causa:** Pacote NuGet não foi instalado

**Solução:**
1. No Visual Studio, Package Manager Console
2. Execute:
   ```
   Install-Package MySql.Data -Version 8.0.33
   ```
3. Recompile o projeto (Ctrl+Shift+B)

### Problema: "Database biblioteca_db does not exist"

**Causa:** O script SQL não foi executado

**Solução:**
1. Acesse http://localhost/phpmyadmin
2. Execute o script `biblioteca_db.sql` (ver seção "Criação da Base de Dados")
3. Reinicie o sistema

### Problema: Formulários não abrem

**Causa:** Erro de compilação ou referências

**Solução:**
1. Clean Solution (Build > Clean Solution)
2. Rebuild Solution (Build > Rebuild Solution)
3. Verifique a janela "Error List" para detalhes

### Problema: "Access denied for user 'root'"

**Causa:** Credenciais do MySQL incorretas

**Solução:**
1. Verifique as credenciais no phpMyAdmin
2. Ajuste o `App.config` com as credenciais corretas
3. No XAMPP, você pode resetar a senha do MySQL via "Shell"

### Problema: Porta 3306 já está em uso

**Causa:** Outro serviço está usando a porta

**Solução 1 - Encontrar o processo:**
1. Abra Prompt de Comando como Admin
2. Execute: `netstat -ano | findstr :3306`
3. Anote o PID (último número)
4. Abra Task Manager (Ctrl+Shift+Esc)
5. Vá em "Details"
6. Encontre o PID e finalize o processo

**Solução 2 - Mudar a porta do MySQL:**
1. No XAMPP Control Panel, clique em "Config" do MySQL
2. Escolha "my.ini"
3. Encontre `port=3306`
4. Mude para `port=3307` (por exemplo)
5. Salve o arquivo
6. Ajuste o `App.config` do projeto para usar a nova porta
7. Reinicie o MySQL no XAMPP

---

## Checklist Final

Antes de começar a usar o sistema, verifique:

- [ ] XAMPP instalado
- [ ] MySQL rodando (fundo verde no XAMPP)
- [ ] phpMyAdmin acessível (http://localhost/phpmyadmin)
- [ ] Database biblioteca_db criada
- [ ] 3 tabelas visíveis (utilizadores, livros, emprestimos)
- [ ] Visual Studio instalado
- [ ] Projeto compilado sem erros
- [ ] MySql.Data instalado
- [ ] Sistema abre e mostra estatísticas corretas
- [ ] Consegue navegar pelos 3 módulos

**Se todos os itens estão marcados, você está pronto para usar o sistema! 🚀**

---

## Próximos Passos

Agora que o sistema está instalado e funcionando:

1. **Leia o QUICKSTART.md** para aprender a usar o sistema
2. **Explore os dados de exemplo** para entender como funciona
3. **Teste todas as funcionalidades** antes de usar em produção
4. **Faça backup** da base de dados regularmente
5. **Leia o README.md** para funcionalidades avançadas

---

## Suporte Adicional

**Documentação:**
- `README.md` - Documentação completa
- `QUICKSTART.md` - Guia rápido de uso
- `ARCHITECTURE.md` - Arquitetura técnica
- `Database/README_DATABASE.md` - Detalhes da base de dados

**Logs de Erro:**
- Visual Studio: Janela "Output" e "Error List"
- MySQL: `C:\xampp\mysql\data\mysql_error.log`
- Sistema: Mensagens de erro exibidas em MessageBox

---

**Tempo Total Estimado de Instalação:** 30-45 minutos (primeira vez)  
**Tempo para Usuário Experiente:** 10-15 minutos

**Boa sorte com o sistema! 📚✨**
