namespace POO
{
    internal class Program
    {
        public static void Main(String[] args)
        {
            //1. Conceitos fundamentais
            //  - encapsulamento
            //      - fornecer acesso a apenas ao que é necessário dentro de uma classe
                //class Cliente
                //{
                //    public nome = "Serjo";
                //    private email = "Serjo@email.com";
                //    private senha = "123"
                //}
                //
                //
            //  - herança
            //      - permitir com que uma classe receba e modifique atributos e métodos de outra classe
                //class Usuario
                //{
                //    protected String nome;
                //    protected String email;
                //    protected String senha;
                //}
                //class Cliente : Usuario
                //{
                //    public void mudarNome(String novoNome){
                //    this.nome = novoNome;
                //}
                //
                //
            //- polimorfismo
            //    - a possibilidade de cada classe filha modificar como desejar o que foi herdado de sua classe pai, permitindo que cada uma adicione um significado diferente a ele
                //class Usuario
                //{
                //    protected String nome;
                //    protected String email;
                //    protected String senha;
                //}
                //class Funcionario : Usuario
                //{
                //    public void mudarSenha(String novaSenha)
                //    {
                //        if (novaSenha == senha)
                //        {
                //            Console.WriteLine("Nova senha Inválida");
                //        }
                //        else
                //        {
                //            this.senha = novaSenha;
                //            Console.WriteLine("Senha alterada com sucesso");
                //        }
                //    }
                //}
                //class Cliente : Usuario
                //{
                //    public void mudarSenha(String novaSenha)
                //    {
                //        this.senha = novaSenha;
                //    }
                //}
                //
                //
            //- abstração
            //        - simplificação de sistemas complexos através do foco em detalhes essenciais(como criacao de classes)
                //class Cliente
                //{
                //    public nome = "Serjo";
                //    private email = "Serjo@email.com";
                //    private senha = "123"
                //}


            //2. Classe vs. objeto
            //  - Enquanto Classe é a forma mais abstrata, a receita de algo real, o Objeto é sua forma concretizada
                //class Cliente
                //{
                //    public nome = "Serjo";
                //    private email = "Serjo@email.com";
                //    private senha = "123"
                //}
                //public static void Main(String[] args)
                //{
                //    Cliente cliente = new Cliente();
                //}


            //3. Modificadores de acesso
            //  - public
            //      - quando um atributo ou método é criado com o objetivo de ser visto ou modificado diretamente por qualquer um
            //  - private
            //      - quando um atributo ou método é criado com o objetivo de não ser visto ou modificado ou de passar por um tratamento antes que isso ocorra
            //  - protected
            //      - quando apenas uma classe filha possui a capacidade de ver e modificar diretamente um atributo ou metodo


            //4.Sobrecarga e sobrescrita
            //  - Sobrecarga
            //      - permitir diferentes funcionalidades para um metodo desde que ele possua um escopo diferente
                //class Usuario
                //{
                //    protected String nome;
                //    protected String email;
                //    protected String senha;
                //    public Usuario()
                //    {
                //    }
                //    public Usuario(String email, String senha)
                //    {
                //        this.email = email;
                //        this.senha = senha;
                //    }
                //    public Usuario(String nome, String email, String senha)
                //    {
                //        this.nome = nome;
                //        this.email = email;
                //        this.senha = senha;
                //    }
                //}
                //
                //
            //  - Sobrescrita
            //      - permitir que a funcionalidade de um método seja alterada
                //class Usuario
                //{
                //  protected String senha;
                //  public virtual void mudarSenha(String novaSenha)
                //  {
                //     this.senha = novaSenha;
                //  }
                //}
                //class Funcionario: Usuario
                //{
                //  public override void mudarSenha(String novaSenha)
                //  {
                //      if (novaSenha == senha)
                //      {
                //          Console.WriteLine("Nova senha Invalida");
                //      }
                //      else
                //      {
                //          this.senha = novaSenha;
                //          Console.WriteLine("Senha alterada com sucesso");
                //      }
                //  }
                //}


            //5. Classe Livro
                //class Livro
                //{
                //    private String titulo;
                //    private String autor;
                //    private String anoPublicacao;

                //    public Livro(string titulo, string autor, string anoPublicacao)
                //    {
                //        this.titulo = titulo;
                //        this.autor = autor;
                //        this.anoPublicacao = anoPublicacao;
                //    }

                //    public void ExibirInformacoes()
                //    {
                //        Console.WriteLine("{0} - {1}({2})", titulo, autor, anoPublicacao);
                //    }
                //}
                //public static void Main(String[] args)
                //{
                //    Livro livro1 = new Livro("Percy Jackson", "Rick Riordan", "2005");
                //    livro1.ExibirInformacoes();
                //}


            //6. Hierarquia de veículos e polimorfismo
                //class Veiculo
                //{
                //    public virtual void Acelerar()
                //    {
                //        Console.WriteLine("Veículo acelerando...");
                //    }
                //}
                //class Caminhao : Veiculo
                //{
                //    public override void Acelerar()
                //    {
                //        Console.WriteLine("Caminhao acelerando lentamente...");
                //    }
                //}
                //class Carro : Veiculo
                //{
                //    public override void Acelerar()
                //    {
                //        Console.WriteLine("Carro acelerando...");
                //    }
                //}
                //class Moto : Veiculo
                //{
                //    public override void Acelerar()
                //    {
                //        Console.WriteLine("Moto acelerando rapidamente...");
                //    }
                //}
                //public static void Main(String[] args)
                //{
                //    List<Veiculo> listaDeVeiculos = new List<Veiculo>();
                //    listaDeVeiculos.Add(new Caminhao());
                //    listaDeVeiculos.Add(new Carro());
                //    listaDeVeiculos.Add(new Moto());
                //    foreach (Veiculo veiculo in listaDeVeiculos)
                //    {
                //        veiculo.Acelerar();
                //    }
                //}

        }
    }
}