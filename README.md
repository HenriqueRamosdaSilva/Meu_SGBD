# [Meu_SGBD C#]

Um aplicativo desktop Windows Forms desenvolvido em C# para gerenciar e interagir com bancos de dados PostgreSQL. Este projeto foi criado como um estudo prático sobre ADO.NET, manipulação de dados complexos (JSON/XML) e consumo de APIs externas.

## 🚀 Funcionalidades

Este sistema funciona como um "mini pgAdmin", permitindo:

- **🔌 Conexão Dinâmica:** Conecta a qualquer banco de dados PostgreSQL informando Host, Usuário, Senha e Nome do Banco.
- **📝 Editor SQL:** Executa queries livres (SELECT, INSERT, UPDATE, DELETE) e exibe os resultados em um Grid interativo.
- **⚡ CRUD Rápido:** Aba dedicada com formulário para Inserir, Atualizar e Deletar registros de uma tabela de funcionários padrão sem precisar digitar SQL.
- **🤖 Integração com APIs:** Busca dados de APIs REST públicas (ex: JSONPlaceholder, PokéAPI), formata o JSON recebido na tela e salva o resultado diretamente no banco (coluna JSONB).
- **📂 Manipulação de XML:**
    - Importação de arquivos XML, lendo tags específicas e inserindo os dados estruturados no banco.
    - Exportação dos resultados de qualquer consulta do Grid para arquivos XML.
- **🛠️ Templates SQL:** Botões rápidos que geram esqueletos de comandos (SELECT, INSERT, UPDATE, DELETE) para agilizar a digitação.
- **🎨 Interface Moderna:** Layout organizado usando TabControl e SplitContainer, com design limpo aplicado via propriedades nativas do Windows Forms.

## 🛠️ Tecnologias Utilizadas

- **Linguagem:** C# (.NET Windows Forms)
- **Banco de Dados:** PostgreSQL
- **Bibliotecas Principais:**
    - `Npgsql` (Driver de conexão para PostgreSQL)
    - `Newtonsoft.Json` (Manipulação e formatação de JSON)
    - `System.Xml.Linq` (Leitura e processamento de XML)
    - `System.Net.Http` (Cliente HTTP para consumo de APIs)

## 📦 Como Rodar o Projeto

### Pré-requisitos

- Visual Studio instalado (com carga de trabalho para desenvolvimento desktop .NET).
- PostgreSQL instalado e rodando.

### Configuração do Banco de Dados

Para que todas as funcionalidades do projeto funcionem corretamente, crie um banco de dados no seu PostgreSQL e execute o script abaixo para criar as tabelas necessárias:

```sql
-- Tabela principal para o CRUD de funcionários
CREATE TABLE IF NOT EXISTS funcionarios (
    id SERIAL PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    cargo VARCHAR(100) NOT NULL
);

-- Tabela para salvar os JSONs (da API ou manuais)
CREATE TABLE IF NOT EXISTS tabela_json (
    id SERIAL PRIMARY KEY,
    dados JSONB,
    data_insercao TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Tabela (opcional) para guardar XMLs brutos, se necessário
CREATE TABLE IF NOT EXISTS tabela_xml (
    id SERIAL PRIMARY KEY,
    conteudo XML
);
