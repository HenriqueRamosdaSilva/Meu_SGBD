namespace Meu_SGBD
{
    partial class Data_Base_Connect
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Btn_Conectar = new Button();
            textBox_Nome_Data_Base = new TextBox();
            textBox_User = new TextBox();
            textBox_Senha_Banco = new TextBox();
            textBox_Query = new TextBox();
            Btn_Executar = new Button();
            btn_Exportar_XML = new Button();
            btn_Importar_XML = new Button();
            panel1 = new Panel();
            comboBox_Host = new ComboBox();
            splitContainer1 = new SplitContainer();
            tabControl1 = new TabControl();
            SQL = new TabPage();
            btn_Select_AUT = new Button();
            btn_Inserir_Aut = new Button();
            btn_Atualizar_Aut = new Button();
            btn_Deletar_Aut = new Button();
            jsoneapi = new TabPage();
            textBox_Json_Input = new TextBox();
            btn_Salvar_Json = new Button();
            Btn_BuscarApi = new Button();
            textBox_ApiUrl = new TextBox();
            cadastro = new TabPage();
            panel2 = new Panel();
            textBox_ID = new TextBox();
            label_Funcionarios = new Label();
            textBox_Nome = new TextBox();
            label_Nome = new Label();
            textBox_Cargo = new TextBox();
            label_Cargo = new Label();
            btn_Deletar = new Button();
            label_ID = new Label();
            btn_Atualizar = new Button();
            btn_Inserir = new Button();
            dgv_Resultados = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            tabControl1.SuspendLayout();
            SQL.SuspendLayout();
            jsoneapi.SuspendLayout();
            cadastro.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_Resultados).BeginInit();
            SuspendLayout();
            // 
            // Btn_Conectar
            // 
            Btn_Conectar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Btn_Conectar.Cursor = Cursors.Hand;
            Btn_Conectar.FlatAppearance.BorderSize = 0;
            Btn_Conectar.Font = new Font("Segoe UI", 10.8F);
            Btn_Conectar.Location = new Point(683, 2);
            Btn_Conectar.Name = "Btn_Conectar";
            Btn_Conectar.Size = new Size(112, 33);
            Btn_Conectar.TabIndex = 0;
            Btn_Conectar.Text = "Conectar";
            Btn_Conectar.UseVisualStyleBackColor = true;
            Btn_Conectar.Click += Btn_Conectar_Click;
            // 
            // textBox_Nome_Data_Base
            // 
            textBox_Nome_Data_Base.BorderStyle = BorderStyle.FixedSingle;
            textBox_Nome_Data_Base.Font = new Font("Segoe UI", 10.8F);
            textBox_Nome_Data_Base.Location = new Point(167, 3);
            textBox_Nome_Data_Base.Name = "textBox_Nome_Data_Base";
            textBox_Nome_Data_Base.Size = new Size(155, 31);
            textBox_Nome_Data_Base.TabIndex = 1;
            textBox_Nome_Data_Base.Text = "Nome do Banco";
            // 
            // textBox_User
            // 
            textBox_User.BorderStyle = BorderStyle.FixedSingle;
            textBox_User.Font = new Font("Segoe UI", 10.8F);
            textBox_User.Location = new Point(325, 3);
            textBox_User.Name = "textBox_User";
            textBox_User.Size = new Size(155, 31);
            textBox_User.TabIndex = 2;
            textBox_User.Text = "Usuário";
            textBox_User.TextChanged += textBox_User_TextChanged;
            // 
            // textBox_Senha_Banco
            // 
            textBox_Senha_Banco.BorderStyle = BorderStyle.FixedSingle;
            textBox_Senha_Banco.Font = new Font("Segoe UI", 10.8F);
            textBox_Senha_Banco.Location = new Point(486, 3);
            textBox_Senha_Banco.Name = "textBox_Senha_Banco";
            textBox_Senha_Banco.PasswordChar = '*';
            textBox_Senha_Banco.Size = new Size(155, 31);
            textBox_Senha_Banco.TabIndex = 3;
            textBox_Senha_Banco.Text = "Senha";
            // 
            // textBox_Query
            // 
            textBox_Query.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox_Query.Location = new Point(3, 3);
            textBox_Query.Multiline = true;
            textBox_Query.Name = "textBox_Query";
            textBox_Query.Size = new Size(786, 275);
            textBox_Query.TabIndex = 5;
            // 
            // Btn_Executar
            // 
            Btn_Executar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Btn_Executar.Location = new Point(3, 284);
            Btn_Executar.Name = "Btn_Executar";
            Btn_Executar.Size = new Size(120, 29);
            Btn_Executar.TabIndex = 6;
            Btn_Executar.Text = "Executar Query";
            Btn_Executar.UseVisualStyleBackColor = true;
            Btn_Executar.Click += Btn_Executar_Click;
            // 
            // btn_Exportar_XML
            // 
            btn_Exportar_XML.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btn_Exportar_XML.Location = new Point(552, 284);
            btn_Exportar_XML.Name = "btn_Exportar_XML";
            btn_Exportar_XML.Size = new Size(114, 29);
            btn_Exportar_XML.TabIndex = 8;
            btn_Exportar_XML.Text = "Exportar XML";
            btn_Exportar_XML.UseVisualStyleBackColor = true;
            btn_Exportar_XML.Click += btn_Exportar_XML_Click;
            // 
            // btn_Importar_XML
            // 
            btn_Importar_XML.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btn_Importar_XML.Location = new Point(672, 284);
            btn_Importar_XML.Name = "btn_Importar_XML";
            btn_Importar_XML.Size = new Size(114, 29);
            btn_Importar_XML.TabIndex = 9;
            btn_Importar_XML.Text = "Importar XML";
            btn_Importar_XML.UseVisualStyleBackColor = true;
            btn_Importar_XML.Click += btn_Importar_XML_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gainsboro;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(comboBox_Host);
            panel1.Controls.Add(textBox_Nome_Data_Base);
            panel1.Controls.Add(textBox_User);
            panel1.Controls.Add(textBox_Senha_Banco);
            panel1.Controls.Add(Btn_Conectar);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 40);
            panel1.TabIndex = 27;
            // 
            // comboBox_Host
            // 
            comboBox_Host.FlatStyle = FlatStyle.Popup;
            comboBox_Host.Font = new Font("Segoe UI", 10.8F);
            comboBox_Host.FormattingEnabled = true;
            comboBox_Host.Items.AddRange(new object[] { "localhost" });
            comboBox_Host.Location = new Point(6, 2);
            comboBox_Host.Name = "comboBox_Host";
            comboBox_Host.Size = new Size(155, 33);
            comboBox_Host.TabIndex = 4;
            comboBox_Host.Text = "Host";
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 40);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(tabControl1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dgv_Resultados);
            splitContainer1.Size = new Size(800, 410);
            splitContainer1.SplitterDistance = 349;
            splitContainer1.TabIndex = 29;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(SQL);
            tabControl1.Controls.Add(jsoneapi);
            tabControl1.Controls.Add(cadastro);
            tabControl1.Cursor = Cursors.Hand;
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(800, 349);
            tabControl1.TabIndex = 27;
            // 
            // SQL
            // 
            SQL.Controls.Add(btn_Select_AUT);
            SQL.Controls.Add(btn_Inserir_Aut);
            SQL.Controls.Add(btn_Atualizar_Aut);
            SQL.Controls.Add(btn_Deletar_Aut);
            SQL.Controls.Add(textBox_Query);
            SQL.Controls.Add(Btn_Executar);
            SQL.Controls.Add(btn_Importar_XML);
            SQL.Controls.Add(btn_Exportar_XML);
            SQL.Location = new Point(4, 29);
            SQL.Name = "SQL";
            SQL.Padding = new Padding(3);
            SQL.Size = new Size(792, 316);
            SQL.TabIndex = 0;
            SQL.Text = "SQL";
            SQL.UseVisualStyleBackColor = true;
            // 
            // btn_Select_AUT
            // 
            btn_Select_AUT.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btn_Select_AUT.Location = new Point(152, 284);
            btn_Select_AUT.Name = "btn_Select_AUT";
            btn_Select_AUT.Size = new Size(94, 29);
            btn_Select_AUT.TabIndex = 13;
            btn_Select_AUT.Text = "Select";
            btn_Select_AUT.UseVisualStyleBackColor = true;
            btn_Select_AUT.Click += btn_Select_AUT_Click;
            // 
            // btn_Inserir_Aut
            // 
            btn_Inserir_Aut.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btn_Inserir_Aut.Location = new Point(252, 284);
            btn_Inserir_Aut.Name = "btn_Inserir_Aut";
            btn_Inserir_Aut.Size = new Size(94, 29);
            btn_Inserir_Aut.TabIndex = 12;
            btn_Inserir_Aut.Text = "Inserir";
            btn_Inserir_Aut.UseVisualStyleBackColor = true;
            btn_Inserir_Aut.Click += btn_Inserir_Aut_Click;
            // 
            // btn_Atualizar_Aut
            // 
            btn_Atualizar_Aut.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btn_Atualizar_Aut.Location = new Point(352, 284);
            btn_Atualizar_Aut.Name = "btn_Atualizar_Aut";
            btn_Atualizar_Aut.Size = new Size(94, 29);
            btn_Atualizar_Aut.TabIndex = 11;
            btn_Atualizar_Aut.Text = "Atualizar";
            btn_Atualizar_Aut.UseVisualStyleBackColor = true;
            btn_Atualizar_Aut.Click += btn_Atualizar_Aut_Click;
            // 
            // btn_Deletar_Aut
            // 
            btn_Deletar_Aut.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btn_Deletar_Aut.Location = new Point(452, 284);
            btn_Deletar_Aut.Name = "btn_Deletar_Aut";
            btn_Deletar_Aut.Size = new Size(94, 29);
            btn_Deletar_Aut.TabIndex = 10;
            btn_Deletar_Aut.Text = "Deletar";
            btn_Deletar_Aut.UseVisualStyleBackColor = true;
            btn_Deletar_Aut.Click += btn_Deletar_Aut_Click;
            // 
            // jsoneapi
            // 
            jsoneapi.Controls.Add(textBox_Json_Input);
            jsoneapi.Controls.Add(btn_Salvar_Json);
            jsoneapi.Controls.Add(Btn_BuscarApi);
            jsoneapi.Controls.Add(textBox_ApiUrl);
            jsoneapi.Location = new Point(4, 29);
            jsoneapi.Name = "jsoneapi";
            jsoneapi.Padding = new Padding(3);
            jsoneapi.Size = new Size(792, 316);
            jsoneapi.TabIndex = 1;
            jsoneapi.Text = "JSON/API";
            jsoneapi.UseVisualStyleBackColor = true;
            // 
            // textBox_Json_Input
            // 
            textBox_Json_Input.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox_Json_Input.Location = new Point(3, 3);
            textBox_Json_Input.Multiline = true;
            textBox_Json_Input.Name = "textBox_Json_Input";
            textBox_Json_Input.Size = new Size(786, 243);
            textBox_Json_Input.TabIndex = 27;
            textBox_Json_Input.Text = "Json";
            // 
            // btn_Salvar_Json
            // 
            btn_Salvar_Json.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btn_Salvar_Json.Location = new Point(8, 253);
            btn_Salvar_Json.Name = "btn_Salvar_Json";
            btn_Salvar_Json.Size = new Size(114, 29);
            btn_Salvar_Json.TabIndex = 28;
            btn_Salvar_Json.Text = "Salvar Json";
            btn_Salvar_Json.UseVisualStyleBackColor = true;
            btn_Salvar_Json.Click += btn_Salvar_Json_Click_1;
            // 
            // Btn_BuscarApi
            // 
            Btn_BuscarApi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Btn_BuscarApi.Location = new Point(128, 253);
            Btn_BuscarApi.Name = "Btn_BuscarApi";
            Btn_BuscarApi.Size = new Size(114, 29);
            Btn_BuscarApi.TabIndex = 30;
            Btn_BuscarApi.Text = "Buscar API";
            Btn_BuscarApi.UseVisualStyleBackColor = true;
            Btn_BuscarApi.Click += Btn_BuscarApi_Click_2;
            // 
            // textBox_ApiUrl
            // 
            textBox_ApiUrl.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox_ApiUrl.Location = new Point(3, 286);
            textBox_ApiUrl.Name = "textBox_ApiUrl";
            textBox_ApiUrl.Size = new Size(781, 27);
            textBox_ApiUrl.TabIndex = 29;
            textBox_ApiUrl.Text = "URL da API:";
            // 
            // cadastro
            // 
            cadastro.Controls.Add(panel2);
            cadastro.Location = new Point(4, 29);
            cadastro.Name = "cadastro";
            cadastro.Size = new Size(792, 316);
            cadastro.TabIndex = 2;
            cadastro.Text = "Cadastro ";
            cadastro.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.BackColor = Color.DimGray;
            panel2.Controls.Add(textBox_ID);
            panel2.Controls.Add(label_Funcionarios);
            panel2.Controls.Add(textBox_Nome);
            panel2.Controls.Add(label_Nome);
            panel2.Controls.Add(textBox_Cargo);
            panel2.Controls.Add(label_Cargo);
            panel2.Controls.Add(btn_Deletar);
            panel2.Controls.Add(label_ID);
            panel2.Controls.Add(btn_Atualizar);
            panel2.Controls.Add(btn_Inserir);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(208, 316);
            panel2.TabIndex = 34;
            // 
            // textBox_ID
            // 
            textBox_ID.Location = new Point(67, 50);
            textBox_ID.Name = "textBox_ID";
            textBox_ID.Size = new Size(125, 27);
            textBox_ID.TabIndex = 28;
            textBox_ID.Text = "ID";
            textBox_ID.TextChanged += textBox_ID_TextChanged;
            // 
            // label_Funcionarios
            // 
            label_Funcionarios.AutoSize = true;
            label_Funcionarios.Location = new Point(53, 14);
            label_Funcionarios.Name = "label_Funcionarios";
            label_Funcionarios.Size = new Size(92, 20);
            label_Funcionarios.TabIndex = 0;
            label_Funcionarios.Text = "Funcionarios";
            // 
            // textBox_Nome
            // 
            textBox_Nome.Location = new Point(67, 83);
            textBox_Nome.Name = "textBox_Nome";
            textBox_Nome.Size = new Size(125, 27);
            textBox_Nome.TabIndex = 29;
            textBox_Nome.Text = "Nome";
            // 
            // label_Nome
            // 
            label_Nome.AutoSize = true;
            label_Nome.Location = new Point(14, 85);
            label_Nome.Name = "label_Nome";
            label_Nome.Size = new Size(50, 20);
            label_Nome.TabIndex = 33;
            label_Nome.Text = "Nome";
            // 
            // textBox_Cargo
            // 
            textBox_Cargo.Location = new Point(67, 116);
            textBox_Cargo.Name = "textBox_Cargo";
            textBox_Cargo.Size = new Size(125, 27);
            textBox_Cargo.TabIndex = 30;
            textBox_Cargo.Text = "Cargo";
            // 
            // label_Cargo
            // 
            label_Cargo.AutoSize = true;
            label_Cargo.Location = new Point(15, 116);
            label_Cargo.Name = "label_Cargo";
            label_Cargo.Size = new Size(49, 20);
            label_Cargo.TabIndex = 32;
            label_Cargo.Text = "Cargo";
            // 
            // btn_Deletar
            // 
            btn_Deletar.Cursor = Cursors.Hand;
            btn_Deletar.Location = new Point(67, 219);
            btn_Deletar.Name = "btn_Deletar";
            btn_Deletar.Size = new Size(94, 29);
            btn_Deletar.TabIndex = 27;
            btn_Deletar.Text = "Deletar";
            btn_Deletar.UseVisualStyleBackColor = true;
            btn_Deletar.Click += btn_Deletar_Click_1;
            // 
            // label_ID
            // 
            label_ID.AutoSize = true;
            label_ID.Location = new Point(14, 53);
            label_ID.Name = "label_ID";
            label_ID.Size = new Size(24, 20);
            label_ID.TabIndex = 31;
            label_ID.Text = "ID";
            // 
            // btn_Atualizar
            // 
            btn_Atualizar.Cursor = Cursors.Hand;
            btn_Atualizar.Location = new Point(67, 184);
            btn_Atualizar.Name = "btn_Atualizar";
            btn_Atualizar.Size = new Size(94, 29);
            btn_Atualizar.TabIndex = 26;
            btn_Atualizar.Text = "Atualizar";
            btn_Atualizar.UseVisualStyleBackColor = true;
            btn_Atualizar.Click += btn_Atualizar_Click_1;
            // 
            // btn_Inserir
            // 
            btn_Inserir.Cursor = Cursors.Hand;
            btn_Inserir.Location = new Point(67, 149);
            btn_Inserir.Name = "btn_Inserir";
            btn_Inserir.Size = new Size(94, 29);
            btn_Inserir.TabIndex = 25;
            btn_Inserir.Text = "Inserir";
            btn_Inserir.UseVisualStyleBackColor = true;
            btn_Inserir.Click += btn_Inserir_Click_1;
            // 
            // dgv_Resultados
            // 
            dgv_Resultados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_Resultados.Dock = DockStyle.Fill;
            dgv_Resultados.Location = new Point(0, 0);
            dgv_Resultados.Name = "dgv_Resultados";
            dgv_Resultados.RowHeadersWidth = 51;
            dgv_Resultados.Size = new Size(800, 57);
            dgv_Resultados.TabIndex = 0;
            // 
            // Data_Base_Connect
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(800, 450);
            Controls.Add(splitContainer1);
            Controls.Add(panel1);
            Name = "Data_Base_Connect";
            Text = "Form1";
            Load += Data_Base_Connect_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            SQL.ResumeLayout(false);
            SQL.PerformLayout();
            jsoneapi.ResumeLayout(false);
            jsoneapi.PerformLayout();
            cadastro.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_Resultados).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button Btn_Conectar;
        private TextBox textBox_Nome_Data_Base;
        private TextBox textBox_User;
        private TextBox textBox_Senha_Banco;
        private TextBox textBox_Query;
        private Button Btn_Executar;
        private Button btn_Exportar_XML;
        private Button btn_Importar_XML;
        private Panel panel1;
        private SplitContainer splitContainer1;
        private TabControl tabControl1;
        private TabPage SQL;
        private TabPage jsoneapi;
        private TabPage cadastro;
        private TextBox textBox_Json_Input;
        private Button btn_Salvar_Json;
        private Button Btn_BuscarApi;
        private TextBox textBox_ApiUrl;
        private Label label_Nome;
        private Label label_Cargo;
        private Label label_ID;
        private Button btn_Inserir;
        private Button btn_Atualizar;
        private Button btn_Deletar;
        private TextBox textBox_Cargo;
        private TextBox textBox_ID;
        private TextBox textBox_Nome;
        private DataGridView dgv_Resultados;
        private Panel panel2;
        private Label label_Funcionarios;
        private ComboBox comboBox_Host;
        private Button btn_Inserir_Aut;
        private Button btn_Atualizar_Aut;
        private Button btn_Deletar_Aut;
        private Button btn_Select_AUT;
    }
}
