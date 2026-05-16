namespace Ventana_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Inicio_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hola, ¿Cómo estas?");

        }

        private void Inicio_MouseMove(object sender, MouseEventArgs e)
        {
            MessageBox.Show("Me despertaste");
        }

        // aqui se detecta el enter 
        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            // KeyChar identifica la tecla presionada 
           // MessageBox.Show(" " + Convert.ToInt32 (e.KeyChar)); // aqui detecto todo lo que se guarda en e 
           
            if (Convert.ToInt32(e.KeyChar)==13)
            {
                //MessageBox.Show("Presionaste enter");
                TxtValor.Text = "Presionaste enter";
            }
            else if (Convert.ToInt32(e.KeyChar)==57)
            {
                TxtValor.Text = "Presionaste el numero 9";
            }
            else
            {
                TxtValor.Text = "Tecla no identificada";
            }


            /*if (e.KeyChar == 'a')
            {
                MessageBox.Show("Presionaste la  a minúscula");
            }
            else if (e.KeyChar== 'A')
            {
                MessageBox.Show("Presionaste la A Mayuscula");
            }

          */
        }
    }
}
