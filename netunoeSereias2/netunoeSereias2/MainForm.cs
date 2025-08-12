/*
 * Criado por SharpDevelop.
 * Usuário: aluno
 * Data: 03/06/2025
 * Hora: 21:35
 * 
 * Para alterar este modelo use Ferramentas | Opções | Codificação | Editar Cabeçalhos Padrão.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace netunoeSereias2
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		void Button1Click(object sender, EventArgs e)
		{
			//Coleta de dados
			double altura = double.Parse(textBox1.Text);
			double largura = double.Parse(textBox2.Text);
			double comprimento = double.Parse(textBox3.Text);
			
			//Processamento inicial de dados e valor adicional
			double volume = altura * largura * comprimento;
			double valorsemadd = (57.99 * volume) + 450;
			double valoradd;
			addtxt.Text = "R$ 0,00";
			double valorcomadd = valorsemadd;
			valorantesdoimpostotxt.Text = valorsemadd.ToString("C");
			
			//Condições para aplicação do valor adicional
			if (volume > 50 && volume <= 100)
			{	
				 valoradd = (0.2 * 57.99) ;
				 valorcomadd = valorsemadd + valoradd;
				addtxt.Text = valoradd.ToString("C");
				valorantesdoimpostotxt.Text = valorcomadd.ToString("C");
			}
			else if (volume > 100 && volume <= 250)
			{	
				 valoradd = (0.4 * 57.99) ;
				 valorcomadd = valorsemadd + valoradd;
				addtxt.Text = valoradd.ToString("C");
				valorantesdoimpostotxt.Text = valorcomadd.ToString("C");
			}
			else if (volume > 250)
			{	
				valoradd = (0.6 * 57.99) ;
				valorcomadd = valorsemadd + valoradd;
				addtxt.Text = valoradd.ToString("C");
				valorantesdoimpostotxt.Text = valorcomadd.ToString("C");
			}
			
			//Cálculo do imposto e do valor final
			double imposto = 0.22 * valorcomadd;
			impostotxt.Text = imposto.ToString("C");
			double valorfinal = valorcomadd + imposto;
			
			//Exibir na tela (final)
			volumetxt.Text = volume.ToString();
			valorsemaddtxt.Text = valorsemadd.ToString("C");
			valorfinaltxt.Text = valorfinal.ToString("C");
			
		}
	}
}
