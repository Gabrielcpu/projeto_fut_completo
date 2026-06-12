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

        // =====================================================================
        // CAMPOS DA CLASSE
        // =====================================================================

        // Arquivo de dados das figurinhas.
        private readonly string arquivo = "figurinhas.txt";

        // Lista de países distintos extraídos do arquivo.
        private List<string> paises = new List<string>();

        // Todas as figurinhas cadastradas (cada item é um array de campos).
        private List<string[]> figurinhasCadastradas = new List<string[]>();

        // Índice da página atual no álbum (uma página = um país).
        private int paginaAlbum = 0;

        // Máximo de cards exibidos por página no álbum.
        private const int CARDS_POR_PAGINA = 20;

        // ToolTip compartilhado — campo da classe para evitar vazamento de memória.
        private readonly ToolTip toolTip = new ToolTip();

        // Array com todos os PictureBoxes do álbum (pb1 … pb20).
        private PictureBox[] picBoxes;


        // =====================================================================
        // CONSTRUTOR
        // =====================================================================

        public Form3()
        {
            InitializeComponent();
        }


        // =====================================================================
        // EVENTOS DE FORMULÁRIO
        // =====================================================================

  
        // Executado quando o formulário é carregado.
        // Inicializa o array de PictureBoxes, aplica estilo padrão e carrega a grid.
  
        private void Form3_Load_1(object sender, EventArgs e)
        {
            InicializarPictureBoxes();
            CarregarGrid();
        }


        // =====================================================================
        // EVENTOS DE CONTROLES — FILTRO / GRID
        // =====================================================================

 
        // Filtra as figurinhas na grid de acordo com nome, status Obtido e/ou Desejado.
    
        private void btnFiltrar_Click_1(object sender, EventArgs e)
        {
            AplicarFiltroGrid();
        }


        // =====================================================================
        // EVENTOS DE CONTROLES — ÁLBUM / BUSCA FÁCIL
        // =====================================================================


        // Ativa ou desativa o painel de Busca Fácil (álbum visual).
  
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBuscaSimples.Checked)
                AbrirBuscaFacil();
            else
                PBuscaFacil.Visible = false;
        }

        // Navega para a página anterior do álbum.
        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (paginaAlbum > 0)
            {
                paginaAlbum--;
                ExibirPaginaAlbum();
            }
        }

        // Navega para a próxima página do álbum.
        private void btnProximo_Click(object sender, EventArgs e)
        {
            if (paginaAlbum < TotalPaginas() - 1)
            {
                paginaAlbum++;
                ExibirPaginaAlbum();
            }
        }


        // =====================================================================
        // LÓGICA — ÁLBUM / BUSCA FÁCIL
        // =====================================================================


        // Carrega os dados do arquivo, organiza por país e exibe a primeira página do álbum.

        private void AbrirBuscaFacil()
        {
            PBuscaFacil.Visible = true;
            figurinhasCadastradas.Clear();
            paises.Clear();
            paginaAlbum = 0;

            // Se o arquivo não existe, limpa tudo e desabilita navegação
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

        // Lê o arquivo linha a linha, valida e popula <see cref="figurinhasCadastradas"/> e <see cref="paises"/>.

        private void CarregarFigurinhasDoArquivo()
        {
            foreach (string linha in File.ReadAllLines(arquivo))
            {
                if (string.IsNullOrWhiteSpace(linha)) continue;

                string[] dados = linha.Split(';');

                // Ignora linhas incompletas (precisamos de pelo menos 7 campos)
                if (dados.Length < 7) continue;

                figurinhasCadastradas.Add(dados);
            }

            // Ordena por País e depois por Nome
            figurinhasCadastradas = figurinhasCadastradas
                .OrderBy(d => d[1])   // campo [1] = País
                .ThenBy(d => d[2])    // campo [2] = Nome
                .ToList();

            // Lista de países únicos e ordenados
            paises = figurinhasCadastradas
                .Select(d => d[1])
                .Distinct()
                .OrderBy(p => p)
                .ToList();
        }

  
        // Exibe no álbum as figurinhas do país correspondente à página atual.
    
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

            // Filtra somente as figurinhas do país desta página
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

            // Habilita/desabilita botões de navegação conforme a posição
            btnAnterior.Enabled = paginaAlbum > 0;
            btnProximo.Enabled = paginaAlbum < paises.Count - 1;
        }

    
        // Tenta carregar a imagem do caminho informado.
        // Se o arquivo não existir ou falhar, desenha uma silhueta genérica.

        private void AtribuirImagemAoPictureBox(PictureBox pb, string caminho)
        {
            if (File.Exists(caminho))
            {
                try
                {
                    using (var stream = new FileStream(caminho, FileMode.Open, FileAccess.Read))
                    {
                        Image img = Image.FromStream(stream);
                        pb.Image = (Image)img.Clone(); // Clone necessário para liberar o stream
                    }
                    return;
                }
                catch
                {
                    // Se a imagem estiver corrompida, cai no fallback abaixo
                }
            }

            pb.Image = DesenharSilhueta(pb.Width, pb.Height);
        }


        // Aplica cor de fundo verde (possui) ou vermelha (não possui) ao PictureBox.

        private void AplicarCorDeStatus(PictureBox pb, bool possui)
        {
            pb.BackColor = possui
                ? Color.FromArgb(39, 174, 96)   // Verde  — figurinha obtida
                : Color.FromArgb(192, 57, 43);  // Vermelho — figurinha desejada
        }


        // Monta e atribui o texto do ToolTip com as informações da figurinha.
        
        private void AtribuirToolTip(PictureBox pb, string[] dados, bool possui)
        {
            string info =
                $"#{dados[0]}  {dados[2]}\n" +
                $"Seleção: {dados[1]}\n" +
                $"Tipo: {dados[3]}\n" +
                $"Status: {(possui ? "✔ Obtida" : "♡ Desejada")}";

            toolTip.SetToolTip(pb, info);
        }

        // Retorna o total de páginas do álbum (uma por país).
        private int TotalPaginas() => paises.Count;


        // =====================================================================
        // LÓGICA — GRID / FILTRO
        // =====================================================================


        //Carrega todas as figurinhas do arquivo na DataGridView sem filtro.
 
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

 
        // Filtra a DataGridView conforme o texto digitado e os checkboxes marcados.
   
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


        // Retorna <c>true</c> se a figurinha passa em todos os filtros ativos.
     
        private bool PassaNosFiltos(string[] dados, string nomeFiltro)
        {
            // Filtro por nome (campo [2])
            if (!string.IsNullOrWhiteSpace(nomeFiltro))
                if (!dados[2].ToLower().Contains(nomeFiltro))
                    return false;

            // Filtro "Obtida" (campo [4] == "True")
            if (chkFiltroObtido.Checked && dados[4] != "sim")
                return false;

            // Filtro "Desejada" (campo [5] == "True")
            if (chkFiltroDesejado.Checked && dados[5] != "sim")
                return false;

            return true;
        }


        // =====================================================================
        // HELPERS — PICTURE BOXES
        // =====================================================================


        // Popula o array <see cref="picBoxes"/> e aplica o estilo padrão a cada um.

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


        // Remove imagens e restaura a cor padrão de todos os PictureBoxes.

        private void LimparPictureBoxes()
        {
            if (picBoxes == null) return;

            foreach (PictureBox pb in picBoxes)
            {
                pb.Image = null;
                pb.BackColor = Color.FromArgb(20, 50, 110);
            }
        }

        // Gera um bitmap com silhueta genérica de jogador para usar como placeholder.
     
        private Image DesenharSilhueta(int largura, int altura)
        {
            // Garante dimensões mínimas para não gerar bitmap inválido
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

                    // Cabeça
                    g.FillEllipse(pincel, centroX - raio, (int)(altura * 0.15), raio * 2, raio * 2);

                    // Corpo
                    g.FillEllipse(pincel, centroX - raio * 2, (int)(altura * 0.38), raio * 4, (int)(altura * 0.42));
                }
            }

            return bmp;
        }


        // =====================================================================
        // EVENTOS VAZIOS (gerados pelo designer — mantidos para compatibilidade)
        // =====================================================================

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

     

       
    }
}