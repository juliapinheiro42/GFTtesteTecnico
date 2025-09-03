
class IngressoCinemaProgram
{
    public string NomeFilme { get; set; }
    private double Preco { get; set; }
    private int Disponivel { get; set; }

    public IngressoCinemaProgram(string nomeFilme, double precoInicial, int disponivel)
    {
        NomeFilme = nomeFilme;
        Preco = precoInicial;
        Disponivel = disponivel;
    }

    public bool ComprarIngresso(int qtd)
    {
        if (qtd > 0 && Disponivel >= qtd)
        {
            Disponivel -= qtd;
            Console.WriteLine($"Compra realizada: {qtd} ingresso(s). Total: R${Preco * qtd}");
            return true;
        }
        else
        {
            Console.WriteLine("Não foi possível completar a sua compra. Número de ingressos insuficiente.");
            return false;
        }
    }

    public void ExibirFilme()
    {
        Console.WriteLine($"Filme: {NomeFilme}, Preço: R${Preco}, Disponíveis: {Disponivel}");
    }
}