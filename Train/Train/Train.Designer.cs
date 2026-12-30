namespace Train
{
    partial class Train
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.comboBoxType = new System.Windows.Forms.ComboBox();
            this.numericUpDownSeats = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownNumber = new System.Windows.Forms.NumericUpDown();
            this.comboBoxClass = new System.Windows.Forms.ComboBox();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.buttonUpgrade = new System.Windows.Forms.Button();
            this.buttonRemove = new System.Windows.Forms.Button();
            this.dataGridViewCarriages = new System.Windows.Forms.DataGridView();
            this.Type = new System.Windows.Forms.Label();
            this.Class = new System.Windows.Forms.Label();
            this.Seats = new System.Windows.Forms.Label();
            this.Number = new System.Windows.Forms.Label();
            this.numericUpDownTrainNumber = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownSeats)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCarriages)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTrainNumber)).BeginInit();
            this.SuspendLayout();
            // 
            // comboBoxType
            // 
            this.comboBoxType.FormattingEnabled = true;
            this.comboBoxType.Location = new System.Drawing.Point(47, 43);
            this.comboBoxType.Name = "comboBoxType";
            this.comboBoxType.Size = new System.Drawing.Size(121, 21);
            this.comboBoxType.TabIndex = 0;
            // 
            // numericUpDownSeats
            // 
            this.numericUpDownSeats.Location = new System.Drawing.Point(47, 120);
            this.numericUpDownSeats.Name = "numericUpDownSeats";
            this.numericUpDownSeats.Size = new System.Drawing.Size(120, 20);
            this.numericUpDownSeats.TabIndex = 1;
            // 
            // numericUpDownNumber
            // 
            this.numericUpDownNumber.Location = new System.Drawing.Point(552, 120);
            this.numericUpDownNumber.Name = "numericUpDownNumber";
            this.numericUpDownNumber.Size = new System.Drawing.Size(120, 20);
            this.numericUpDownNumber.TabIndex = 2;
            // 
            // comboBoxClass
            // 
            this.comboBoxClass.FormattingEnabled = true;
            this.comboBoxClass.Location = new System.Drawing.Point(552, 43);
            this.comboBoxClass.Name = "comboBoxClass";
            this.comboBoxClass.Size = new System.Drawing.Size(121, 21);
            this.comboBoxClass.TabIndex = 3;
            // 
            // buttonAdd
            // 
            this.buttonAdd.Location = new System.Drawing.Point(69, 222);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(75, 23);
            this.buttonAdd.TabIndex = 4;
            this.buttonAdd.Text = "Add";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // buttonUpgrade
            // 
            this.buttonUpgrade.Location = new System.Drawing.Point(300, 222);
            this.buttonUpgrade.Name = "buttonUpgrade";
            this.buttonUpgrade.Size = new System.Drawing.Size(78, 25);
            this.buttonUpgrade.TabIndex = 5;
            this.buttonUpgrade.Text = "Upgrade";
            this.buttonUpgrade.UseVisualStyleBackColor = true;
            this.buttonUpgrade.Click += new System.EventHandler(this.buttonUpgrade_Click);
            // 
            // buttonRemove
            // 
            this.buttonRemove.Location = new System.Drawing.Point(575, 224);
            this.buttonRemove.Name = "buttonRemove";
            this.buttonRemove.Size = new System.Drawing.Size(75, 23);
            this.buttonRemove.TabIndex = 6;
            this.buttonRemove.Text = "Remove";
            this.buttonRemove.UseVisualStyleBackColor = true;
            this.buttonRemove.Click += new System.EventHandler(this.buttonRemove_Click);
            // 
            // dataGridViewCarriages
            // 
            this.dataGridViewCarriages.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCarriages.Location = new System.Drawing.Point(228, 27);
            this.dataGridViewCarriages.Name = "dataGridViewCarriages";
            this.dataGridViewCarriages.Size = new System.Drawing.Size(240, 150);
            this.dataGridViewCarriages.TabIndex = 9;
            // 
            // Type
            // 
            this.Type.AutoSize = true;
            this.Type.Location = new System.Drawing.Point(106, 27);
            this.Type.Name = "Type";
            this.Type.Size = new System.Drawing.Size(26, 13);
            this.Type.TabIndex = 10;
            this.Type.Text = "Тип";
            // 
            // Class
            // 
            this.Class.AutoSize = true;
            this.Class.Location = new System.Drawing.Point(595, 27);
            this.Class.Name = "Class";
            this.Class.Size = new System.Drawing.Size(41, 13);
            this.Class.TabIndex = 11;
            this.Class.Text = "Класс:";
            // 
            // Seats
            // 
            this.Seats.AutoSize = true;
            this.Seats.Location = new System.Drawing.Point(82, 107);
            this.Seats.Name = "Seats";
            this.Seats.Size = new System.Drawing.Size(36, 13);
            this.Seats.TabIndex = 13;
            this.Seats.Text = "Мест:";
            // 
            // Number
            // 
            this.Number.AutoSize = true;
            this.Number.Location = new System.Drawing.Point(572, 104);
            this.Number.Name = "Number";
            this.Number.Size = new System.Drawing.Size(82, 13);
            this.Number.TabIndex = 14;
            this.Number.Text = "Номер вагона:";
            // 
            // numericUpDownTrainNumber
            // 
            this.numericUpDownTrainNumber.Location = new System.Drawing.Point(553, 166);
            this.numericUpDownTrainNumber.Name = "numericUpDownTrainNumber";
            this.numericUpDownTrainNumber.Size = new System.Drawing.Size(120, 20);
            this.numericUpDownTrainNumber.TabIndex = 15;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(572, 150);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 13);
            this.label1.TabIndex = 16;
            this.label1.Text = "Номер поезда";
            // 
            // Train
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numericUpDownTrainNumber);
            this.Controls.Add(this.Number);
            this.Controls.Add(this.Seats);
            this.Controls.Add(this.Class);
            this.Controls.Add(this.Type);
            this.Controls.Add(this.dataGridViewCarriages);
            this.Controls.Add(this.buttonRemove);
            this.Controls.Add(this.buttonUpgrade);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.comboBoxClass);
            this.Controls.Add(this.numericUpDownNumber);
            this.Controls.Add(this.numericUpDownSeats);
            this.Controls.Add(this.comboBoxType);
            this.Name = "Train";
            this.Text = "Train";
            this.Load += new System.EventHandler(this.Train_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownSeats)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCarriages)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTrainNumber)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxType;
        private System.Windows.Forms.NumericUpDown numericUpDownSeats;
        private System.Windows.Forms.NumericUpDown numericUpDownNumber;
        private System.Windows.Forms.ComboBox comboBoxClass;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Button buttonUpgrade;
        private System.Windows.Forms.Button buttonRemove;
        private System.Windows.Forms.DataGridView dataGridViewCarriages;
        private System.Windows.Forms.Label Type;
        private System.Windows.Forms.Label Class;
        private System.Windows.Forms.Label Seats;
        private System.Windows.Forms.Label Number;
        private System.Windows.Forms.NumericUpDown numericUpDownTrainNumber;
        private System.Windows.Forms.Label label1;
    }
}

