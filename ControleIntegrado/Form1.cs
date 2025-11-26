using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.ComponentModel;
using System.Text;
using System.Threading.Tasks;

namespace ControleIntegrado
{

    public partial class Form1 : Form
    {
        

        private DalHelper dbconf = new DalHelper();
        private bool modoEdicao = false;

        public Form1()
        {
            InitializeComponent();
            ConfigurarDataGridView();
            LimparFormulario();
            AtualizarTudo();
        }


        private void AtualizarTudo()
        {
            AtualizarDataGridView();
            AtualizarSaldo();
            AtualizarComboIDs();
        }

        private void ConfigurarDataGridView()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Id", DataPropertyName = "Id", HeaderText = "ID" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Descricao", DataPropertyName = "Descricao", HeaderText = "Descrição", Width = 200 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Valor", DataPropertyName = "Valor", HeaderText = "Valor", DefaultCellStyle = { Format = "C2" } });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Data", DataPropertyName = "Data", HeaderText = "Data", DefaultCellStyle = { Format = "dd/MM/yyyy" } });
        }

        private void AtualizarDataGridView()
        {
            List<ItemLancamento> lista = dbconf.GetLancamentos();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = lista.OrderBy(item => item.Id).ToList();
        }

        private void AtualizarSaldo()
        {
            decimal saldoTotal = dbconf.GetSaldoTotal();
            Saldo.Text = saldoTotal.ToString("C", CultureInfo.CurrentCulture);
        }

        private void AtualizarComboIDs()
        {
            List<ItemLancamento> lista = dbconf.GetLancamentos();
            IDEscolha.DataSource = null;
            IDEscolha.DataSource = lista.OrderBy(item => item.Id).ToList();
            IDEscolha.DisplayMember = "Id";
            IDEscolha.ValueMember = "Id";
            IDEscolha.SelectedItem = null;
        }

        private void LimparFormulario()
        {
            txtDesc.Text = "";
            txtVal.Text = "";
            datepicker.Value = DateTime.Now;
            modoEdicao = false;
            label5.Text = "Novo";

            AtualizarEstadoBotoes();
        }

        private void AtualizarEstadoBotoes()
        {
            delbtn.Enabled = modoEdicao;
        }

        private void CarregarItemParaEdicao(int id)
        {
            ItemLancamento item = dbconf.GetLancamentoPorId(id);
            if (item == null)
            {
                MessageBox.Show("Item não encontrado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LimparFormulario();
                return;
            }

            txtDesc.Text = item.Descricao;
            txtVal.Text = item.Valor.ToString("F2");
            datepicker.Value = item.Data;
            label5.Text = item.Id.ToString();

            modoEdicao = true;
            AtualizarEstadoBotoes();
        }

        private void Saldo_Click(object sender, EventArgs e)
        {
            AtualizarSaldo();
        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDesc.Text))
            {
                MessageBox.Show("A descrição não pode estar em branco.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtVal.Text, NumberStyles.Currency, CultureInfo.CurrentCulture, out decimal valor) &&
                !decimal.TryParse(txtVal.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out valor))
            {
                MessageBox.Show("Valor invalido. Insira um número", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ItemLancamento item = new ItemLancamento
            {
                Descricao = txtDesc.Text,
                Valor = valor,
                Data = datepicker.Value
            };


            if (modoEdicao)
            {
                item.Id = int.Parse(label5.Text);
                dbconf.UpdateLancamento(item);
            }
            else
            {
                dbconf.AddLancamento(item);
            }

            AtualizarTudo();
            LimparFormulario();
        }

        private void delbtn_Click(object sender, EventArgs e)
        {
            if (!modoEdicao) return;

            if (MessageBox.Show("Deseja deletar este item?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            int id = int.Parse(label5.Text);
            dbconf.DeleteLancamento(id);

            AtualizarTudo();
            LimparFormulario();
        }

        private void attbtn_Click(object sender, EventArgs e)
        {
            AtualizarTudo();
            MessageBox.Show("Dados atualizados", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void IDEscolha_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void edtbutton_Click(object sender, EventArgs e)
        {
            if (IDEscolha.SelectedItem == null)
            {
                MessageBox.Show("selecione um ID da lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ItemLancamento itemSelecionado = (ItemLancamento)IDEscolha.SelectedItem;
            CarregarItemParaEdicao(itemSelecionado.Id);
        }

        private void label5_Click(object sender, EventArgs e)
        {
            if (modoEdicao)
            {
                LimparFormulario();
                MessageBox.Show("Modo de edição cancelado.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}