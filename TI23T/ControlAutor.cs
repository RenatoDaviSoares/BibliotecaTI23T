using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    class ControlAutor
    {

        DAOautor autor;
        public int opcao;
        public ControlAutor()
        { 
            this.autor = new DAOautor();//abrindo conexao com o BD
        }//fim do construtor

        //mostrar menu
        public void MostrarMenu()
        {
            Console.WriteLine("-------- MENU --------- \n\n" +
                              "\n0. Sair" +
                              "\n1. Cadastrar" +
                              "\n2. Consultar Tudo" +
                              "\n3. Consultar por codigo" +
                              "\n4. Atualizar" +
                              "\n5. Excluir" +
                              "\nEscolha umas das opções acima: ");
            this.opcao = Convert.ToInt32(Console.ReadLine());
        }

        public void ExecutarOperacao()
        {
            do
            {
                this.MostrarMenu();//Mostrar as opções disponiveis
                switch (this.opcao)
                {
                    case 0:
                        Console.WriteLine("Obrigado");
                        break;
                    case 1:
                        Console.WriteLine("Cadastrar Autor");
                        //formulario de cadastro
                        Console.WriteLine("informe o nome do autor: ");
                        string nome = Console.ReadLine();

                        Console.WriteLine("Informe o Genero do autor: ");
                        string genero = Console.ReadLine();

                        Console.WriteLine("informe o endereco do autor: ");
                        string endereco = Console.ReadLine();

                        //inserir esses dados no banco
                        this.autor.Inserir(nome, genero, endereco); 

                        break;
                    case 2:
                        Console.WriteLine("Consultar Tudo - Autor");

                        //
                        Console.WriteLine(this.autor.ConsultarTudo());



                        break;
                    case 3:
                        Console.WriteLine("Consultar por codigo - Autor");
                        //Pedir o codigo
                        Console.WriteLine("Informe um codigo: ");
                        int codigo = Convert.ToInt32(Console.ReadLine());

                        //chamar o metodo
                        Console.WriteLine(this.autor.ConsultarPorCodigo(codigo));
                        break;
                    case 4:
                        Console.WriteLine("atualizar Autor");
                        Console.WriteLine("Informe o codigo do autor que deseja atualizar");
                        codigo = Convert.ToInt32(Console.ReadLine());

                        //criar um menu para atualização
                        Console.WriteLine("Escolha  qual campo deseja atualizar: \n\n" +
                            "\n1. Nome" +
                            "\n2. Gênero" +
                            "\n3. endereço");
                        int opcaoCampo = Convert.ToInt32(Console.ReadLine());
                        string campo = "";
                        //escolha
                        switch (opcaoCampo)
                        {
                            case 1:
                                campo = "nome";
                                break;
                            case 2:
                                campo = "genero";
                                break;
                            case 3:
                                campo = "endereco";
                                break;
                            default:
                                Console.WriteLine("Não é possível atualizar! Escolha um campo válido");
                                    break;
                        }
                        //FIM do escolha

                        Console.WriteLine($"Informe o novo {campo}");
                        string novoDado = Console.ReadLine();
                        Console.WriteLine(this.autor.Atualizar(codigo, campo, novoDado));//chamar o metodo atualizar
                        
                        break;
                    case 5:
                        Console.WriteLine("Excluir autor");
                        //solicitar o codigo para exclusão S
                        Console.WriteLine("informe o codigo do autor que deseja excluir");
                        codigo = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine(this.autor.deletar(codigo));
                        break;
                    default:
                        Console.WriteLine("Codigo informado é invalido");
                        break;
                }//fim do escolha
            } while (this.opcao != 0);
        }


    }//fim do ControlAutor 
}// fim da classe
