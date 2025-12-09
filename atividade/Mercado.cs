using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace atividade

{
    public class Mercado
    {
        public List<string> Produtos = new List<string>();
        public List<int> Estoque = new List<int>();

        public void CadastrarProduto(string nome, int quantidade)
        {
            Produtos.Add(nome);
            Estoque.Add(quantidade);
        }

        public bool ConfirmarCompra(string resposta)
        {
            return resposta.ToLower() == "sim";
        }
    }
}