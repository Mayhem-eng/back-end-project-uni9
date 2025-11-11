using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using loginCadastro.Models;

namespace loginCadastro.DAO
{
    public class ClienteDAO
    {
        private ConexaoBD conexaoBD = new ConexaoBD();

        // CADASTRAR CLIENTE
        public bool Cadastrar(Cliente cliente)
        {
            try
            {
                if (conexaoBD.Conectar())
                {
                    string query = @"INSERT INTO clientes 
                                    (nome_completo, cpf, celular, email, endereco, status) 
                                    VALUES (@nome, @cpf, @celular, @email, @endereco, @status)";

                    using (MySqlCommand comando = new MySqlCommand(query, conexaoBD.ObterConexao()))
                    {
                        comando.Parameters.AddWithValue("@nome", cliente.NomeCompleto);
                        comando.Parameters.AddWithValue("@cpf", cliente.CPF);
                        comando.Parameters.AddWithValue("@celular", cliente.Celular);
                        comando.Parameters.AddWithValue("@email", cliente.Email);
                        comando.Parameters.AddWithValue("@endereco", cliente.Endereco);
                        comando.Parameters.AddWithValue("@status", cliente.Status);

                        int linhasAfetadas = comando.ExecuteNonQuery();
                        return linhasAfetadas > 0;
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Erro ao cadastrar cliente: {ex.Message}");
            }
            finally
            {
                conexaoBD.Desconectar();
            }
            return false;
        }

        // LISTAR CLIENTES (com filtro)
        public List<Cliente> Listar(string filtro = "Todos")
        {
            List<Cliente> clientes = new List<Cliente>();

            try
            {
                if (conexaoBD.Conectar())
                {
                    string query = "SELECT * FROM clientes";

                    // Aplica filtro de status
                    if (filtro != "Todos")
                    {
                        query += " WHERE status = @filtro";
                    }

                    query += " ORDER BY nome_completo";

                    using (MySqlCommand comando = new MySqlCommand(query, conexaoBD.ObterConexao()))
                    {
                        if (filtro != "Todos")
                        {
                            comando.Parameters.AddWithValue("@filtro", filtro);
                        }

                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Cliente cliente = new Cliente
                                {
                                    Id = Convert.ToInt32(reader["id"]),
                                    NomeCompleto = reader["nome_completo"].ToString(),
                                    CPF = reader["cpf"].ToString(),
                                    Celular = reader["celular"].ToString(),
                                    Email = reader["email"].ToString(),
                                    Endereco = reader["endereco"].ToString(),
                                    Status = reader["status"].ToString(),
                                    DataCadastro = Convert.ToDateTime(reader["data_cadastro"])
                                };
                                clientes.Add(cliente);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao listar clientes: {ex.Message}");
            }
            finally
            {
                conexaoBD.Desconectar();
            }
            return clientes;
        }

        // LISTAR TODOS OS CLIENTES PARA DATAGRID (método novo)
        public DataTable ListarParaGrid()
        {
            DataTable dataTable = new DataTable();

            try
            {
                if (conexaoBD.Conectar())
                {
                    string query = @"SELECT id, nome_completo, cpf, celular, email, endereco, status 
                                  FROM clientes 
                                  ORDER BY nome_completo";

                    using (MySqlCommand comando = new MySqlCommand(query, conexaoBD.ObterConexao()))
                    {
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(comando))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao carregar clientes: {ex.Message}");
            }
            finally
            {
                conexaoBD.Desconectar();
            }

            return dataTable;
        }

        // PESQUISAR POR CPF (método novo)
        public DataTable PesquisarPorCpf(string cpf)
        {
            DataTable dataTable = new DataTable();

            try
            {
                if (conexaoBD.Conectar())
                {
                    string query = @"SELECT id, nome_completo, cpf, celular, email, endereco, status 
                                  FROM clientes 
                                  WHERE cpf LIKE @cpf 
                                  ORDER BY nome_completo";

                    using (MySqlCommand comando = new MySqlCommand(query, conexaoBD.ObterConexao()))
                    {
                        comando.Parameters.AddWithValue("@cpf", $"%{cpf}%");

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(comando))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao pesquisar cliente: {ex.Message}");
            }
            finally
            {
                conexaoBD.Desconectar();
            }

            return dataTable;
        }

        // BUSCAR CLIENTE POR ID (método novo)
        public Cliente BuscarPorId(int id)
        {
            Cliente cliente = null;

            try
            {
                if (conexaoBD.Conectar())
                {
                    string query = "SELECT * FROM clientes WHERE id = @id";

                    using (MySqlCommand comando = new MySqlCommand(query, conexaoBD.ObterConexao()))
                    {
                        comando.Parameters.AddWithValue("@id", id);

                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                cliente = new Cliente
                                {
                                    Id = Convert.ToInt32(reader["id"]),
                                    NomeCompleto = reader["nome_completo"].ToString(),
                                    CPF = reader["cpf"].ToString(),
                                    Celular = reader["celular"].ToString(),
                                    Email = reader["email"].ToString(),
                                    Endereco = reader["endereco"].ToString(),
                                    Status = reader["status"].ToString(),
                                    DataCadastro = Convert.ToDateTime(reader["data_cadastro"])
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao buscar cliente: {ex.Message}");
            }
            finally
            {
                conexaoBD.Desconectar();
            }

            return cliente;
        }

        // ATUALIZAR CLIENTE
        public bool Atualizar(Cliente cliente)
        {
            try
            {
                if (conexaoBD.Conectar())
                {
                    string query = @"UPDATE clientes SET 
                                    nome_completo = @nome, 
                                    cpf = @cpf, 
                                    celular = @celular, 
                                    email = @email, 
                                    endereco = @endereco,
                                    status = @status
                                    WHERE id = @id";

                    using (MySqlCommand comando = new MySqlCommand(query, conexaoBD.ObterConexao()))
                    {
                        comando.Parameters.AddWithValue("@nome", cliente.NomeCompleto);
                        comando.Parameters.AddWithValue("@cpf", cliente.CPF);
                        comando.Parameters.AddWithValue("@celular", cliente.Celular);
                        comando.Parameters.AddWithValue("@email", cliente.Email);
                        comando.Parameters.AddWithValue("@endereco", cliente.Endereco);
                        comando.Parameters.AddWithValue("@status", cliente.Status);
                        comando.Parameters.AddWithValue("@id", cliente.Id);

                        int linhasAfetadas = comando.ExecuteNonQuery();
                        return linhasAfetadas > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar cliente: {ex.Message}");
            }
            finally
            {
                conexaoBD.Desconectar();
            }
            return false;
        }

        // EXCLUIR CLIENTE (muda status para Cancelado)
        public bool Excluir(int id)
        {
            try
            {
                if (conexaoBD.Conectar())
                {
                    string query = "UPDATE clientes SET status = 'Cancelado' WHERE id = @id";

                    using (MySqlCommand comando = new MySqlCommand(query, conexaoBD.ObterConexao()))
                    {
                        comando.Parameters.AddWithValue("@id", id);
                        int linhasAfetadas = comando.ExecuteNonQuery();
                        return linhasAfetadas > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir cliente: {ex.Message}");
            }
            finally
            {
                conexaoBD.Desconectar();
            }
            return false;
        }

        // DELETAR PERMANENTEMENTE (método novo)
        public bool DeletarPermanentemente(int id)
        {
            try
            {
                if (conexaoBD.Conectar())
                {
                    string query = "DELETE FROM clientes WHERE id = @id";

                    using (MySqlCommand comando = new MySqlCommand(query, conexaoBD.ObterConexao()))
                    {
                        comando.Parameters.AddWithValue("@id", id);
                        int linhasAfetadas = comando.ExecuteNonQuery();
                        return linhasAfetadas > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao deletar cliente: {ex.Message}");
            }
            finally
            {
                conexaoBD.Desconectar();
            }
            return false;
        }
    }
}