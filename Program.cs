using OOP.Objetos;
namespace OOP;

class Program
{
    static void Main(string[] args)
    {
        Professor everaldo = new Professor(
            "Everaldo", "silva", 38, DateTime.Now
        );


        everaldo.mostrarDataNascimento();
        int idade = everaldo.retornarIdade();
        string nome = everaldo.retornarNome();


        Console.WriteLine($"Nome : {nome}\nIdade : {idade}");
        Console.WriteLine(everaldo.nome);
    }
}
