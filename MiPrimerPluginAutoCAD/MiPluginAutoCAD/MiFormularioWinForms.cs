using System.Windows.Forms;

namespace MiPluginAutoCAD
{
    public partial class MiFormularioWinForms : Form
    {
        private Button? btnOk;
        private TextBox? txtEntrada;
        private Label? lblMensaje;

        public string ValorIngresado { get; private set; }

        public MiFormularioWinForms()
        {
            InitializeComponent();
            ValorIngresado = string.Empty; // Inicializar para CS8618
        }

        private void InitializeComponent()
        {
            this.btnOk = new Button();
            this.txtEntrada = new TextBox();
            this.lblMensaje = new Label();
            this.SuspendLayout();

            // lblMensaje
            this.lblMensaje.AutoSize = true;
            this.lblMensaje.Location = new System.Drawing.Point(12, 15);
            this.lblMensaje.Name = "lblMensaje";
            this.lblMensaje.Size = new System.Drawing.Size(100, 13);
            this.lblMensaje.Text = "Ingrese un valor:";

            // txtEntrada
            this.txtEntrada.Location = new System.Drawing.Point(118, 12);
            this.txtEntrada.Name = "txtEntrada";
            this.txtEntrada.Size = new System.Drawing.Size(154, 20);

            // btnOk
            this.btnOk.Location = new System.Drawing.Point(197, 50);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.Text = "Aceptar";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.BtnOk_Click);

            // MiFormularioWinForms
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 85);
            this.Controls.Add(this.txtEntrada);
            this.Controls.Add(this.lblMensaje);
            this.Controls.Add(this.btnOk);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MiFormularioWinForms";
            this.StartPosition = FormStartPosition.CenterParent; // O CenterScreen
            this.Text = "Mi Formulario";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void BtnOk_Click(object? sender, System.EventArgs e) // CS8622
        {
            this.ValorIngresado = this.txtEntrada?.Text ?? string.Empty; // Manejar posible nulidad
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}