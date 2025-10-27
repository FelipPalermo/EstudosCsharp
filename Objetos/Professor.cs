namespace OOP.Objetos
{
    internal class Professor : Pessoa
    {
        // implementar construtor abstrato necessidata do : base(...) 
        // como se o "base()" retornasse para o metodo abstrato
        public Professor(string nome, string sobrenome,
            int idade, DateTime datanascimento) : base(nome, sobrenome, idade, datanascimento)
        {
        }

        // Override para demonstrar que estamos sobrescrendo o metodo abstrato
        override public int retornarIdade()
        {
            return this.idade;
        }
        override public string retornarNome()
        {
            return this.nome;
        }
        override public string retornarSobrenome()
        {
            return this.sobrenome;
        }




    }
}
