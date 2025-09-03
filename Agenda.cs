using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class Agenda
{
    private List<Contact> contatos = new();
    private readonly string arquivo = "contatos.json";

    public Agenda()
    {
        Carregar();
    }

    private void Carregar()
    {
        if (File.Exists(arquivo))
        {
            string json = File.ReadAllText(arquivo);
            contatos = JsonSerializer.Deserialize<List<Contact>>(json) ?? new List<Contact>();
        }
    }

    private void Salvar()
    {
        string json = JsonSerializer.Serialize(contatos, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(arquivo, json);
    }

    public void Adicionar(Contact contato)
    {
        contatos.Add(contato);
        Salvar();
    }

    public List<Contact> Listar()
    {
        return contatos;
    }

    public bool Atualizar(Guid id, string name, string fone, string email)
    {
        var contato = contatos.Find(c => c.Id == id);
        if (contato == null) return false;

        contato.Name = name;
        contato.Fone = fone;
        contato.Email = email;
        Salvar();
        return true;
    }

    public bool Remover(Guid id)
    {
        var contato = contatos.Find(c => c.Id == id);
        if (contato == null) return false;

        contatos.Remove(contato);
        Salvar();
        return true;
    }
}