using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Appcadastro_fut
{
    public partial class Form3 : Form
    {

        private string CodigoSelecionado()
        {
            if (dgvLista.CurrentRow == null)
                return "";

            return dgvLista.CurrentRow.Cells[0].Value.ToString();
        }

        private readonly string arquivo = "figurinhas.txt";

        private List<string> paises = new List<string>();

        private List<string[]> figurinhasCadastradas = new List<string[]>();

        private int paginaAlbum = 0;

        private const int CARDS_POR_PAGINA = 20;

        private readonly ToolTip toolTip = new ToolTip();

        private PictureBox[] picBoxes;

        public Form3()
        {
            InitializeComponent();
        }
  
        private void Form3_Load_1(object sender, EventArgs e)
        {
            InicializarPictureBoxes();
            CarregarGrid();
        }

        private void btnFiltrar_Click_1(object sender, EventArgs e)
        {
            AplicarFiltroGrid();
        }

  
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBuscaSimples.Checked)
                AbrirBuscaFacil();
            else
                PBuscaFacil.Visible = false;
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (paginaAlbum > 0)
            {
                paginaAlbum--;
                ExibirPaginaAlbum();
            }
        }

        private void btnProximo_Click(object sender, EventArgs e)
        {
            if (paginaAlbum < TotalPaginas() - 1)
            {
                paginaAlbum++;
                ExibirPaginaAlbum();
            }
        }

        private void AbrirBuscaFacil()
        {
            PBuscaFacil.Visible = true;
            figurinhasCadastradas.Clear();
            paises.Clear();
            paginaAlbum = 0;

            if (!File.Exists(arquivo))
            {
                LimparPictureBoxes();
                txbPais.Text = "";
                btnAnterior.Enabled = false;
                btnProximo.Enabled = false;
                return;
            }

            CarregarFigurinhasDoArquivo();
            ExibirPaginaAlbum();
        }


        private void CarregarFigurinhasDoArquivo()
        {
            foreach (string linha in File.ReadAllLines(arquivo))
            {
                if (string.IsNullOrWhiteSpace(linha)) continue;

                string[] dados = linha.Split(';');

                if (dados.Length < 7) continue;

                figurinhasCadastradas.Add(dados);
            }

            figurinhasCadastradas = figurinhasCadastradas
                .OrderBy(d => d[1])   
                .ThenBy(d => d[2])    
                .ToList();

           
            paises = figurinhasCadastradas
                .Select(d => d[1])
                .Distinct()
                .OrderBy(p => p)
                .ToList();
        }

  
    
        private void ExibirPaginaAlbum()
        {
            if (picBoxes == null) return;

            LimparPictureBoxes();

            if (paises.Count == 0)
            {
                txbPais.Text = "";
                btnAnterior.Enabled = false;
                btnProximo.Enabled = false;
                return;
            }

            string paisAtual = paises[paginaAlbum];
            txbPais.Text = paisAtual;

            var figurinhasDoPais = figurinhasCadastradas
                .Where(d => d[1] == paisAtual)
                .ToList();

            for (int i = 0; i < picBoxes.Length; i++)
            {
                if (i >= figurinhasDoPais.Count) break;

                string[] dados = figurinhasDoPais[i];
                PictureBox pb = picBoxes[i];
                string caminho = dados[6];
                bool possui = dados[4].Equals("True", StringComparison.OrdinalIgnoreCase);

                AtribuirImagemAoPictureBox(pb, caminho);
                AplicarCorDeStatus(pb, possui);
                AtribuirToolTip(pb, dados, possui);
            }

            btnAnterior.Enabled = paginaAlbum > 0;
            btnProximo.Enabled = paginaAlbum < paises.Count - 1;
        }

        private void AtribuirImagemAoPictureBox(PictureBox pb, string caminho)
        {
            if (File.Exists(caminho))
            {
                try
                {
                    using (var stream = new FileStream(caminho, FileMode.Open, FileAccess.Read))
                    {
                        Image img = Image.FromStream(stream);
                        pb.Image = (Image)img.Clone();
                    }
                    return;
                }
                catch
                {
                    
                }
            }

            pb.Image = DesenharSilhueta(pb.Width, pb.Height);
        }



        private void AplicarCorDeStatus(PictureBox pb, bool possui)
        {
            pb.BackColor = possui
                ? Color.FromArgb(39, 174, 96)   
                : Color.FromArgb(192, 57, 43);  
        }


        
        private void AtribuirToolTip(PictureBox pb, string[] dados, bool possui)
        {
            string info =
                $"#{dados[0]}  {dados[2]}\n" +
                $"Seleção: {dados[1]}\n" +
                $"Tipo: {dados[3]}\n" +
                $"Status: {(possui ? "✔ Obtida" : "♡ Desejada")}";

            toolTip.SetToolTip(pb, info);
        }

        private int TotalPaginas() => paises.Count;

 
        private void CarregarGrid()
        {
            dgvLista.Rows.Clear();

            if (!File.Exists(arquivo)) return;

            foreach (string linha in File.ReadAllLines(arquivo))
            {
                string[] dados = linha.Split(';');

                if (dados.Length < 7) continue;

                string obtido = dados[4] == "True" ? "Sim" : "Não";
                string desejado = dados[5] == "True" ? "Sim" : "Não";

                dgvLista.Rows.Add(
                    dados[0],
                    dados[1],
                    dados[2],
                    dados[3],
                    obtido,
                    desejado
                );
            }
        }

 
   
        private void AplicarFiltroGrid()
        {
            dgvLista.Rows.Clear();

            if (!File.Exists(arquivo)) return;

            string nomeFiltro = txtFiltroNome.Text.ToLower();

            foreach (string linha in File.ReadAllLines(arquivo))
            {
                string[] dados = linha.Split(';');

                if (dados.Length < 7) continue;

                if (!PassaNosFiltos(dados, nomeFiltro)) continue;

                dgvLista.Rows.Add(dados[0], dados[1], dados[2], dados[3], dados[4], dados[5]);
            }
        }


     
        private bool PassaNosFiltos(string[] dados, string nomeFiltro)
        {
            if (!string.IsNullOrWhiteSpace(nomeFiltro))
                if (!dados[2].ToLower().Contains(nomeFiltro))
                    return false;

            if (chkFiltroObtido.Checked &&
                !dados[4].Equals("True", StringComparison.OrdinalIgnoreCase))
                return false;

            if (chkFiltroDesejado.Checked &&
                !dados[5].Equals("True", StringComparison.OrdinalIgnoreCase))
                return false;

            return true;
        }
        private void InicializarPictureBoxes()
        {
            picBoxes = new PictureBox[]
            {
                pb1,  pb2,  pb3,  pb4,  pb5,
                pb6,  pb7,  pb8,  pb9,  pb10,
                pb11, pb12, pb13, pb14, pb15,
                pb16, pb17, pb18, pb19, pb20
            };

            foreach (PictureBox pb in picBoxes)
            {
                pb.SizeMode = PictureBoxSizeMode.Zoom;
                pb.BackColor = Color.FromArgb(20, 50, 110);
                pb.BorderStyle = BorderStyle.FixedSingle;
            }
        }



        private void LimparPictureBoxes()
        {
            if (picBoxes == null) return;

            foreach (PictureBox pb in picBoxes)
            {
                pb.Image = null;
                pb.BackColor = Color.FromArgb(20, 50, 110);
            }
        }

     
        private Image DesenharSilhueta(int largura, int altura)
        {
            if (largura <= 0) largura = 60;
            if (altura <= 0) altura = 80;

            Bitmap bmp = new Bitmap(largura, altura);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(30, 60, 120));

                using (var pincel = new SolidBrush(Color.FromArgb(100, 130, 180)))
                {
                    int centroX = largura / 2;
                    int raio = largura / 6;

                    g.FillEllipse(pincel, centroX - raio, (int)(altura * 0.15), raio * 2, raio * 2);

                    g.FillEllipse(pincel, centroX - raio * 2, (int)(altura * 0.38), raio * 4, (int)(altura * 0.42));
                }
            }

            return bmp;
        }

        private void label3_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void pictureBox4_Click(object sender, EventArgs e) { }
        private void pictureBox5_Click(object sender, EventArgs e) { }
        private void pictureBox11_Click(object sender, EventArgs e) { }
        private void pictureBox4_Click_1(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }

        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void btnObtido_Click(object sender, EventArgs e)
        {
            string codigo = CodigoSelecionado();

            if (codigo == "")
            {
                MessageBox.Show("Selecione uma figurinha.");
                return;
            }

            List<string> linhas = File.ReadAllLines(arquivo).ToList();

            for (int i = 0; i < linhas.Count; i++)
            {
                string[] dados = linhas[i].Split(';');

                if (dados[0] == codigo)
                {
                    if (dados[4] != "True")
                    {
                        dados[4] = "True";
                        dados[5] = "False";
                    }
                    else
                    {
                        dados[4] = "False";
                    }

                    linhas[i] = string.Join(";", dados);
                    break;
                }
            }

            File.WriteAllLines(arquivo, linhas);

            CarregarGrid();
        }

        private void btnDesejado_Click(object sender, EventArgs e)
        {

            string codigo = CodigoSelecionado();

            if (codigo == "")
                return;

            List<string> linhas = File.ReadAllLines(arquivo).ToList();

            for (int i = 0; i < linhas.Count; i++)
            {
                string[] dados = linhas[i].Split(';');

                if (dados[0] == codigo)
                {
                    if (dados[5] != "True")
                    {
                        dados[5] = "True";
                        dados[4] = "False";
                    }
                    else
                    {
                        dados[5] = "False";
                    }

                    linhas[i] = string.Join(";", dados);
                    break;
                }
            }

            File.WriteAllLines(arquivo, linhas);

            CarregarGrid();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            string codigo = CodigoSelecionado();

            if (codigo == "")
                return;

            DialogResult resp = MessageBox.Show(
                "Deseja excluir a figurinha?",
                "Confirmação",
                MessageBoxButtons.YesNo);

            if (resp != DialogResult.Yes)
                return;

            List<string> linhas = File.ReadAllLines(arquivo).ToList();

            linhas.RemoveAll(x => x.Split(';')[0] == codigo);

            File.WriteAllLines(arquivo, linhas);

            CarregarGrid();
        }

        private void chkFiltroObtido_CheckedChanged(object sender, EventArgs e)
        {
            AplicarFiltroGrid();
        }
        

        private void chkFiltroDesejado_CheckedChanged(object sender, EventArgs e)
        {
            AplicarFiltroGrid();
        }
    }
}