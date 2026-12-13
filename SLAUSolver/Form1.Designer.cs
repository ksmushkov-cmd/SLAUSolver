namespace SLAUSolver
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripMenuItem menuLoadExcel;
        private System.Windows.Forms.ToolStripMenuItem menuLoadGoogle;
        private System.Windows.Forms.ToolStripMenuItem menuSaveExcel;
        private System.Windows.Forms.ToolStripMenuItem menuSaveGoogle;
        private System.Windows.Forms.ToolStripMenuItem menuGenerate;
        private System.Windows.Forms.ToolStripMenuItem menuExit;

        private System.Windows.Forms.ToolStripMenuItem menuCalculate;
        private System.Windows.Forms.ToolStripMenuItem menuClear;

        private System.Windows.Forms.DataGridView dgvMatrix;
        private System.Windows.Forms.GroupBox grpMethods;
        private System.Windows.Forms.CheckBox chkGauss;
        private System.Windows.Forms.CheckBox chkJordanGauss;
        private System.Windows.Forms.CheckBox chkCramer;

        private System.Windows.Forms.GroupBox grpResult;
        private System.Windows.Forms.RichTextBox rtbResult;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLoadExcel = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLoadGoogle = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSaveExcel = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSaveGoogle = new System.Windows.Forms.ToolStripMenuItem();
            this.menuGenerate = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();

            this.menuCalculate = new System.Windows.Forms.ToolStripMenuItem();
            this.menuClear = new System.Windows.Forms.ToolStripMenuItem();

            this.dgvMatrix = new System.Windows.Forms.DataGridView();
            this.grpMethods = new System.Windows.Forms.GroupBox();
            this.chkGauss = new System.Windows.Forms.CheckBox();
            this.chkJordanGauss = new System.Windows.Forms.CheckBox();
            this.chkCramer = new System.Windows.Forms.CheckBox();

            this.grpResult = new System.Windows.Forms.GroupBox();
            this.rtbResult = new System.Windows.Forms.RichTextBox();

            // === MenuStrip ===
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuFile, this.menuCalculate, this.menuClear });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Size = new System.Drawing.Size(1200, 24);

            // === Файл ===
            this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuLoadExcel, this.menuLoadGoogle, this.menuGenerate,
                this.menuSaveExcel, this.menuSaveGoogle, this.menuExit });
            this.menuFile.Text = "Файл";

            this.menuLoadExcel.Text = "Загрузить из Excel";
            this.menuLoadExcel.Click += new System.EventHandler(this.menuLoadExcel_Click);

            this.menuLoadGoogle.Text = "Загрузить из Google Table";
            this.menuLoadGoogle.Click += new System.EventHandler(this.menuLoadGoogle_Click);

            this.menuGenerate.Text = "Сгенерировать матрицу";
            this.menuGenerate.Click += new System.EventHandler(this.menuGenerate_Click);

            this.menuSaveExcel.Text = "Экспорт в Excel";
            this.menuSaveExcel.Click += new System.EventHandler(this.menuSaveExcel_Click);

            this.menuSaveGoogle.Text = "Экспорт в Google Table";
            this.menuSaveGoogle.Click += new System.EventHandler(this.menuSaveGoogle_Click);

            this.menuExit.Text = "Выход";
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);

            // === Остальные меню ===
            this.menuCalculate.Text = "Рассчитать";
            this.menuCalculate.Click += new System.EventHandler(this.menuCalculate_Click);

            this.menuClear.Text = "Очистить";
            this.menuClear.Click += new System.EventHandler(this.menuClear_Click);

            // === DataGridView (Слева) ===
            this.dgvMatrix.Location = new System.Drawing.Point(12, 40);
            this.dgvMatrix.Size = new System.Drawing.Size(500, 500);
            this.dgvMatrix.AllowUserToAddRows = false;
            this.dgvMatrix.AllowUserToDeleteRows = false;
            this.dgvMatrix.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMatrix.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // === Группа методов ===
            this.grpMethods.Location = new System.Drawing.Point(12, 550);
            this.grpMethods.Size = new System.Drawing.Size(500, 60);
            this.grpMethods.Text = "Методы";

            this.chkGauss.AutoSize = true;
            this.chkGauss.Location = new System.Drawing.Point(10, 25);
            this.chkGauss.Text = "Метод Гаусса";
            this.chkGauss.Checked = true;

            this.chkJordanGauss.AutoSize = true;
            this.chkJordanGauss.Location = new System.Drawing.Point(150, 25);
            this.chkJordanGauss.Text = "Жордана-Гаусса";

            this.chkCramer.AutoSize = true;
            this.chkCramer.Location = new System.Drawing.Point(340, 25);
            this.chkCramer.Text = "Метод Крамера";

            this.grpMethods.Controls.Add(this.chkGauss);
            this.grpMethods.Controls.Add(this.chkJordanGauss);
            this.grpMethods.Controls.Add(this.chkCramer);

            // === Группа результатов (Справа) ===
            this.grpResult.Location = new System.Drawing.Point(530, 40);
            this.grpResult.Size = new System.Drawing.Size(640, 570);
            this.grpResult.Text = "Результаты решения";

            this.rtbResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbResult.ReadOnly = true;
            this.rtbResult.Font = new System.Drawing.Font("Consolas", 10F);

            this.grpResult.Controls.Add(this.rtbResult);

            // === Form1 ===
            this.ClientSize = new System.Drawing.Size(1200, 630);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.dgvMatrix);
            this.Controls.Add(this.grpMethods);
            this.Controls.Add(this.grpResult);
            this.MainMenuStrip = this.menuStrip1;
            this.Text = "Лабораторная работа №6 — Методы решения СЛАУ";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        }
    }
}