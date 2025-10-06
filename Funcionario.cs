using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO
{
    internal class Funcionario: Usuario
    {
        public override void mudarSenha(String novaSenha)
        {
            if (novaSenha == senha){
                Console.WriteLine("Nova senha Invalida");
            }
            else
            {
                this.senha = novaSenha;
                Console.WriteLine("Senha alterada com sucesso");
            }
        }
    }
}
