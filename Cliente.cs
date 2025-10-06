using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO
{
    internal class Cliente : Usuario
    {
        public void mudarNome(String novoNome)
        {
            this.nome = novoNome;
        }
        public void mudarSenha(String novaSenha)
        {
            this.senha = novaSenha;
        }
    }
}
