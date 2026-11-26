using GerenciadorVeiculos.Modelos;
using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace GerenciadorVeiculos.Dados
{
    public class VeiculoDAO
    {
        // Método responsável por fazer o Create (inserir no banco)
        public void Cadastrar(Veiculo veiculo)
        {
            string tipo = "";
            int dadoEspecifico = 0;

            // Verificamos se o veículo é um Carro ou uma Moto
            if (veiculo is Carro carro)
            {
                tipo = "Carro";
                dadoEspecifico = carro.Portas;
            }
            else if (veiculo is Moto moto)
            {
                tipo = "Moto";
                dadoEspecifico = moto.Cilindradas;
            }

            // Comando SQL seguro com parâmetros (@)
            string sql = "INSERT INTO veiculos (modelo, tipo, valor_diaria, valor_seguro, dado_especifico) " +
                         "VALUES (@modelo, @tipo, @valor_diaria, @valor_seguro, @dado_especifico);";

            // Abre a conexão, executa o comando e fecha automaticamente
            using (MySqlConnection conexao = ConexaoBD.ObterConexao())
            {
                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@modelo", veiculo.Modelo);
                    comando.Parameters.AddWithValue("@tipo", tipo);
                    comando.Parameters.AddWithValue("@valor_diaria", veiculo.ValorDiaria);
                    comando.Parameters.AddWithValue("@valor_seguro", veiculo.CalcularSeguro());
                    comando.Parameters.AddWithValue("@dado_especifico", dadoEspecifico);

                    // Executa a gravação no MySQL
                    comando.ExecuteNonQuery();
                }
            }
        }

        public DataTable ListarTodos()
        {
            string sql = "SELECT id AS 'ID', modelo AS 'Modelo', tipo AS 'Tipo', " +
                         "valor_diaria AS 'Diária (R$)', valor_seguro AS 'Seguro (R$)', " +
                         "dado_especifico AS 'Portas / Cilindradas' " +
                         "FROM veiculos ORDER BY id DESC;";

            using (MySqlConnection conexao = ConexaoBD.ObterConexao())
            {
                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    using (MySqlDataAdapter adaptador = new MySqlDataAdapter(comando))
                    {
                        DataTable tabela = new DataTable();
                        adaptador.Fill(tabela);
                        return tabela;
                    }
                }
            }
        }

        public void Atualizar(Veiculo veiculo)
        {
            string tipo = "";
            int dadoEspecifico = 0;

            if (veiculo is Carro carro)
            {
                tipo = "Carro";
                dadoEspecifico = carro.Portas;
            }
            else if (veiculo is Moto moto)
            {
                tipo = "Moto";
                dadoEspecifico = moto.Cilindradas;
            }

            string sql = "UPDATE veiculos SET modelo = @modelo, tipo = @tipo, " +
                         "valor_diaria = @valor_diaria, valor_seguro = @valor_seguro, " +
                         "dado_especifico = @dado_especifico " +
                         "WHERE id = @id;";

            using (MySqlConnection conexao = ConexaoBD.ObterConexao())
            {
                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@modelo", veiculo.Modelo);
                    comando.Parameters.AddWithValue("@tipo", tipo);
                    comando.Parameters.AddWithValue("@valor_diaria", veiculo.ValorDiaria);
                    comando.Parameters.AddWithValue("@valor_seguro", veiculo.CalcularSeguro());
                    comando.Parameters.AddWithValue("@dado_especifico", dadoEspecifico);
                    comando.Parameters.AddWithValue("@id", veiculo.Id);

                    comando.ExecuteNonQuery();
                }
            }
        }
        public void Excluir(int id)
        {
            string sql = "DELETE FROM veiculos WHERE id = @id;";

            using (MySqlConnection conexao = ConexaoBD.ObterConexao())
            {
                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    comando.ExecuteNonQuery();
                }
            }
        }
    }
}