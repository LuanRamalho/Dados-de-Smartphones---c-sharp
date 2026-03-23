using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace CadastroSmartphones
{
    public class MainForm : Form
    {
        private List<Smartphone> smartphones;
        private readonly string filePath = "smartphones.json";
        private Smartphone smartphoneEmEdicao = null;

        // Declaração dos Controles
        private TextBox txtCodigo, txtVelocidade, txtArmazenamento, txtBusca;
        private ComboBox cmbFabricante, cmbNucleos;
        private Button btnCadastrar, btnEditar, btnSalvar, btnExcluir, btnBuscar;
        private DataGridView dgvSmartphones;

        public MainForm()
        {
            ConfigurarInterface();
            CarregarDados();
            AtualizarTabela();
        }

        // --- LÓGICA DE NEGÓCIO ---

        private void CarregarDados()
        {
            if (File.Exists(filePath))
            {
                try
                {
                    string json = File.ReadAllText(filePath);
                    // Adicione estas opções para ignorar maiúsculas/minúsculas
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    smartphones = JsonSerializer.Deserialize<List<Smartphone>>(json, options) ?? new List<Smartphone>();
                }
                catch (Exception)
                {
                    smartphones = new List<Smartphone>();
                }
            }
        }

        private void SalvarDados()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(smartphones, options);
            File.WriteAllText(filePath, json);
        }

        private void CadastrarSmartphone(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) || string.IsNullOrWhiteSpace(cmbFabricante.Text) ||
                string.IsNullOrWhiteSpace(txtVelocidade.Text) || string.IsNullOrWhiteSpace(cmbNucleos.Text) ||
                string.IsNullOrWhiteSpace(txtArmazenamento.Text))
            {
                MessageBox.Show("Por favor, preencha todos os campos.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var novoSmartphone = new Smartphone
            {
                Codigo = txtCodigo.Text,
                Fabricante = cmbFabricante.Text,
                Velocidade = txtVelocidade.Text,
                Nucleos = cmbNucleos.Text,
                Armazenamento = txtArmazenamento.Text
            };

            smartphones.Add(novoSmartphone);
            SalvarDados();
            AtualizarTabela();
            LimparCampos();
            MessageBox.Show("Smartphone cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void EditarSmartphone(object sender, EventArgs e)
        {
            if (dgvSmartphones.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um smartphone para editar.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Recupera a referência do objeto através da Tag da linha
            smartphoneEmEdicao = (Smartphone)dgvSmartphones.SelectedRows[0].Tag;

            txtCodigo.Text = smartphoneEmEdicao.Codigo;
            cmbFabricante.Text = smartphoneEmEdicao.Fabricante;
            txtVelocidade.Text = smartphoneEmEdicao.Velocidade;
            cmbNucleos.Text = smartphoneEmEdicao.Nucleos;
            txtArmazenamento.Text = smartphoneEmEdicao.Armazenamento;

            btnSalvar.Enabled = true;
            btnCadastrar.Enabled = false;
        }

        private void SalvarAlteracoes(object sender, EventArgs e)
        {
            if (smartphoneEmEdicao == null) return;

            smartphoneEmEdicao.Codigo = txtCodigo.Text;
            smartphoneEmEdicao.Fabricante = cmbFabricante.Text;
            smartphoneEmEdicao.Velocidade = txtVelocidade.Text;
            smartphoneEmEdicao.Nucleos = cmbNucleos.Text;
            smartphoneEmEdicao.Armazenamento = txtArmazenamento.Text;

            SalvarDados();
            AtualizarTabela();
            LimparCampos();
            MessageBox.Show("Alterações salvas com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ExcluirSmartphone(object sender, EventArgs e)
        {
            if (dgvSmartphones.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um smartphone para excluir.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var smartphoneParaExcluir = (Smartphone)dgvSmartphones.SelectedRows[0].Tag;
            smartphones.Remove(smartphoneParaExcluir);

            SalvarDados();
            AtualizarTabela();
            LimparCampos();
            MessageBox.Show("Smartphone excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BuscarSmartphone(object sender, EventArgs e)
        {
            string termoBusca = txtBusca.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(termoBusca))
            {
                var resultados = smartphones.Where(s => s.Fabricante.ToLower().Contains(termoBusca)).ToList();
                AtualizarTabela(resultados);
            }
            else
            {
                AtualizarTabela();
            }
        }

        private void AtualizarTabela(List<Smartphone> lista = null)
        {
            dgvSmartphones.Rows.Clear();
            var fonteDados = lista ?? smartphones;

            foreach (var sp in fonteDados)
            {
                int rowIndex = dgvSmartphones.Rows.Add(sp.Codigo, sp.Fabricante, sp.Velocidade, sp.Nucleos, sp.Armazenamento);
                dgvSmartphones.Rows[rowIndex].Tag = sp; // Guarda a referência do objeto na linha
            }
        }

        private void LimparCampos()
        {
            txtCodigo.Clear();
            cmbFabricante.SelectedIndex = -1;
            txtVelocidade.Clear();
            cmbNucleos.SelectedIndex = -1;
            txtArmazenamento.Clear();
            txtBusca.Clear();
            
            smartphoneEmEdicao = null;
            btnSalvar.Enabled = false;
            btnCadastrar.Enabled = true;
        }

        // --- CONSTRUÇÃO DA INTERFACE GRÁFICA ---

        private void ConfigurarInterface()
        {
            this.Text = "Cadastro de Smartphones";
            this.Size = new Size(850, 650); // Aumentei um pouco a altura total
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ColorTranslator.FromHtml("#f0f0f0");
            this.Font = new Font("Segoe UI", 10);

            // Cores
            Color bgWhite = Color.White;
            Color btnPrimary = ColorTranslator.FromHtml("#007BFF");
            Color btnSuccess = ColorTranslator.FromHtml("#28a745");
            Color btnWarning = ColorTranslator.FromHtml("#ffc107");
            Color btnDanger = ColorTranslator.FromHtml("#dc3545");

            // Painel Superior (Cadastro) - Aumentei a altura para não sufocar os botões
            Panel pnlCadastro = new Panel
            {
                BackColor = bgWhite,
                Location = new Point(20, 20),
                Size = new Size(790, 280), // De 230 para 280
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(pnlCadastro);

            int lblX = 20, inputX = 280, y = 20, espacoY = 40;

            // Inputs com Labels mais largos para evitar cortes
            string[] labels = { "Código do Smartphone:", "Fabricante:", "Velocidade do Processador (GHz):", "Núcleos do Processador:", "Armazenamento Interno (GB):" };
            
            pnlCadastro.Controls.Add(new Label { Text = labels[0], Location = new Point(lblX, y), Size = new Size(250, 25) });
            txtCodigo = new TextBox { Location = new Point(inputX, y), Width = 250 };
            pnlCadastro.Controls.Add(txtCodigo);
            y += espacoY;

            pnlCadastro.Controls.Add(new Label { Text = labels[1], Location = new Point(lblX, y), Size = new Size(250, 25) });
            cmbFabricante = new ComboBox { Location = new Point(inputX, y), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFabricante.Items.AddRange(new string[] { "Samsung", "Motorola", "Apple", "Nokia", "Sony", "Google", "Microsoft", "Xiaomi", "One Plus", "Huawei" });
            pnlCadastro.Controls.Add(cmbFabricante);
            y += espacoY;

            pnlCadastro.Controls.Add(new Label { Text = labels[2], Location = new Point(lblX, y), Size = new Size(250, 25) });
            txtVelocidade = new TextBox { Location = new Point(inputX, y), Width = 250 };
            pnlCadastro.Controls.Add(txtVelocidade);
            y += espacoY;

            pnlCadastro.Controls.Add(new Label { Text = labels[3], Location = new Point(lblX, y), Size = new Size(250, 25) });
            cmbNucleos = new ComboBox { Location = new Point(inputX, y), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbNucleos.Items.AddRange(new string[] { "8", "10", "12", "16" });
            pnlCadastro.Controls.Add(cmbNucleos);
            y += espacoY;

            pnlCadastro.Controls.Add(new Label { Text = labels[4], Location = new Point(lblX, y), Size = new Size(250, 25) });
            txtArmazenamento = new TextBox { Location = new Point(inputX, y), Width = 250 };
            pnlCadastro.Controls.Add(txtArmazenamento);

            // Botões - Agora com Y maior para ficar abaixo do último input
            int btnY = 220; 
            int btnLargura = 170; 
            int btnEspaco = 20;
            
            btnCadastrar = CriarBotao("Cadastrar", btnPrimary, Color.White, new Point(20, btnY), btnLargura);
            btnCadastrar.Click += CadastrarSmartphone;
            pnlCadastro.Controls.Add(btnCadastrar);

            btnEditar = CriarBotao("Editar", btnSuccess, Color.White, new Point(20 + btnLargura + btnEspaco, btnY), btnLargura);
            btnEditar.Click += EditarSmartphone;
            pnlCadastro.Controls.Add(btnEditar);

            btnSalvar = CriarBotao("Salvar Alterações", btnWarning, Color.Black, new Point(20 + (btnLargura + btnEspaco) * 2, btnY), btnLargura);
            btnSalvar.Click += SalvarAlteracoes;
            btnSalvar.Enabled = false;
            pnlCadastro.Controls.Add(btnSalvar);

            btnExcluir = CriarBotao("Excluir", btnDanger, Color.White, new Point(20 + (btnLargura + btnEspaco) * 3, btnY), btnLargura);
            btnExcluir.Click += ExcluirSmartphone;
            pnlCadastro.Controls.Add(btnExcluir);

            // Painel de Busca - Ajustado Y para 310 para não sobrepor
            Panel pnlBusca = new Panel { Location = new Point(20, 310), Size = new Size(790, 50) };
            this.Controls.Add(pnlBusca);

            pnlBusca.Controls.Add(new Label { Text = "Buscar pelo Fabricante:", Location = new Point(0, 15), AutoSize = true });
            txtBusca = new TextBox { Location = new Point(160, 12), Width = 300 };
            pnlBusca.Controls.Add(txtBusca);

            btnBuscar = CriarBotao("Buscar", btnPrimary, Color.White, new Point(480, 10), 100);
            btnBuscar.Click += BuscarSmartphone;
            pnlBusca.Controls.Add(btnBuscar);

            // Tabela (DataGridView) - Ajustado Y para 370
            dgvSmartphones = new DataGridView
            {
                Location = new Point(20, 370),
                Size = new Size(790, 210),
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = bgWhite,
                RowHeadersVisible = false
            };

            // Ajuste do cabeçalho para não cortar o texto
            dgvSmartphones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvSmartphones.ColumnHeadersHeight = 45; // Altura maior para o texto "Armazenamento" caber

            dgvSmartphones.Columns.Add("codigo", "Código");
            dgvSmartphones.Columns.Add("fabricante", "Fabricante");
            dgvSmartphones.Columns.Add("velocidade", "Velocidade (GHz)");
            dgvSmartphones.Columns.Add("nucleos", "Núcleos");
            dgvSmartphones.Columns.Add("armazenamento", "Armazenamento (GB)");

            this.Controls.Add(dgvSmartphones);
        }

        // Método auxiliar para criar botões com design padronizado
        private Button CriarBotao(string texto, Color corFundo, Color corTexto, Point localizacao, int largura)
        {
            return new Button
            {
                Text = texto,
                BackColor = corFundo,
                ForeColor = corTexto,
                Location = localizacao,
                Size = new Size(largura, 35),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
        }
    }
}