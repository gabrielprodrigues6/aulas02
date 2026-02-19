using System.Reflection.Metadata;

public static class Exercicio4
{
    public static void Executar()
    { 
        string nome = "Gabriel Rodrigues";
        string idade = "15";
        string passatempo1 = "jogar games";
        string passatempo2 = "assistir";
        string faculdade = "administração";
        Console.WriteLine (nome);
        Console.WriteLine ($"Meu nome é {nome}, tenho {idade} anos, meus dois passatempos favoritos são {passatempo1} e {passatempo2}, e pretendo cursar a graduação em {faculdade}");
    }
}