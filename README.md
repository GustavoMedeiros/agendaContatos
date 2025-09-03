# Agenda de Contatos 📒

Projeto em **C# Console** que implementa uma agenda de contatos com operações CRUD, armazenando os dados em **JSON**.

## 🚀 Funcionalidades
- **Adicionar contato** → cadastra nome, telefone e email.
- **Listar contatos** → exibe todos os contatos salvos (com ID).
- **Atualizar contato** → altera nome, telefone e email de um contato existente (pelo ID).
- **Remover contato** → exclui um contato (pelo ID).
- **Persistência em JSON** → os contatos ficam armazenados no arquivo `contatos.json`.

## 🛠 Estrutura do Projeto
- `Contato.cs` → classe que representa um contato.
- `Agenda.cs` → responsável pelo CRUD e pela leitura/gravação em JSON.
- `Program.cs` → menu interativo no console para o usuário.

## ▶️ Como executar
1. Clone este repositório:
   ```bash
   git clone https://github.com/GustavoMedeiros/agendaContatos

2. Entre na pasta do projeto:
    cd AgendaContatos

3. Compile e execute:
    dotnet run

## 💻 Exemplo de execução
=== Agenda de Contatos ===
1 - Listar contatos
2 - Adicionar contato
3 - Atualizar contato
4 - Remover contato
0 - Sair
Escolha uma opção: 2

Nome: João Silva
Telefone: 1199999-0000
Email: joao@email.com
Contato adicionado!

## 📂 Estrutura do JSON

Os contatos ficam salvos no arquivo contatos.json na pasta do projeto.

Exemplo:

[
  {
    "Id": "fa8a7d91-8d9c-4c02-8d6c-6f13d89a2d3a",
    "Nome": "João Silva",
    "Telefone": "1199999-0000",
    "Email": "joao@email.com"
  },
  {
    "Id": "82c45a11-4b7d-4a66-a53a-1a45e6af03ce",
    "Nome": "Maria Oliveira",
    "Telefone": "2198888-1111",
    "Email": "maria@email.com"
  }
]

## 📝 Observações

Cada contato é identificado por um GUID único, garantindo que não haja duplicação de IDs.
O JSON é salvo com identação (WriteIndented) para facilitar a leitura.
Se o arquivo contatos.json não existir, ele será criado automaticamente ao salvar o primeiro contato.

## 📌 Próximos passos (melhorias futuras)

Buscar contato por nome ou telefone.
Validar formato do email e telefone.
Exportar contatos para CSV.
Interface gráfica (WPF ou MAUI).
