using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO
{
    internal class Usuario
    {
        protected String nome;
        protected String email;
        protected String senha;

        public Usuario()
        {
        }
        public Usuario(String email, String senha)
        {
            this.email = email;
            this.senha = senha;
        }
        public Usuario(String nome, String email, String senha)
        {
            this.nome = nome;
            this.email = email;
            this.senha = senha;
        }

        public virtual void mudarSenha(String novaSenha)
        {
            this.senha = novaSenha;
        }
    }
}
