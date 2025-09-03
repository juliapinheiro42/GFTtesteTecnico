

class Program
{
    static void Main(string[] args)
    {
        IngressoCinemaProgram ingresso = new IngressoCinemaProgram("Aventura Épica", 30.0, 10);
        ingresso.ExibirFilme();
        ingresso.ComprarIngresso(2);
        ingresso.ExibirFilme();
    }
}