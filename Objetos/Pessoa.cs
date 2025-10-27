// Protected, usado para heranca, ele nao deixa o atributo ser usado externamente
// mas deixa ser usado por outras classes que estao herdando ele
// diferente do private, que classes que herdam nao podem usar os atributos private
namespace OOP.Objetos
{
    internal abstract class Pessoa
    {

        public Pessoa(string nome, string sobrenome,
            int idade, DateTime dataNascimento)
        {
            this.nome = nome;
            this.sobrenome = sobrenome;
            this.idade = idade;
            this.dataNascimento = dataNascimento;
        }


        public string nome { get; private set; }
        protected string sobrenome;
        protected int idade;
        protected DateTime dataNascimento;

        // Usar abstract para demonstrar que temos que implementar a classe
        public abstract int retornarIdade();
        public abstract string retornarNome();
        public abstract string retornarSobrenome();


        // Classes sem o abstract sao diretamente herdadas 
        // sem precisar implementar depois
        public void mostrarDataNascimento()
        {
            Console.WriteLine(this.dataNascimento.ToString());
        }

    }
}
