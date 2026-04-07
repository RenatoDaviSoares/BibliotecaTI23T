using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Google.Protobuf.WellKnownTypes;
using MySql.Data.MySqlClient; //importando os comandos

namespace Biblioteca
{


    class DAOautor
    {

        public MySqlConnection conexao;
        public string dados;
        public string comando;
        public int[] codigo;
        public string[] nome;
        public string[] genero;
        public string[] endereco;
        public int i;
        public int contar;
        public string msg;
        public DAOautor()
        {
            //conexão com o banco de dados
            conexao = new MySqlConnection("server=localhost;Database=registro;Uid=root;Password=;Convert Zero DateTime=True");
            try
            {
                conexao.Open();//abrir conexao
                Console.WriteLine("Conectado com sucesso!");
            }
            catch (Exception erro)
            {
                Console.WriteLine($"Algo deu errado! \n\n {erro}");
                conexao.Close();//fechar a conexao com o BD
            }// fim do try_catch
        }//fim do construtor

        //Inserir um dado no BD

        public void Inserir(string nome, string genero, string endereco)
        {
            try
            {
                this.dados = $"('', '{nome}', '{genero}', '{endereco}')";
                this.comando = $"Insert into autor(codigo, nome, genero, endereco) value {this.dados}";
                //inserir o comando no banco
                MySqlCommand sql = new MySqlCommand(this.comando, this.conexao);
                string resultado = "" + sql.ExecuteNonQuery(); //execuntando o comando
                Console.WriteLine($"Inserido com sucesso! \n\n{resultado}");
            } catch (Exception erro)
            {
                Console.WriteLine($"Algo deu errado\n\n {erro}");
            }
        }// fim do metodo de inserção

        //Preencher o vetor --> Coletar os dados do banco e preencher o vetor

        public void PreencherVetor()
        {
            string query = "select * from autor"; //buscando todos os dados da tabela autor

            codigo = new int[100];
            nome = new string[100];
            genero = new string[100];
            endereco = new string[100];

            //preencher os vetores com valores padroes 
            for (i = 0; i < 100; i++)
            {
                this.codigo[i] = 0;
                this.nome[i] = "";
                this.genero[i] = "";
                this.genero[i] = "";
            }//fim do for

            //executar o camando do SQL
            MySqlCommand coletar = new MySqlCommand(query, this.conexao);

            //leitura do dado do banco
            MySqlDataReader leitura = coletar.ExecuteReader();//percorre o banco e traz dados

            //Zerar o contador
            i = 0;
            this.contar = 0;
            while (leitura.Read())
            {
                this.codigo[i] = Convert.ToInt32(leitura["codigo"]);
                this.nome[i] = leitura["nome"] + "";
                this.genero[i] = leitura["genero"] + "";
                this.endereco[i] = leitura["endereco"] + "";
                i++;
                this.contar++;//informar quantos dados tem no banco
            }//fim do while

            leitura.Close();//Encerrando o processo de busca

            
        }
        public string ConsultarTudo()
        {
            PreencherVetor();//preencher os dados do vetor
            this.msg = "";
            for (i = 0; i < this.contar; i++)
            {
                this.msg += $"\ncodigo: {this.codigo[i]}" +
                            $"\nnome: {this.nome[i]}" +
                            $"\ngenero: {this.genero[i]}" +
                            $"\n endereço: {this.endereco[i]}\n\n";

            }
            return this.msg;
        }

        public string ConsultarPorCodigo(int codigo)
        {
            PreencherVetor();//preencher os dados do vetor
            this.msg = "";
            for (i = 0; i < this.contar; i++)
            {
                if (this.codigo[1] == codigo)
                {
                    this.msg += $"\ncodigo: {this.codigo[i]}" +
                                $"\nnome: {this.nome[i]}" +
                                $"\ngenero: {this.genero[i]}" +
                                $"\n endereço: {this.endereco[i]}\n\n";
                    return this.msg;
                }
            }
            return "Codigo informado não existe!";      
        }

        public string Atualizar(int codigo, string campo, string novoDado)
        {
            try
            {
                string query = $"update autor set {campo} = '{novoDado}' where codigo = '{codigo}'";

                MySqlCommand sql = new MySqlCommand(query, this.conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return $"Atualizado com sucesso\n\n {resultado}";
            }
            catch (Exception error)
            {
                return $"Algo deu errado\n\n {error}";
            }
        }

        public string deletar(int codigo)
        {
            try
            {
                string query = $"delete from autor where codigo = '{codigo}'";

                MySqlCommand sql = new MySqlCommand(query, this.conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return $"Deletado com sucesso\n\n {resultado}";
            }
            catch (Exception error)
            {
                return $"Algo deu errado\n\n {error}";
            }
        }

    }//fim da classe
}//fim do projeto
