using System;

public class Contact
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = "";
    public string Fone { get; set; } = "";
    public string Email { get; set; } = "";

    public override string ToString()
    {
        return $"ID: {Id}\nNome: {Name}\nTelefone: {Fone}\nEmail: {Email}\n";
    }
}