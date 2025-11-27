using Newtonsoft.Json;
using Npgsql;
using System.Data;
using System.Windows.Forms;
using System.Net.Http;
using System.Xml.Linq;

namespace Meu_SGBD
{
    public partial class Data_Base_Connect : Form
    {
        private string connString = "";
        public Data_Base_Connect()
        {
            InitializeComponent();
        }

        private void Data_Base_Connect_Load(object sender, EventArgs e)
        {

        }

        private void Btn_Conectar_Click(object sender, EventArgs e)
        {
            try
            {
                connString = $"Host={comboBox_Host.Text};Username={textBox_User.Text};Password={textBox_Senha_Banco.Text};Database={textBox_Nome_Data_Base.Text}";

                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    MessageBox.Show("Conectado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar: " + ex.Message);
            }
        }

        private void Btn_Executar_Click(object sender, EventArgs e)
        {
            ExecutarSql(textBox_Query.Text);
        }
        private void ExecutarSql(string sql)
        {
            // confere se está conectado
            if (string.IsNullOrEmpty(connString)) { MessageBox.Show("Conecte-se primeiro."); return; }

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    if (sql.Trim().ToUpper().StartsWith("SELECT"))
                    {
                        // se for select traz os dados e mostra na gridview
                        NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, conn);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgv_Resultados.DataSource = dt;
                    }
                    else
                    {
                        // para outros comandos como insert update delete
                        NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                        int linhas = cmd.ExecuteNonQuery();
                        MessageBox.Show($"Comando executado. Linhas afetadas: {linhas}");
                        if (linhas > 0) ExecutarSql("SELECT * FROM " + PegaNomeTabela(sql));
                    }
                }
            }
            // tratamento de erros
            catch (Exception ex)
            {
                MessageBox.Show("Erro SQL: " + ex.Message);
            }

        }
        private string PegaNomeTabela(string sql)
        {
            // pega o nome da tabela do comando sql para atualizar o grid depois de um insert update delete
            string[] partes = sql.Split(' ');
            if (partes.Length > 2) return partes[2];
            return "";
        }

        private void btn_Exportar_XML_Click(object sender, EventArgs e)
        {
            if (dgv_Resultados.DataSource is DataTable dt)
            {
                SaveFileDialog sfd = new SaveFileDialog { Filter = "XML Files|*.xml" };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    dt.TableName = "DadosExportados";
                    dt.WriteXml(sfd.FileName);
                    MessageBox.Show("XML Exportado!");
                }
            }
            else
            {
                MessageBox.Show("Execute uma consulta (SELECT) primeiro para ter dados na grid.");
            }
        }

        private void btn_Importar_XML_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(connString))
            {
                MessageBox.Show("Conecte-se ao banco primeiro antes de importar XML.");
                return;
            }

            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Arquivos XML (*.xml)|*.xml",
                Title = "Selecione o arquivo de funcionários"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                Cursor.Current = Cursors.WaitCursor;
                int contagemSucesso = 0;
                int contagemErros = 0;

                try
                {
                    XDocument xmlDoc = XDocument.Load(ofd.FileName);

                    using (var conn = new NpgsqlConnection(connString))
                    {
                        conn.Open();

                        foreach (XElement funcElement in xmlDoc.Descendants("funcionario"))
                        {
                            try
                            {
                                string nomeExtraido = funcElement.Element("nome_completo")?.Value ?? "";
                                string cargoExtraido = funcElement.Element("cargo_atual")?.Value ?? "";

                                if (string.IsNullOrWhiteSpace(nomeExtraido))
                                {
                                    contagemErros++;
                                    continue;
                                }

                                string sql = "INSERT INTO funcionarios (nome, cargo) VALUES (@nome, @cargo)";

                                using (var cmd = new NpgsqlCommand(sql, conn))
                                {
                                    cmd.Parameters.AddWithValue("nome", nomeExtraido);
                                    cmd.Parameters.AddWithValue("cargo", cargoExtraido);
                                    cmd.ExecuteNonQuery();
                                    contagemSucesso++;
                                }
                            }
                            catch (Exception exItem)
                            {
                                Console.WriteLine("Erro ao importar item: " + exItem.Message);
                                contagemErros++;
                            }
                        }
                    }

                    string msg = $"Processamento concluído!\n\nInseridos com sucesso: {contagemSucesso}";
                    if (contagemErros > 0) msg += $"\nItens com erro/ignorados: {contagemErros}";

                    MessageBox.Show(msg, "Resultado da Importação", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    AtualizarGridFuncionarios();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro crítico ao processar arquivo XML: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
        }

        private void textBox_User_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Btn_BuscarApi_Click_1(object sender, EventArgs e)
        {

        }

        private void label_URL_API_Click(object sender, EventArgs e)
        {

        }

        private void btn_Inserir_Click_1(object sender, EventArgs e)
        {
            // Verifica se estou conectado no banco
            if (string.IsNullOrEmpty(connString)) { MessageBox.Show("Conecte-se primeiro!"); return; }

            // Verifica se os campos nome e cargo estão preenchidos 
            if (string.IsNullOrWhiteSpace(textBox_Nome.Text) || string.IsNullOrWhiteSpace(textBox_Cargo.Text))
            {
                MessageBox.Show("Preencha o Nome e o Cargo para inserir.");
                return;
            }

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    // Usa @nome e @cargo como acentos reservados o paramentro fica ocupado
                    string sql = "INSERT INTO funcionarios (nome, cargo) VALUES (@nome, @cargo)";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        // Substitui os com @ pelo valor dos TextBoxes
                        cmd.Parameters.AddWithValue("nome", textBox_Nome.Text);
                        cmd.Parameters.AddWithValue("cargo", textBox_Cargo.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Funcionário inserido com sucesso!");

                        // Limpa os campos depois de uma insersão
                        textBox_Nome.Clear();
                        textBox_Cargo.Clear();
                    }
                }
                // Atualiza o grid para mostrar a mudança
                AtualizarGridFuncionarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao inserir: " + ex.Message);
            }
        }

        private void btn_Atualizar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(connString)) { MessageBox.Show("Conecte-se primeiro!"); return; }

            // Para atualizar precisa do ID para saber em quem mecher se não tem pede ele 
            if (string.IsNullOrWhiteSpace(textBox_ID.Text))
            {
                MessageBox.Show("Digite o ID do funcionário que deseja atualizar.");
                return;
            }

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    // Atualiza o nome e cargo do  id que foi digitado
                    string sql = "UPDATE funcionarios SET nome = @nome, cargo = @cargo WHERE id = @id";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("id", int.Parse(textBox_ID.Text));
                        cmd.Parameters.AddWithValue("nome", textBox_Nome.Text);
                        cmd.Parameters.AddWithValue("cargo", textBox_Cargo.Text);

                        int linhas = cmd.ExecuteNonQuery();

                        if (linhas > 0)
                            MessageBox.Show("Funcionário atualizado com sucesso!");
                        else
                            MessageBox.Show("Nenhum funcionário encontrado com esse ID.");
                    }
                }
                // função que atualiza o grid
                AtualizarGridFuncionarios();
            }
            catch (FormatException)
            {
                MessageBox.Show("O ID deve ser um número.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar: " + ex.Message);
            }
        }

        private void btn_Deletar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(connString)) { MessageBox.Show("Conecte-se primeiro!"); return; }

            // Para deletar e so informar o ID de quem deseja deletar
            if (string.IsNullOrWhiteSpace(textBox_ID.Text))
            {
                MessageBox.Show("Digite o ID do funcionário que deseja excluir.");
                return;
            }

            // Pergunta se quer mesmo deletar
            var confirmacao = MessageBox.Show("Tem certeza que deseja excluir o ID " + textBox_ID.Text + "?",
                                              "Confirmar Exclusão",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Warning);

            if (confirmacao == DialogResult.Yes)
            {
                try
                {
                    using (var conn = new NpgsqlConnection(connString))
                    {
                        conn.Open();
                        string sql = "DELETE FROM funcionarios WHERE id = @id";

                        using (var cmd = new NpgsqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("id", int.Parse(textBox_ID.Text));

                            int linhas = cmd.ExecuteNonQuery();

                            if (linhas > 0)
                                MessageBox.Show("Registro excluído.");
                            else
                                MessageBox.Show("ID não encontrado.");
                        }
                    }
                    // Atualiza função que atualiza o grid
                    AtualizarGridFuncionarios();
                }
                catch (FormatException)
                {
                    MessageBox.Show("O ID deve ser um número válido.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao deletar: " + ex.Message);
                }
            }
        }

        private void textBox_ID_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_Salvar_Json_Click_1(object sender, EventArgs e)
        {
            string jsonRaw = textBox_Json_Input.Text;

            try
            {
                // Formata o JSON para Visualização
                var parsedJson = JsonConvert.DeserializeObject(jsonRaw);
                string jsonFormatado = JsonConvert.SerializeObject(parsedJson, Formatting.Indented);

                MessageBox.Show("JSON Validado:\n" + jsonFormatado, "Visualização do JSON");

                // Salva no Banco
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    // insere o json na tabela
                    string sql = "INSERT INTO tabela_json (dados) VALUES (@json::jsonb)";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("json", jsonFormatado);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("JSON salvo na tabela 'tabela_json'!");
                    }
                }
            }
            // tratamento de erros
            catch (Exception ex)
            {
                MessageBox.Show("JSON Inválido ou erro de banco: " + ex.Message);
            }

        }

        private async void Btn_BuscarApi_Click_2(object sender, EventArgs e)
        {
            string url = textBox_ApiUrl.Text;

            if (string.IsNullOrEmpty(url))
            {
                MessageBox.Show("Por favor, insira uma URL válida.");
                return;
            }

            // desliga o botão para não clicar enquanto carrega
            Btn_BuscarApi.Enabled = false;
            Btn_BuscarApi.Text = "Baixando...";

            try
            {
                //  faz a requisisão na web
                using (HttpClient client = new HttpClient())
                {
                    // oque esperar a resposta chegar sem travar a tela
                    string jsonResposta = await client.GetStringAsync(url);

                    // Mostra o JSON para conferir se e isso mesmo
                    textBox_Json_Input.Text = jsonResposta;

                    // salva tudo no banco de dados 
                    if (string.IsNullOrEmpty(connString))
                    {
                        MessageBox.Show("Conecte-se ao banco primeiro!");
                        return;
                    }

                    using (var conn = new NpgsqlConnection(connString))
                    {
                        conn.Open();
                        // insere a api na tabela 
                        string sql = "INSERT INTO tabela_json (dados) VALUES (@json::jsonb)";

                        using (var cmd = new NpgsqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("json", jsonResposta);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Dados da API baixados e salvos no banco com sucesso!");
                }
            }
            // tratamento de erros
            catch (HttpRequestException)
            {
                MessageBox.Show("Erro ao acessar a API. Verifique a URL ou sua internet.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
            finally
            {
                //reativa o botão
                Btn_BuscarApi.Enabled = true;
                Btn_BuscarApi.Text = "Buscar API e Salvar";
            }
        }
        private void AtualizarGridFuncionarios()
        {
            // verifica se esta conectado a algum banco se não não faz nada 
            if (string.IsNullOrEmpty(connString)) return;

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    // seleciona tudo e deixar organizado por id
                    string sql = "SELECT * FROM funcionarios ORDER BY id ASC";
                    // coloca os dados no gridview
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgv_Resultados.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar grid automaticamente: " + ex.Message);
            }
        }

        private void btn_Inserir_Aut_Click(object sender, EventArgs e)
        {
            // gera o template de INSERT na caixa de texto principal , e o \r\n e para pular linha 
            string template = "INSERT INTO <nome_da_tabela> (<coluna1>, <coluna2>)\r\n" +
                              "VALUES ('valor_texto', 999);";

            // coloca o template na caixa de texto
            textBox_Query.Text = template;

            // foca na caixa de texto so para deixar mais bunito
            textBox_Query.Focus();

        }

        private void btn_Atualizar_Aut_Click(object sender, EventArgs e)
        {
            // mesmo do di cima so que para atualizar e com um lembrete para não atualizar a tabela toda de novo
            string template = "UPDATE <nome_da_tabela>\r\n" +
                              "SET <coluna1> = 'valor1', <coluna2> = 123\r\n" +
                              "WHERE <condicao_obrigatoria_ID>; -- CUIDADO: Sem WHERE atualiza tudo na tabela!";

            textBox_Query.Text = template;
            textBox_Query.Focus();
        }

        private void btn_Deletar_Aut_Click(object sender, EventArgs e)
        {
            // Mesmo do de cima
            string template = "DELETE FROM <nome_da_tabela>\r\n" +
                              "WHERE <condicao_obrigatoria_ID>; -- CUIDADO: Sem WHERE apaga a tabela inteira!";

            textBox_Query.Text = template;
            textBox_Query.Focus();
        }

        private void btn_Select_AUT_Click(object sender, EventArgs e)
        {
            // Mesmo do de cima
            string template = "SELECT *\r\n" +
                              "FROM <nome_da_tabela>\r\n" +
                              "WHERE <condicao>;";

            textBox_Query.Text = template;
            textBox_Query.Focus();
        }
    }
}
