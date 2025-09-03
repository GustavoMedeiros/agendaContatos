using System;

class Program
{
    static void Main()
    {
        Agenda agenda = new Agenda();
        while (true)
        {
            Console.WriteLine("=== Agenda de Contatos ===");
            Console.WriteLine("1 - Listar contatos");
            Console.WriteLine("2 - Adicionar contato");
            Console.WriteLine("3 - Atualizar contato");
            Console.WriteLine("4 - Remover contato");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");

            var opcao = Console.ReadLine();
            Console.WriteLine();

            switch (opcao)
            {
                case "1":
                    ListarContatos(agenda);
                    break;
                case "2":
                    AdicionarContato(agenda);
                    break;
                case "3":
                    AtualizarContato(agenda);
                    break;
                case "4":
                    RemoverContato(agenda);
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Opção inválida.\n");
                    break;
            }
        }
    }

    static void ListarContatos(Agenda agenda)
    {
        var contatos = agenda.Listar();
        if (contatos.Count == 0)
        {
            Console.WriteLine("Nenhum contato encontrado.\n");
            return;
        }
        foreach (var c in contatos)
        {
            Console.WriteLine(c);
        }
    }

    static void AdicionarContato(Agenda agenda)
    {
        Console.Write("Nome: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("Telefone: ");
        string fone = Console.ReadLine() ?? "";
        Console.Write("Email: ");
        string email = Console.ReadLine() ?? "";

        agenda.Adicionar(new Contact { Name = name, Fone = fone, Email = email });
        Console.WriteLine("Contato adicionado!\n");
    }

    static void AtualizarContato(Agenda agenda)
    {
        Console.Write("Digite o ID do contato: ");
        if (!Guid.TryParse(Console.ReadLine(), out Guid id))
        {
            Console.WriteLine("ID inválido.\n");
            return;
        }

        Console.Write("Novo nome: ");
        string nome = Console.ReadLine() ?? "";
        Console.Write("Novo telefone: ");
        string tel = Console.ReadLine() ?? "";
        Console.Write("Novo email: ");
        string email = Console.ReadLine() ?? "";

        if (agenda.Atualizar(id, nome, tel, email))
            Console.WriteLine("Contato atualizado!\n");
        else
            Console.WriteLine("Contato não encontrado.\n");
    }

    static void RemoverContato(Agenda agenda)
    {
        Console.Write("Digite o ID do contato: ");
        if (!Guid.TryParse(Console.ReadLine(), out Guid id))
        {
            Console.WriteLine("ID inválido.\n");
            return;
        }

        if (agenda.Remover(id))
            Console.WriteLine("Contato removido!\n");
        else
            Console.WriteLine("Contato não encontrado.\n");
    }
}