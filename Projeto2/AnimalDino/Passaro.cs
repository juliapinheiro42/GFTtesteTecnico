class Passaro : Animal
{
    public double Envergadura { get; set; }

    public Passaro(string nome, double envergadura) : base(nome)
    {
        Envergadura = envergadura;
    }

    public override void ExibirDescricao()
    {
        Console.WriteLine($"{Nome}, Envergadura: {Envergadura} m");
    }
}