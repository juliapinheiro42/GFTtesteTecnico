class Animal
{
    public string Nome { get; set; }

    public Animal(string nome)
    {
        Nome = nome;
    }

    public virtual void ExibirDescricao()
    {
        Console.WriteLine(Nome);
    }
}