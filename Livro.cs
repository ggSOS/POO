using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO
{
    internal class Livro
    {
        private String titulo;
        private String autor;
        private String anoPublicacao;

        public Livro(string titulo, string autor, string anoPublicacao)
        {
            this.titulo = titulo;
            this.autor = autor;
            this.anoPublicacao = anoPublicacao;
        }

        public void ExibirInformacoes()
        {
            Console.WriteLine("{0} - {1}({2})", titulo, autor, anoPublicacao);
        }
    }
}
