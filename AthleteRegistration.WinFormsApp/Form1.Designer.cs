using AthleteRegistration.Model;

namespace AthleteRegistration.WinFormsApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// освобождает все исп ресы формы
        /// true — если нужно освободить управляемые ресурсы; false — только неуправляемые
        /// </summary>

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// инициализация настройка элементов управления форм1
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBoxInput = new System.Windows.Forms.GroupBox();
            this.txtSportType = new System.Windows.Forms.TextBox();
            this.lblSportType = new System.Windows.Forms.Label();
            this.txtWeight = new System.Windows.Forms.TextBox();
            this.lblWeight = new System.Windows.Forms.Label();
            this.txtGender = new System.Windows.Forms.TextBox();
            this.lblGender = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblId = new System.Windows.Forms.Label();
            this.dgvAthletes = new System.Windows.Forms.DataGridView();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnGroup = new System.Windows.Forms.Button();
            this.btnCount = new System.Windows.Forms.Button();
            this.btnClearSelection = new System.Windows.Forms.Button();
            this.groupBoxInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAthletes)).BeginInit();
            this.SuspendLayout();

            // <summary>
            // група ввода данных
            // </summary>

            this.groupBoxInput.Controls.Add(this.txtSportType);
            this.groupBoxInput.Controls.Add(this.lblSportType);
            this.groupBoxInput.Controls.Add(this.txtWeight);
            this.groupBoxInput.Controls.Add(this.lblWeight);
            this.groupBoxInput.Controls.Add(this.txtGender);
            this.groupBoxInput.Controls.Add(this.lblGender);
            this.groupBoxInput.Controls.Add(this.txtFullName);
            this.groupBoxInput.Controls.Add(this.lblFullName);
            this.groupBoxInput.Controls.Add(this.txtId);
            this.groupBoxInput.Controls.Add(this.lblId);
            this.groupBoxInput.Location = new System.Drawing.Point(12, 12);
            this.groupBoxInput.Name = "groupBoxInput";
            this.groupBoxInput.Size = new System.Drawing.Size(350, 180);
            this.groupBoxInput.TabIndex = 0;
            this.groupBoxInput.TabStop = false;
            this.groupBoxInput.Text = "Данные спортсмена";

            /// <summary>
            /// ввод вида спорта
            /// </summary>
            
            this.txtSportType.Location = new System.Drawing.Point(100, 140);
            this.txtSportType.Name = "txtSportType";
            this.txtSportType.Size = new System.Drawing.Size(240, 20);
            this.txtSportType.TabIndex = 9;

            /// <summary>
            /// метка для поля видов спорта
            /// </summary>

            this.lblSportType.AutoSize = true;
            this.lblSportType.Location = new System.Drawing.Point(10, 143);
            this.lblSportType.Name = "lblSportType";
            this.lblSportType.Size = new System.Drawing.Size(65, 13);
            this.lblSportType.TabIndex = 8;
            this.lblSportType.Text = "Вид спорта:";

            /// <summary>
            /// ввод веса
            /// </summary>

            this.txtWeight.Location = new System.Drawing.Point(100, 110);
            this.txtWeight.Name = "txtWeight";
            this.txtWeight.Size = new System.Drawing.Size(240, 20);
            this.txtWeight.TabIndex = 7;

            /// <summary>
            /// метка для веса
            /// </summary>

            this.lblWeight.AutoSize = true;
            this.lblWeight.Location = new System.Drawing.Point(10, 113);
            this.lblWeight.Name = "lblWeight";
            this.lblWeight.Size = new System.Drawing.Size(65, 13);
            this.lblWeight.TabIndex = 6;
            this.lblWeight.Text = "Вес (кг):";

            /// <summary>
            /// поле ввода пола
            /// </summary>

            this.txtGender.Location = new System.Drawing.Point(100, 80);
            this.txtGender.Name = "txtGender";
            this.txtGender.Size = new System.Drawing.Size(240, 20);
            this.txtGender.TabIndex = 5;

            /// <summary>
            /// метка для пола
            /// </summary>

            this.lblGender.AutoSize = true;
            this.lblGender.Location = new System.Drawing.Point(10, 83);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(65, 13);
            this.lblGender.TabIndex = 4;
            this.lblGender.Text = "Пол (М/Ж):";

            /// <summary>
            /// поле ввода ФИО
            /// </summary>

            this.txtFullName.Location = new System.Drawing.Point(100, 50);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(240, 20);
            this.txtFullName.TabIndex = 3;

            /// <summary>
            /// метка для ФИО
            /// </summary>

            this.lblFullName.AutoSize = true;
            this.lblFullName.Location = new System.Drawing.Point(10, 53);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(30, 13);
            this.lblFullName.TabIndex = 2;
            this.lblFullName.Text = "ФИО:";

            /// <summary>
            /// поле отображения ID
            /// </summary>

            this.txtId.Location = new System.Drawing.Point(100, 20);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;
            this.txtId.Size = new System.Drawing.Size(100, 20);
            this.txtId.TabIndex = 1;

            /// <summary>
            /// метка для ID
            /// </summary>

            this.lblId.AutoSize = true;
            this.lblId.Location = new System.Drawing.Point(10, 23);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(65, 13);
            this.lblId.TabIndex = 0;
            this.lblId.Text = "ID:";

            /// <summary>
            /// табл для отображения списка спортсменов
            /// </summary> 

            this.dgvAthletes.Location = new System.Drawing.Point(12, 200);
            this.dgvAthletes.Name = "dgvAthletes";
            this.dgvAthletes.Size = new System.Drawing.Size(760, 250);
            this.dgvAthletes.TabIndex = 1;
            this.dgvAthletes.SelectionChanged += new System.EventHandler(this.dgvAthletes_SelectionChanged);

            /// <summary>
            /// кнопка add new спортсмена
            /// </summary>

            this.btnAdd.Location = new System.Drawing.Point(12, 460);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 30);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            /// <summary>
            /// кнопка update данных выбранного спортсмена
            /// </summary>

            this.btnUpdate.Location = new System.Drawing.Point(120, 460);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(100, 30);
            this.btnUpdate.TabIndex = 3;
            this.btnUpdate.Text = "Обновить";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            /// <summary>
            /// кнопка delet выбранного спортсмена
            /// </summary>

            this.btnDelete.Location = new System.Drawing.Point(230, 460);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 30);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "Удалить";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            /// <summary>
            /// кнопка группировки по виду спорта
            /// </summary>

            this.btnGroup.Location = new System.Drawing.Point(340, 460);
            this.btnGroup.Name = "btnGroup";
            this.btnGroup.Size = new System.Drawing.Size(150, 30);
            this.btnGroup.TabIndex = 5;
            this.btnGroup.Text = "Группировка по спорту";
            this.btnGroup.UseVisualStyleBackColor = true;
            this.btnGroup.Click += new System.EventHandler(this.btnGroup_Click);

            /// <summary>
            /// кнопка подсчета по категориям
            /// </summary>

            this.btnCount.Location = new System.Drawing.Point(500, 460);
            this.btnCount.Name = "btnCount";
            this.btnCount.Size = new System.Drawing.Size(150, 30);
            this.btnCount.TabIndex = 6;
            this.btnCount.Text = "Подсчет по категориям";
            this.btnCount.UseVisualStyleBackColor = true;
            this.btnCount.Click += new System.EventHandler(this.btnCount_Click);

            /// <summary>
            /// кнопка clean выделения в табл и полей
            /// </summary>

            this.btnClearSelection.Location = new System.Drawing.Point(660, 460);
            this.btnClearSelection.Name = "btnClearSelection";
            this.btnClearSelection.Size = new System.Drawing.Size(100, 30);
            this.btnClearSelection.TabIndex = 7;
            this.btnClearSelection.Text = "Очистить";
            this.btnClearSelection.UseVisualStyleBackColor = true;
            this.btnClearSelection.Click += new System.EventHandler(this.btnClearSelection_Click);

            /// <summary>
            /// главная форма прил для add спортсменов
            /// </summary>

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 501);
            this.Controls.Add(this.btnClearSelection);
            this.Controls.Add(this.btnCount);
            this.Controls.Add(this.btnGroup);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dgvAthletes);
            this.Controls.Add(this.groupBoxInput);
            this.Name = "Form1";
            this.Text = "Регистрация спортсменов";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBoxInput.ResumeLayout(false);
            this.groupBoxInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAthletes)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxInput;
        private System.Windows.Forms.TextBox txtSportType;
        private System.Windows.Forms.Label lblSportType;
        private System.Windows.Forms.TextBox txtWeight;
        private System.Windows.Forms.Label lblWeight;
        private System.Windows.Forms.TextBox txtGender;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.DataGridView dgvAthletes;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnGroup;
        private System.Windows.Forms.Button btnCount;
        private System.Windows.Forms.Button btnClearSelection;
    }
}