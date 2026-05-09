//Examen Parcial 2 - Conversor de Monedas
//Nombre: Heloisa del Carmen Murillo Márquez
//Grado: 4° "A"
//Fecha: 08 de Mayo de 2026
//Lenguajes de Programacion 4

namespace Parcial_2_Convensor_de_monedas
{
    public partial class Form1 : Form
    {
        private ComboBox cmbMonedas;
        private TextBox textBox1;
        private Label lblMoneda;
        private Label lblMonto;
        private GroupBox groupBox1;
        private Button btnCalcular;
        private PictureBox picBanderaOrigen;
        private PictureBox picBillete;

        public Form1()
        {
            InitializeComponent();

            //Se asigna el evento Click del botón "Calcular" al método BtnCalcular_Click
            btnCalcular.Click += BtnCalcular_Click;

            // Se asigna el evento SelectedIndexChanged del ComboBox de monedas al método CmbMonedas_SelectedIndexChanged
            cmbMonedas.SelectedIndexChanged += CmbMonedas_SelectedIndexChanged;
        }

        //Método para mostrar la banderita correspondiente a la moneda seleccionada por el usuario en el ComboBox de monedas
        private void CmbMonedas_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Se verifica que el usuario haya seleccionado una moneda en el ComboBox
            //antes de intentar mostrar la bandera correspondiente
            if (cmbMonedas.SelectedIndex == -1) return;
            //Se obtiene la moneda seleccionada por el usuario en el ComboBox y se almacena en la variable "seleccion"
            string seleccion = cmbMonedas.SelectedItem.ToString();

            // Validamos cuál moneda se seleccionó y asignamos la bandera de los Recursos
            //Banderitas de Estados Unidos para USD, de México para MXN, de Canadá para CAD, de Europa para EUR y de Japón para JPY
            //Billetitos de dólar para USD, de peso para MXN, de dólar canadiense para CAD, de euro para EUR y de yen para JPY
            if (seleccion.StartsWith("USD"))
            {
                picBanderaOrigen.Image = Properties.Resources.bandera_estados_unidos;
                picBillete.Image = Properties.Resources.billete_dolar;
            }
            else if (seleccion.StartsWith("MXN"))
            {
                picBanderaOrigen.Image = Properties.Resources.bandera_mexico;
                picBillete.Image = Properties.Resources.billete_peso;
            }
            else if (seleccion.StartsWith("CAD"))
            {
                picBanderaOrigen.Image = Properties.Resources.bandera_canada;
                picBillete.Image = Properties.Resources.billete_dolar_canadiense;
            }
            else if (seleccion.StartsWith("EUR"))
            {
                picBanderaOrigen.Image = Properties.Resources.bandera_europa;
                picBillete.Image = Properties.Resources.billete_euro;
            }
            else if (seleccion.StartsWith("JPY"))
            {
                picBanderaOrigen.Image = Properties.Resources.bandera_japon;
                picBillete.Image = Properties.Resources.billete_yen;
            }
        }

        //El método BtnCalcular_Click se encarga de realizar la conversión de
        //monedas cuando el usuario hace clic en el botón "Calcular"
        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            //Se verifica que el campo de monto no esté vacío y que contenga un valor numérico válido
            if (string.IsNullOrWhiteSpace(textBox1.Text) || !double.TryParse(textBox1.Text, out double monto))
            {
                MessageBox.Show("Por favor, ingrese un monto válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Se comprueba que el usuario haya seleccionado una moneda en el ComboBox
            if (cmbMonedas.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una moneda.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Se obtiene la moneda de origen seleccionada por el usuario en el ComboBox
            string monedaOrigen = cmbMonedas.SelectedItem.ToString();

            // Se  realiza una instancia el Form2, pasando la moneda de origen como
            // parámetro para que el usuario pueda seleccionar las monedas de destino
            Form2 f2 = new Form2(monedaOrigen);

            if (f2.ShowDialog() == DialogResult.OK)
            {
                //Se limpian los resultados anteriores para evitar mostrar resultados duplicados en el GroupBox
                LimpiarResultados();

                int posY = 35;

                //Se eligen las monedas de destino seleccionadas por el usuario en el Form2 y
                //se realizan las conversiones correspondientes
                foreach (var item in f2.ListaOpciones.CheckedItems)
                {
                    string monedaDestino = item.ToString();

                    // Se define la unidad de conversión (conversion) y el símbolo de la moneda destino
                    double conversion = 1;
                    string simbolo = "$";

                    //Convirtiendo de dólar estadounidense (USD) a otras monedas
                    if (monedaOrigen.StartsWith("USD"))
                    {
                        if (monedaDestino.StartsWith("MXN")) { conversion = 17.38; simbolo = "$"; }
                        else if (monedaDestino.StartsWith("CAD")) { conversion = 1.36; simbolo = "$"; }
                        else if (monedaDestino.StartsWith("EUR")) { conversion = 0.86; simbolo = "€"; }
                        else if (monedaDestino.StartsWith("JPY")) { conversion = 157.92; simbolo = "¥"; }
                    }

                    // Convirtiendo de pesos mexicanos (MXN) a otras monedas
                    else if (monedaOrigen.StartsWith("MXN"))
                    {
                        if (monedaDestino.StartsWith("USD")) { conversion = 0.06; simbolo = "$"; }
                        else if (monedaDestino.StartsWith("CAD")) { conversion = 0.08; simbolo = "$"; }
                        else if (monedaDestino.StartsWith("EUR")) { conversion = 0.05; simbolo = "€"; }
                        else if (monedaDestino.StartsWith("JPY")) { conversion = 9.09; simbolo = "¥"; }
                    }

                    // Convirtiendo de dólares canadienses (CAD) a otras monedas
                    else if (monedaOrigen.StartsWith("CAD"))
                    {
                        if (monedaDestino.StartsWith("USD")) { conversion = 0.73; simbolo = "$"; }
                        else if (monedaDestino.StartsWith("MXN")) { conversion = 12.76; simbolo = "$"; }
                        else if (monedaDestino.StartsWith("EUR")) { conversion = 0.63; simbolo = "€"; }
                        else if (monedaDestino.StartsWith("JPY")) { conversion = 115.88; simbolo = "¥"; }
                    }

                    // Convirtiendo de euros (EUR) a otras monedas
                    else if (monedaOrigen.StartsWith("EUR"))
                    {
                        if (monedaDestino.StartsWith("USD")) { conversion = 1.17; simbolo = "$"; }
                        else if (monedaDestino.StartsWith("MXN")) { conversion = 20.32; simbolo = "$"; }
                        else if (monedaDestino.StartsWith("CAD")) { conversion = 1.59; simbolo = "$"; }
                        else if (monedaDestino.StartsWith("JPY")) { conversion = 184.66; simbolo = "¥"; }
                    }

                    // Convirtiendo de yenes japoneses (JPY) a otras monedas
                    else if (monedaOrigen.StartsWith("JPY"))
                    {
                        if (monedaDestino.StartsWith("USD")) { conversion = 0.0063; simbolo = "$"; }
                        else if (monedaDestino.StartsWith("MXN")) { conversion = 0.1101; simbolo = "$"; }
                        else if (monedaDestino.StartsWith("CAD")) { conversion = 0.0086; simbolo = "$"; }
                        else if (monedaDestino.StartsWith("EUR")) { conversion = 0.0054; simbolo = "€"; }
                    }

                    // Se calcula el total de la conversión multiplicando el monto ingresado
                    // por la conversion de conversión correspondiente
                    double total = monto * conversion;

                    // Para el formato del resultado, se utiliza el símbolo de la moneda destino
                    // seguido del total formateado con dos decimales
                    string resultadoFormateado = simbolo + " " + total.ToString("00.00##");

                    PictureBox picIcono = new PictureBox
                    {
                        Size = new Size(32, 32),
                        Location = new Point(14, posY - 2),
                        SizeMode = PictureBoxSizeMode.StretchImage
                    };

                    Label lblResultado = new Label
                    {
                        Location = new Point(60, posY + 5),
                        AutoSize = true,
                        Font = new Font("Segoe UI", 9, FontStyle.Regular)
                    };

                    TextBox txtResultado = new TextBox
                    {
                        Text = resultadoFormateado,
                        Location = new Point(260, posY),
                        Size = new Size(170, 27),
                        ReadOnly = true
                    };

                    // Se verifica la moneda destino
                    //y se crean las etiquetas y cajas de texto correspondientes
                    //para mostrar los resultados de las conversiones en el GroupBox
                    // Además, se asigna el ícono de la bandera correspondiente a cada moneda destino utilizando los recursos del proyecto
                    if (monedaDestino.StartsWith("MXN"))
                    {
                        picIcono.Image = Properties.Resources.bandera_mexico;
                        lblResultado.Text = "MXN - Peso mexicano";
                    }
                    else if (monedaDestino.StartsWith("CAD"))
                    {
                        picIcono.Image = Properties.Resources.bandera_canada;
                        lblResultado.Text = "CAD - Dólar canadiense";
                    }
                    else if (monedaDestino.StartsWith("EUR"))
                    {
                        picIcono.Image = Properties.Resources.bandera_europa;
                        lblResultado.Text = "EUR - Euro";
                    }
                    else if (monedaDestino.StartsWith("JPY"))
                    {
                        picIcono.Image = Properties.Resources.bandera_japon;
                        lblResultado.Text = "JPY - Yen japonés";
                    }
                    else if (monedaDestino.StartsWith("USD"))
                    {
                        picIcono.Image = Properties.Resources.bandera_estados_unidos;
                        lblResultado.Text = "USD - Dólar estadounidense";
                    }

                    groupBox1.Controls.Add(picIcono);
                    groupBox1.Controls.Add(lblResultado);
                    groupBox1.Controls.Add(txtResultado);

                    posY += 50;
                }
            }
        }

        // Se elimina los resultados anteriores del GroupBox para evitar mostrar resultados duplicados
        private void LimpiarResultados()
        {
            groupBox1.Controls.Clear();
        }

        //Método encargado de inicializar los componentes de la interfaz gráfica del Form1

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            cmbMonedas = new ComboBox();
            textBox1 = new TextBox();
            lblMoneda = new Label();
            lblMonto = new Label();
            groupBox1 = new GroupBox();
            btnCalcular = new Button();
            picBanderaOrigen = new PictureBox();
            picBillete = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picBanderaOrigen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBillete).BeginInit();
            SuspendLayout();
            // 
            // cmbMonedas
            // 
            cmbMonedas.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMonedas.FormattingEnabled = true;
            cmbMonedas.Items.AddRange(new object[] { "USD - Dólar estadounidense", "MXN - Peso mexicano", "CAD - Dólar canadiense", "EUR - Euro", "JPY - Yen japonés" });
            cmbMonedas.Location = new Point(12, 32);
            cmbMonedas.Name = "cmbMonedas";
            cmbMonedas.Size = new Size(220, 28);
            cmbMonedas.TabIndex = 0;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(257, 32);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(193, 27);
            textBox1.TabIndex = 1;
            // 
            // lblMoneda
            // 
            lblMoneda.AutoSize = true;
            lblMoneda.Location = new Point(12, 9);
            lblMoneda.Name = "lblMoneda";
            lblMoneda.Size = new Size(64, 20);
            lblMoneda.TabIndex = 2;
            lblMoneda.Text = "Moneda";
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Location = new Point(257, 9);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(53, 20);
            lblMonto.TabIndex = 3;
            lblMonto.Text = "Monto";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.GhostWhite;
            groupBox1.ForeColor = SystemColors.ControlText;
            groupBox1.Location = new Point(12, 146);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(457, 260);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Conversiones";
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = Color.Lavender;
            btnCalcular.Location = new Point(257, 82);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(193, 45);
            btnCalcular.TabIndex = 4;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = false;
            // 
            // picBanderaOrigen
            // 
            picBanderaOrigen.Location = new Point(12, 66);
            picBanderaOrigen.Name = "picBanderaOrigen";
            picBanderaOrigen.Size = new Size(112, 70);
            picBanderaOrigen.SizeMode = PictureBoxSizeMode.StretchImage;
            picBanderaOrigen.TabIndex = 6;
            picBanderaOrigen.TabStop = false;
            // 
            // picBillete
            // 
            picBillete.Location = new Point(130, 66);
            picBillete.Name = "picBillete";
            picBillete.Size = new Size(112, 70);
            picBillete.SizeMode = PictureBoxSizeMode.StretchImage;
            picBillete.TabIndex = 6;
            picBillete.TabStop = false;

            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(481, 430);
            Controls.Add(picBillete);
            Controls.Add(picBanderaOrigen);
            Controls.Add(cmbMonedas);
            Controls.Add(textBox1);
            Controls.Add(lblMoneda);
            Controls.Add(lblMonto);
            Controls.Add(btnCalcular);
            Controls.Add(groupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Conversor de Monedas 💱💰";
            ((System.ComponentModel.ISupportInitialize)picBanderaOrigen).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBillete).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}