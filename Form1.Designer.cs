namespace Project_1_Make_your_Pizza
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gb_Size = new System.Windows.Forms.GroupBox();
            this.rb_Large = new System.Windows.Forms.RadioButton();
            this.rb_Medium = new System.Windows.Forms.RadioButton();
            this.rb_Small = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.gb_Crust = new System.Windows.Forms.GroupBox();
            this.rb_ThinCrust = new System.Windows.Forms.RadioButton();
            this.rb_thickCrust = new System.Windows.Forms.RadioButton();
            this.gb_Toppings = new System.Windows.Forms.GroupBox();
            this.cb_GreenPeppers = new System.Windows.Forms.CheckBox();
            this.cb_Olives = new System.Windows.Forms.CheckBox();
            this.cb_Onion = new System.Windows.Forms.CheckBox();
            this.cb_Tomatos = new System.Windows.Forms.CheckBox();
            this.cb_Mushrooms = new System.Windows.Forms.CheckBox();
            this.cb_ExtraCheese = new System.Windows.Forms.CheckBox();
            this.gb_WhereToEat = new System.Windows.Forms.GroupBox();
            this.rb_TakeAway = new System.Windows.Forms.RadioButton();
            this.rb_EatIn = new System.Windows.Forms.RadioButton();
            this.btn_order = new System.Windows.Forms.Button();
            this.btn_ResetForm = new System.Windows.Forms.Button();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.lb_Price = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lb_WhereToEat = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lb_Crust = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lb_Toppings = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lb_Size = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.gb_Size.SuspendLayout();
            this.gb_Crust.SuspendLayout();
            this.gb_Toppings.SuspendLayout();
            this.gb_WhereToEat.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // gb_Size
            // 
            this.gb_Size.Controls.Add(this.rb_Large);
            this.gb_Size.Controls.Add(this.rb_Medium);
            this.gb_Size.Controls.Add(this.rb_Small);
            this.gb_Size.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Size.Location = new System.Drawing.Point(12, 131);
            this.gb_Size.Name = "gb_Size";
            this.gb_Size.Size = new System.Drawing.Size(200, 127);
            this.gb_Size.TabIndex = 0;
            this.gb_Size.TabStop = false;
            this.gb_Size.Text = "Size";
            // 
            // rb_Large
            // 
            this.rb_Large.AutoSize = true;
            this.rb_Large.Location = new System.Drawing.Point(6, 97);
            this.rb_Large.Name = "rb_Large";
            this.rb_Large.Size = new System.Drawing.Size(73, 24);
            this.rb_Large.TabIndex = 3;
            this.rb_Large.TabStop = true;
            this.rb_Large.Text = "Large";
            this.rb_Large.UseVisualStyleBackColor = true;
            this.rb_Large.CheckedChanged += new System.EventHandler(this.rb_Large_CheckedChanged);
            // 
            // rb_Medium
            // 
            this.rb_Medium.AutoSize = true;
            this.rb_Medium.Location = new System.Drawing.Point(6, 61);
            this.rb_Medium.Name = "rb_Medium";
            this.rb_Medium.Size = new System.Drawing.Size(89, 24);
            this.rb_Medium.TabIndex = 1;
            this.rb_Medium.TabStop = true;
            this.rb_Medium.Text = "Medium";
            this.rb_Medium.UseVisualStyleBackColor = true;
            this.rb_Medium.CheckedChanged += new System.EventHandler(this.rb_Medium_CheckedChanged);
            // 
            // rb_Small
            // 
            this.rb_Small.AutoSize = true;
            this.rb_Small.Location = new System.Drawing.Point(6, 25);
            this.rb_Small.Name = "rb_Small";
            this.rb_Small.Size = new System.Drawing.Size(71, 24);
            this.rb_Small.TabIndex = 0;
            this.rb_Small.TabStop = true;
            this.rb_Small.Text = "Small";
            this.rb_Small.UseVisualStyleBackColor = true;
            this.rb_Small.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Papyrus", 48F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Brown;
            this.label1.Location = new System.Drawing.Point(140, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(527, 100);
            this.label1.TabIndex = 1;
            this.label1.Text = "Make Your Pizza";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gb_Crust
            // 
            this.gb_Crust.Controls.Add(this.rb_ThinCrust);
            this.gb_Crust.Controls.Add(this.rb_thickCrust);
            this.gb_Crust.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Crust.Location = new System.Drawing.Point(12, 303);
            this.gb_Crust.Name = "gb_Crust";
            this.gb_Crust.Size = new System.Drawing.Size(200, 102);
            this.gb_Crust.TabIndex = 4;
            this.gb_Crust.TabStop = false;
            this.gb_Crust.Text = "Crust Type";
            // 
            // rb_ThinCrust
            // 
            this.rb_ThinCrust.AutoSize = true;
            this.rb_ThinCrust.Location = new System.Drawing.Point(6, 25);
            this.rb_ThinCrust.Name = "rb_ThinCrust";
            this.rb_ThinCrust.Size = new System.Drawing.Size(109, 24);
            this.rb_ThinCrust.TabIndex = 3;
            this.rb_ThinCrust.TabStop = true;
            this.rb_ThinCrust.Text = "Thin Crust";
            this.rb_ThinCrust.UseVisualStyleBackColor = true;
            this.rb_ThinCrust.CheckedChanged += new System.EventHandler(this.rb_ThinCrust_CheckedChanged);
            // 
            // rb_thickCrust
            // 
            this.rb_thickCrust.AutoSize = true;
            this.rb_thickCrust.Location = new System.Drawing.Point(6, 64);
            this.rb_thickCrust.Name = "rb_thickCrust";
            this.rb_thickCrust.Size = new System.Drawing.Size(117, 24);
            this.rb_thickCrust.TabIndex = 1;
            this.rb_thickCrust.TabStop = true;
            this.rb_thickCrust.Text = "Thick Crust";
            this.rb_thickCrust.UseVisualStyleBackColor = true;
            this.rb_thickCrust.CheckedChanged += new System.EventHandler(this.rb_thickCrust_CheckedChanged);
            // 
            // gb_Toppings
            // 
            this.gb_Toppings.Controls.Add(this.cb_GreenPeppers);
            this.gb_Toppings.Controls.Add(this.cb_Olives);
            this.gb_Toppings.Controls.Add(this.cb_Onion);
            this.gb_Toppings.Controls.Add(this.cb_Tomatos);
            this.gb_Toppings.Controls.Add(this.cb_Mushrooms);
            this.gb_Toppings.Controls.Add(this.cb_ExtraCheese);
            this.gb_Toppings.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.gb_Toppings.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Toppings.Location = new System.Drawing.Point(234, 131);
            this.gb_Toppings.Name = "gb_Toppings";
            this.gb_Toppings.Size = new System.Drawing.Size(292, 140);
            this.gb_Toppings.TabIndex = 4;
            this.gb_Toppings.TabStop = false;
            this.gb_Toppings.Text = "Toppings";
            // 
            // cb_GreenPeppers
            // 
            this.cb_GreenPeppers.AutoSize = true;
            this.cb_GreenPeppers.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_GreenPeppers.Location = new System.Drawing.Point(148, 109);
            this.cb_GreenPeppers.Name = "cb_GreenPeppers";
            this.cb_GreenPeppers.Size = new System.Drawing.Size(131, 20);
            this.cb_GreenPeppers.TabIndex = 5;
            this.cb_GreenPeppers.Text = "Green Peppers";
            this.cb_GreenPeppers.UseVisualStyleBackColor = true;
            this.cb_GreenPeppers.CheckedChanged += new System.EventHandler(this.cb_GreenPeppers_CheckedChanged);
            // 
            // cb_Olives
            // 
            this.cb_Olives.AutoSize = true;
            this.cb_Olives.Location = new System.Drawing.Point(148, 67);
            this.cb_Olives.Name = "cb_Olives";
            this.cb_Olives.Size = new System.Drawing.Size(76, 24);
            this.cb_Olives.TabIndex = 4;
            this.cb_Olives.Text = "Olives";
            this.cb_Olives.UseVisualStyleBackColor = true;
            this.cb_Olives.CheckedChanged += new System.EventHandler(this.cb_Olives_CheckedChanged);
            // 
            // cb_Onion
            // 
            this.cb_Onion.AutoSize = true;
            this.cb_Onion.Location = new System.Drawing.Point(148, 25);
            this.cb_Onion.Name = "cb_Onion";
            this.cb_Onion.Size = new System.Drawing.Size(75, 24);
            this.cb_Onion.TabIndex = 3;
            this.cb_Onion.Text = "Onion";
            this.cb_Onion.UseVisualStyleBackColor = true;
            this.cb_Onion.CheckedChanged += new System.EventHandler(this.cb_Onion_CheckedChanged);
            // 
            // cb_Tomatos
            // 
            this.cb_Tomatos.AutoSize = true;
            this.cb_Tomatos.Location = new System.Drawing.Point(6, 109);
            this.cb_Tomatos.Name = "cb_Tomatos";
            this.cb_Tomatos.Size = new System.Drawing.Size(97, 24);
            this.cb_Tomatos.TabIndex = 2;
            this.cb_Tomatos.Text = "Tomatos";
            this.cb_Tomatos.UseVisualStyleBackColor = true;
            this.cb_Tomatos.CheckedChanged += new System.EventHandler(this.cb_Tomatos_CheckedChanged);
            // 
            // cb_Mushrooms
            // 
            this.cb_Mushrooms.AutoSize = true;
            this.cb_Mushrooms.Location = new System.Drawing.Point(6, 67);
            this.cb_Mushrooms.Name = "cb_Mushrooms";
            this.cb_Mushrooms.Size = new System.Drawing.Size(120, 24);
            this.cb_Mushrooms.TabIndex = 1;
            this.cb_Mushrooms.Text = "Mushrooms";
            this.cb_Mushrooms.UseVisualStyleBackColor = true;
            this.cb_Mushrooms.CheckedChanged += new System.EventHandler(this.cb_Mushrooms_CheckedChanged);
            // 
            // cb_ExtraCheese
            // 
            this.cb_ExtraCheese.AutoSize = true;
            this.cb_ExtraCheese.Location = new System.Drawing.Point(6, 25);
            this.cb_ExtraCheese.Name = "cb_ExtraCheese";
            this.cb_ExtraCheese.Size = new System.Drawing.Size(136, 24);
            this.cb_ExtraCheese.TabIndex = 0;
            this.cb_ExtraCheese.Text = "Extra Cheese";
            this.cb_ExtraCheese.UseVisualStyleBackColor = true;
            this.cb_ExtraCheese.CheckedChanged += new System.EventHandler(this.cb_ExtraCheese_CheckedChanged);
            // 
            // gb_WhereToEat
            // 
            this.gb_WhereToEat.Controls.Add(this.rb_TakeAway);
            this.gb_WhereToEat.Controls.Add(this.rb_EatIn);
            this.gb_WhereToEat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_WhereToEat.Location = new System.Drawing.Point(240, 303);
            this.gb_WhereToEat.Name = "gb_WhereToEat";
            this.gb_WhereToEat.Size = new System.Drawing.Size(286, 61);
            this.gb_WhereToEat.TabIndex = 4;
            this.gb_WhereToEat.TabStop = false;
            this.gb_WhereToEat.Text = "Where To Eat";
            // 
            // rb_TakeAway
            // 
            this.rb_TakeAway.AutoSize = true;
            this.rb_TakeAway.Location = new System.Drawing.Point(165, 25);
            this.rb_TakeAway.Name = "rb_TakeAway";
            this.rb_TakeAway.Size = new System.Drawing.Size(113, 24);
            this.rb_TakeAway.TabIndex = 1;
            this.rb_TakeAway.TabStop = true;
            this.rb_TakeAway.Text = "Take Away";
            this.rb_TakeAway.UseVisualStyleBackColor = true;
            this.rb_TakeAway.CheckedChanged += new System.EventHandler(this.rb_TakeAway_CheckedChanged);
            // 
            // rb_EatIn
            // 
            this.rb_EatIn.AutoSize = true;
            this.rb_EatIn.Location = new System.Drawing.Point(6, 25);
            this.rb_EatIn.Name = "rb_EatIn";
            this.rb_EatIn.Size = new System.Drawing.Size(76, 24);
            this.rb_EatIn.TabIndex = 0;
            this.rb_EatIn.TabStop = true;
            this.rb_EatIn.Text = "Eat In";
            this.rb_EatIn.UseVisualStyleBackColor = true;
            this.rb_EatIn.CheckedChanged += new System.EventHandler(this.rb_EatIn_CheckedChanged);
            // 
            // btn_order
            // 
            this.btn_order.Location = new System.Drawing.Point(338, 382);
            this.btn_order.Name = "btn_order";
            this.btn_order.Size = new System.Drawing.Size(91, 39);
            this.btn_order.TabIndex = 5;
            this.btn_order.Text = "Order Pizza";
            this.btn_order.UseVisualStyleBackColor = true;
            this.btn_order.Click += new System.EventHandler(this.btn_order_Click);
            // 
            // btn_ResetForm
            // 
            this.btn_ResetForm.Location = new System.Drawing.Point(435, 382);
            this.btn_ResetForm.Name = "btn_ResetForm";
            this.btn_ResetForm.Size = new System.Drawing.Size(91, 39);
            this.btn_ResetForm.TabIndex = 6;
            this.btn_ResetForm.Text = "Reset Form";
            this.btn_ResetForm.UseVisualStyleBackColor = true;
            this.btn_ResetForm.Click += new System.EventHandler(this.button2_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.lb_Price);
            this.groupBox5.Controls.Add(this.label7);
            this.groupBox5.Controls.Add(this.lb_WhereToEat);
            this.groupBox5.Controls.Add(this.label6);
            this.groupBox5.Controls.Add(this.lb_Crust);
            this.groupBox5.Controls.Add(this.label5);
            this.groupBox5.Controls.Add(this.lb_Toppings);
            this.groupBox5.Controls.Add(this.label4);
            this.groupBox5.Controls.Add(this.lb_Size);
            this.groupBox5.Controls.Add(this.label2);
            this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(532, 131);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(256, 307);
            this.groupBox5.TabIndex = 7;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Order Summary";
            // 
            // lb_Price
            // 
            this.lb_Price.AutoSize = true;
            this.lb_Price.Font = new System.Drawing.Font("Microsoft Uighur", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_Price.ForeColor = System.Drawing.Color.Green;
            this.lb_Price.Location = new System.Drawing.Point(92, 240);
            this.lb_Price.Name = "lb_Price";
            this.lb_Price.Size = new System.Drawing.Size(0, 43);
            this.lb_Price.TabIndex = 9;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 238);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(56, 20);
            this.label7.TabIndex = 8;
            this.label7.Text = "Price : ";
            // 
            // lb_WhereToEat
            // 
            this.lb_WhereToEat.AutoSize = true;
            this.lb_WhereToEat.Location = new System.Drawing.Point(125, 197);
            this.lb_WhereToEat.Name = "lb_WhereToEat";
            this.lb_WhereToEat.Size = new System.Drawing.Size(0, 20);
            this.lb_WhereToEat.TabIndex = 7;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 197);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(119, 20);
            this.label6.TabIndex = 6;
            this.label6.Text = "Where To Eat : ";
            // 
            // lb_Crust
            // 
            this.lb_Crust.AutoSize = true;
            this.lb_Crust.Location = new System.Drawing.Point(104, 152);
            this.lb_Crust.Name = "lb_Crust";
            this.lb_Crust.Size = new System.Drawing.Size(0, 20);
            this.lb_Crust.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(1, 152);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(97, 20);
            this.label5.TabIndex = 4;
            this.label5.Text = "Crust Type : ";
            // 
            // lb_Toppings
            // 
            this.lb_Toppings.AutoEllipsis = true;
            this.lb_Toppings.AutoSize = true;
            this.lb_Toppings.Location = new System.Drawing.Point(6, 91);
            this.lb_Toppings.Name = "lb_Toppings";
            this.lb_Toppings.Size = new System.Drawing.Size(0, 20);
            this.lb_Toppings.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(1, 71);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 20);
            this.label4.TabIndex = 2;
            this.label4.Text = "Toppings : ";
            // 
            // lb_Size
            // 
            this.lb_Size.AutoSize = true;
            this.lb_Size.Location = new System.Drawing.Point(55, 28);
            this.lb_Size.Name = "lb_Size";
            this.lb_Size.Size = new System.Drawing.Size(0, 20);
            this.lb_Size.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Size : ";
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown1.Location = new System.Drawing.Point(240, 392);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            99,
            0,
            0,
            0});
            this.numericUpDown1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(59, 29);
            this.numericUpDown1.TabIndex = 8;
            this.numericUpDown1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.btn_ResetForm);
            this.Controls.Add(this.btn_order);
            this.Controls.Add(this.gb_WhereToEat);
            this.Controls.Add(this.gb_Toppings);
            this.Controls.Add(this.gb_Crust);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.gb_Size);
            this.Name = "Form1";
            this.Text = "Form1";
            this.gb_Size.ResumeLayout(false);
            this.gb_Size.PerformLayout();
            this.gb_Crust.ResumeLayout(false);
            this.gb_Crust.PerformLayout();
            this.gb_Toppings.ResumeLayout(false);
            this.gb_Toppings.PerformLayout();
            this.gb_WhereToEat.ResumeLayout(false);
            this.gb_WhereToEat.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gb_Size;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rb_Medium;
        private System.Windows.Forms.RadioButton rb_Small;
        private System.Windows.Forms.RadioButton rb_Large;
        private System.Windows.Forms.GroupBox gb_Crust;
        private System.Windows.Forms.RadioButton rb_ThinCrust;
        private System.Windows.Forms.RadioButton rb_thickCrust;
        private System.Windows.Forms.GroupBox gb_Toppings;
        private System.Windows.Forms.CheckBox cb_GreenPeppers;
        private System.Windows.Forms.CheckBox cb_Olives;
        private System.Windows.Forms.CheckBox cb_Onion;
        private System.Windows.Forms.CheckBox cb_Tomatos;
        private System.Windows.Forms.CheckBox cb_Mushrooms;
        private System.Windows.Forms.CheckBox cb_ExtraCheese;
        private System.Windows.Forms.GroupBox gb_WhereToEat;
        private System.Windows.Forms.RadioButton rb_TakeAway;
        private System.Windows.Forms.RadioButton rb_EatIn;
        private System.Windows.Forms.Button btn_order;
        private System.Windows.Forms.Button btn_ResetForm;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label lb_Toppings;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lb_Size;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lb_Crust;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lb_Price;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lb_WhereToEat;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
    }
}

