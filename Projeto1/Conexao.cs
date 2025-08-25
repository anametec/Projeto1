using System.Data.SqlClient;
using System;
using MySql.Data.MySqlClient;

namespace Projeto1
{
    class Conexao
    {
        MySqlConnection con = new MySqlConnection("Data Source=localhost;Initial Catalog=BDProjeto;user=root;pwd=12345678"); // Instancia é o ato de voce apelidar com um novo nome
        public static string msg;
        public MySqlConnection ConnectarBD()
        {
            try // Tratamento de Erro
            {
                con.Open(); // Retornando a instancia

            }
            catch (Exception erro)
            {

                msg = "Ocorreu um erro ao se conectar" + erro.Message;
            }
            return con;
        }

        public MySqlConnection DesConnectarBD()
        {
            try
            {
                con.Close();

            }
            catch (Exception erro)
            {

                msg = "Ocorreu um erro ao se desconectar" + erro.Message;
            }
            return con;
        }
    }
}
