using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManipulacaoDePictureBox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            lblDia.Text = DateTime.Now.Day.ToString();
        }


        private void BtnVerificar_Click(object sender, EventArgs e)
        {


            if (txbTemperatura.Text == "")
            {
                MessageBox.Show("Digite a temperatura", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                double temperatura = double.Parse(txbTemperatura.Text);

                if (temperatura <= 15)
                {
                    pibFoto.Image = Properties.Resources.EmojiFrio;
                    lblDia.Text = $"esta muito frio {temperatura}";
                }
                else if (temperatura < 30)
                {
                    pibFoto.Image = Properties.Resources.ClimaAgradavel;
                    lblDia.Text = $"esta um clima agradavel {temperatura}";
                }
                else if (temperatura >= 30)
                {
                    pibFoto.Image = Properties.Resources.EmojiCalor;
                    lblDia.Text = $"esta muito calor {temperatura}";
                }
            }
        }
    }
}
