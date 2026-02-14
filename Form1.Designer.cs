namespace Pizza_Project_1
{
    partial class Form1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.Size_group = new System.Windows.Forms.GroupBox();
            this.Size_large = new System.Windows.Forms.RadioButton();
            this.Size_meduim = new System.Windows.Forms.RadioButton();
            this.Size_Small = new System.Windows.Forms.RadioButton();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.Crust_Typegroup = new System.Windows.Forms.GroupBox();
            this.Crust_thin = new System.Windows.Forms.RadioButton();
            this.Crust_thick = new System.Windows.Forms.RadioButton();
            this.Topping_group = new System.Windows.Forms.GroupBox();
            this.Topping_pepper = new System.Windows.Forms.CheckBox();
            this.Topping_Olives = new System.Windows.Forms.CheckBox();
            this.Topping_Onion = new System.Windows.Forms.CheckBox();
            this.Topping_Tomatos = new System.Windows.Forms.CheckBox();
            this.Topping_Mashroom = new System.Windows.Forms.CheckBox();
            this.Toping_Extracheese = new System.Windows.Forms.CheckBox();
            this.Where_to_eat_group = new System.Windows.Forms.GroupBox();
            this.to_takeout = new System.Windows.Forms.RadioButton();
            this.to_eat_in = new System.Windows.Forms.RadioButton();
            this.Order_Pizza = new System.Windows.Forms.Button();
            this.Reset_Form = new System.Windows.Forms.Button();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.Where_to_eat_result = new System.Windows.Forms.GroupBox();
            this.Wheretoeat_textBox = new System.Windows.Forms.TextBox();
            this.Crust_Type_result = new System.Windows.Forms.GroupBox();
            this.Crust_type_textbox = new System.Windows.Forms.TextBox();
            this.Topping_group_result = new System.Windows.Forms.GroupBox();
            this.Topping_textBox = new System.Windows.Forms.TextBox();
            this.Sieze_group_result = new System.Windows.Forms.GroupBox();
            this.Size_result = new System.Windows.Forms.TextBox();
            this.groupBox10 = new System.Windows.Forms.GroupBox();
            this.Price = new System.Windows.Forms.TextBox();
            this.Size_group.SuspendLayout();
            this.Crust_Typegroup.SuspendLayout();
            this.Topping_group.SuspendLayout();
            this.Where_to_eat_group.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.Where_to_eat_result.SuspendLayout();
            this.Crust_Type_result.SuspendLayout();
            this.Topping_group_result.SuspendLayout();
            this.Sieze_group_result.SuspendLayout();
            this.groupBox10.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Magneto", 48F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(94, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(612, 78);
            this.label1.TabIndex = 0;
            this.label1.Text = "Make your Pizza";
            // 
            // Size_group
            // 
            this.Size_group.Controls.Add(this.Size_large);
            this.Size_group.Controls.Add(this.Size_meduim);
            this.Size_group.Controls.Add(this.Size_Small);
            this.Size_group.Location = new System.Drawing.Point(35, 90);
            this.Size_group.Name = "Size_group";
            this.Size_group.Size = new System.Drawing.Size(171, 123);
            this.Size_group.TabIndex = 1;
            this.Size_group.TabStop = false;
            this.Size_group.Text = "Size";
            // 
            // Size_large
            // 
            this.Size_large.AutoSize = true;
            this.Size_large.Location = new System.Drawing.Point(7, 89);
            this.Size_large.Name = "Size_large";
            this.Size_large.Size = new System.Drawing.Size(52, 17);
            this.Size_large.TabIndex = 2;
            this.Size_large.TabStop = true;
            this.Size_large.Tag = "30";
            this.Size_large.Text = "Large";
            this.Size_large.UseVisualStyleBackColor = true;
            this.Size_large.CheckedChanged += new System.EventHandler(this.Size_large_CheckedChanged);
            // 
            // Size_meduim
            // 
            this.Size_meduim.AutoSize = true;
            this.Size_meduim.Location = new System.Drawing.Point(7, 59);
            this.Size_meduim.Name = "Size_meduim";
            this.Size_meduim.Size = new System.Drawing.Size(62, 17);
            this.Size_meduim.TabIndex = 1;
            this.Size_meduim.TabStop = true;
            this.Size_meduim.Tag = "25";
            this.Size_meduim.Text = "Meduim";
            this.Size_meduim.UseVisualStyleBackColor = true;
            this.Size_meduim.CheckedChanged += new System.EventHandler(this.Size_meduim_CheckedChanged);
            // 
            // Size_Small
            // 
            this.Size_Small.AutoSize = true;
            this.Size_Small.Location = new System.Drawing.Point(7, 29);
            this.Size_Small.Name = "Size_Small";
            this.Size_Small.Size = new System.Drawing.Size(50, 17);
            this.Size_Small.TabIndex = 0;
            this.Size_Small.TabStop = true;
            this.Size_Small.Tag = "20";
            this.Size_Small.Text = "Small";
            this.Size_Small.UseVisualStyleBackColor = true;
            this.Size_Small.CheckedChanged += new System.EventHandler(this.Size_Small_CheckedChanged);
            // 
            // Crust_Typegroup
            // 
            this.Crust_Typegroup.Controls.Add(this.Crust_thin);
            this.Crust_Typegroup.Controls.Add(this.Crust_thick);
            this.Crust_Typegroup.Location = new System.Drawing.Point(35, 219);
            this.Crust_Typegroup.Name = "Crust_Typegroup";
            this.Crust_Typegroup.Size = new System.Drawing.Size(171, 136);
            this.Crust_Typegroup.TabIndex = 2;
            this.Crust_Typegroup.TabStop = false;
            this.Crust_Typegroup.Text = "Crust Type";
            this.Crust_Typegroup.Enter += new System.EventHandler(this.Crust_Typegroup_Enter);
            // 
            // Crust_thin
            // 
            this.Crust_thin.AutoSize = true;
            this.Crust_thin.Location = new System.Drawing.Point(7, 77);
            this.Crust_thin.Name = "Crust_thin";
            this.Crust_thin.Size = new System.Drawing.Size(42, 17);
            this.Crust_thin.TabIndex = 1;
            this.Crust_thin.TabStop = true;
            this.Crust_thin.Tag = "0";
            this.Crust_thin.Text = "thin";
            this.Crust_thin.UseVisualStyleBackColor = true;
            this.Crust_thin.CheckedChanged += new System.EventHandler(this.Crust_thin_CheckedChanged);
            // 
            // Crust_thick
            // 
            this.Crust_thick.AutoSize = true;
            this.Crust_thick.Location = new System.Drawing.Point(7, 35);
            this.Crust_thick.Name = "Crust_thick";
            this.Crust_thick.Size = new System.Drawing.Size(48, 17);
            this.Crust_thick.TabIndex = 0;
            this.Crust_thick.TabStop = true;
            this.Crust_thick.Tag = "10";
            this.Crust_thick.Text = "thick";
            this.Crust_thick.UseVisualStyleBackColor = true;
            this.Crust_thick.CheckedChanged += new System.EventHandler(this.Crust_thick_CheckedChanged);
            // 
            // Topping_group
            // 
            this.Topping_group.Controls.Add(this.Topping_pepper);
            this.Topping_group.Controls.Add(this.Topping_Olives);
            this.Topping_group.Controls.Add(this.Topping_Onion);
            this.Topping_group.Controls.Add(this.Topping_Tomatos);
            this.Topping_group.Controls.Add(this.Topping_Mashroom);
            this.Topping_group.Controls.Add(this.Toping_Extracheese);
            this.Topping_group.Location = new System.Drawing.Point(235, 100);
            this.Topping_group.Name = "Topping_group";
            this.Topping_group.Size = new System.Drawing.Size(217, 113);
            this.Topping_group.TabIndex = 3;
            this.Topping_group.TabStop = false;
            this.Topping_group.Text = "Topping";
            this.Topping_group.Enter += new System.EventHandler(this.Topping_group_Enter);
            // 
            // Topping_pepper
            // 
            this.Topping_pepper.AutoSize = true;
            this.Topping_pepper.Location = new System.Drawing.Point(105, 79);
            this.Topping_pepper.Name = "Topping_pepper";
            this.Topping_pepper.Size = new System.Drawing.Size(85, 17);
            this.Topping_pepper.TabIndex = 5;
            this.Topping_pepper.Tag = "5";
            this.Topping_pepper.Text = "Green paper";
            this.Topping_pepper.UseVisualStyleBackColor = true;
            this.Topping_pepper.CheckedChanged += new System.EventHandler(this.Topping_pepper_CheckedChanged);
            // 
            // Topping_Olives
            // 
            this.Topping_Olives.AutoSize = true;
            this.Topping_Olives.Location = new System.Drawing.Point(105, 49);
            this.Topping_Olives.Name = "Topping_Olives";
            this.Topping_Olives.Size = new System.Drawing.Size(55, 17);
            this.Topping_Olives.TabIndex = 4;
            this.Topping_Olives.Tag = "5";
            this.Topping_Olives.Text = "Olives";
            this.Topping_Olives.UseVisualStyleBackColor = true;
            this.Topping_Olives.CheckedChanged += new System.EventHandler(this.Topping_Olives_CheckedChanged);
            // 
            // Topping_Onion
            // 
            this.Topping_Onion.AutoSize = true;
            this.Topping_Onion.Location = new System.Drawing.Point(105, 19);
            this.Topping_Onion.Name = "Topping_Onion";
            this.Topping_Onion.Size = new System.Drawing.Size(54, 17);
            this.Topping_Onion.TabIndex = 3;
            this.Topping_Onion.Tag = "5";
            this.Topping_Onion.Text = "Onion";
            this.Topping_Onion.UseVisualStyleBackColor = true;
            this.Topping_Onion.CheckedChanged += new System.EventHandler(this.Topping_Onion_CheckedChanged);
            // 
            // Topping_Tomatos
            // 
            this.Topping_Tomatos.AutoSize = true;
            this.Topping_Tomatos.Location = new System.Drawing.Point(7, 79);
            this.Topping_Tomatos.Name = "Topping_Tomatos";
            this.Topping_Tomatos.Size = new System.Drawing.Size(67, 17);
            this.Topping_Tomatos.TabIndex = 2;
            this.Topping_Tomatos.Tag = "5";
            this.Topping_Tomatos.Text = "Tomatos";
            this.Topping_Tomatos.UseVisualStyleBackColor = true;
            this.Topping_Tomatos.CheckedChanged += new System.EventHandler(this.Topping_Tomatos_CheckedChanged);
            // 
            // Topping_Mashroom
            // 
            this.Topping_Mashroom.AutoSize = true;
            this.Topping_Mashroom.Location = new System.Drawing.Point(7, 50);
            this.Topping_Mashroom.Name = "Topping_Mashroom";
            this.Topping_Mashroom.Size = new System.Drawing.Size(75, 17);
            this.Topping_Mashroom.TabIndex = 1;
            this.Topping_Mashroom.Tag = "5";
            this.Topping_Mashroom.Text = "Mashroum";
            this.Topping_Mashroom.UseVisualStyleBackColor = true;
            this.Topping_Mashroom.CheckedChanged += new System.EventHandler(this.Topping_Mashroom_CheckedChanged);
            // 
            // Toping_Extracheese
            // 
            this.Toping_Extracheese.AutoSize = true;
            this.Toping_Extracheese.Location = new System.Drawing.Point(7, 20);
            this.Toping_Extracheese.Name = "Toping_Extracheese";
            this.Toping_Extracheese.Size = new System.Drawing.Size(88, 17);
            this.Toping_Extracheese.TabIndex = 0;
            this.Toping_Extracheese.Tag = "5";
            this.Toping_Extracheese.Text = "Extra cheese";
            this.Toping_Extracheese.UseVisualStyleBackColor = true;
            this.Toping_Extracheese.CheckedChanged += new System.EventHandler(this.Toping_Extracheese_CheckedChanged);
            // 
            // Where_to_eat_group
            // 
            this.Where_to_eat_group.Controls.Add(this.to_takeout);
            this.Where_to_eat_group.Controls.Add(this.to_eat_in);
            this.Where_to_eat_group.Location = new System.Drawing.Point(235, 254);
            this.Where_to_eat_group.Name = "Where_to_eat_group";
            this.Where_to_eat_group.Size = new System.Drawing.Size(171, 101);
            this.Where_to_eat_group.TabIndex = 3;
            this.Where_to_eat_group.TabStop = false;
            this.Where_to_eat_group.Text = "Where to Eat";
            // 
            // to_takeout
            // 
            this.to_takeout.AutoSize = true;
            this.to_takeout.Location = new System.Drawing.Point(105, 35);
            this.to_takeout.Name = "to_takeout";
            this.to_takeout.Size = new System.Drawing.Size(64, 17);
            this.to_takeout.TabIndex = 1;
            this.to_takeout.TabStop = true;
            this.to_takeout.Tag = "0";
            this.to_takeout.Text = "take out";
            this.to_takeout.UseVisualStyleBackColor = true;
            this.to_takeout.CheckedChanged += new System.EventHandler(this.to_takeout_CheckedChanged);
            // 
            // to_eat_in
            // 
            this.to_eat_in.AutoSize = true;
            this.to_eat_in.Location = new System.Drawing.Point(7, 35);
            this.to_eat_in.Name = "to_eat_in";
            this.to_eat_in.Size = new System.Drawing.Size(52, 17);
            this.to_eat_in.TabIndex = 0;
            this.to_eat_in.TabStop = true;
            this.to_eat_in.Tag = "0";
            this.to_eat_in.Text = "Eat in";
            this.to_eat_in.UseVisualStyleBackColor = true;
            this.to_eat_in.CheckedChanged += new System.EventHandler(this.to_eat_in_CheckedChanged);
            // 
            // Order_Pizza
            // 
            this.Order_Pizza.Location = new System.Drawing.Point(242, 378);
            this.Order_Pizza.Name = "Order_Pizza";
            this.Order_Pizza.Size = new System.Drawing.Size(116, 49);
            this.Order_Pizza.TabIndex = 4;
            this.Order_Pizza.Text = "Order Pizza";
            this.Order_Pizza.UseVisualStyleBackColor = true;
            this.Order_Pizza.Click += new System.EventHandler(this.Order_Pizza_Click);
            // 
            // Reset_Form
            // 
            this.Reset_Form.Location = new System.Drawing.Point(378, 378);
            this.Reset_Form.Name = "Reset_Form";
            this.Reset_Form.Size = new System.Drawing.Size(116, 49);
            this.Reset_Form.TabIndex = 5;
            this.Reset_Form.Text = "Reset Form";
            this.Reset_Form.UseVisualStyleBackColor = true;
            this.Reset_Form.Click += new System.EventHandler(this.Reset_Form_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.Where_to_eat_result);
            this.groupBox5.Controls.Add(this.Crust_Type_result);
            this.groupBox5.Controls.Add(this.Topping_group_result);
            this.groupBox5.Controls.Add(this.Sieze_group_result);
            this.groupBox5.Location = new System.Drawing.Point(534, 95);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(399, 231);
            this.groupBox5.TabIndex = 4;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Order Sammary";
            // 
            // Where_to_eat_result
            // 
            this.Where_to_eat_result.Controls.Add(this.Wheretoeat_textBox);
            this.Where_to_eat_result.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Where_to_eat_result.Location = new System.Drawing.Point(6, 183);
            this.Where_to_eat_result.Name = "Where_to_eat_result";
            this.Where_to_eat_result.Size = new System.Drawing.Size(393, 47);
            this.Where_to_eat_result.TabIndex = 8;
            this.Where_to_eat_result.TabStop = false;
            this.Where_to_eat_result.Text = "Where to eat";
            // 
            // Wheretoeat_textBox
            // 
            this.Wheretoeat_textBox.Location = new System.Drawing.Point(22, 19);
            this.Wheretoeat_textBox.Name = "Wheretoeat_textBox";
            this.Wheretoeat_textBox.Size = new System.Drawing.Size(371, 20);
            this.Wheretoeat_textBox.TabIndex = 3;
            // 
            // Crust_Type_result
            // 
            this.Crust_Type_result.Controls.Add(this.Crust_type_textbox);
            this.Crust_Type_result.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Crust_Type_result.Location = new System.Drawing.Point(6, 130);
            this.Crust_Type_result.Name = "Crust_Type_result";
            this.Crust_Type_result.Size = new System.Drawing.Size(393, 47);
            this.Crust_Type_result.TabIndex = 7;
            this.Crust_Type_result.TabStop = false;
            this.Crust_Type_result.Text = "Crust type";
            // 
            // Crust_type_textbox
            // 
            this.Crust_type_textbox.Location = new System.Drawing.Point(22, 19);
            this.Crust_type_textbox.Name = "Crust_type_textbox";
            this.Crust_type_textbox.Size = new System.Drawing.Size(371, 20);
            this.Crust_type_textbox.TabIndex = 2;
            // 
            // Topping_group_result
            // 
            this.Topping_group_result.Controls.Add(this.Topping_textBox);
            this.Topping_group_result.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Topping_group_result.Location = new System.Drawing.Point(6, 77);
            this.Topping_group_result.Name = "Topping_group_result";
            this.Topping_group_result.Size = new System.Drawing.Size(393, 47);
            this.Topping_group_result.TabIndex = 6;
            this.Topping_group_result.TabStop = false;
            this.Topping_group_result.Text = "Topping";
            // 
            // Topping_textBox
            // 
            this.Topping_textBox.Location = new System.Drawing.Point(22, 21);
            this.Topping_textBox.Name = "Topping_textBox";
            this.Topping_textBox.Size = new System.Drawing.Size(371, 20);
            this.Topping_textBox.TabIndex = 1;
            // 
            // Sieze_group_result
            // 
            this.Sieze_group_result.Controls.Add(this.Size_result);
            this.Sieze_group_result.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Sieze_group_result.Location = new System.Drawing.Point(6, 24);
            this.Sieze_group_result.Name = "Sieze_group_result";
            this.Sieze_group_result.Size = new System.Drawing.Size(393, 47);
            this.Sieze_group_result.TabIndex = 5;
            this.Sieze_group_result.TabStop = false;
            this.Sieze_group_result.Text = "Size";
            // 
            // Size_result
            // 
            this.Size_result.Location = new System.Drawing.Point(22, 19);
            this.Size_result.Name = "Size_result";
            this.Size_result.Size = new System.Drawing.Size(371, 20);
            this.Size_result.TabIndex = 0;
            this.Size_result.TextChanged += new System.EventHandler(this.Size_result_TextChanged);
            // 
            // groupBox10
            // 
            this.groupBox10.Controls.Add(this.Price);
            this.groupBox10.Font = new System.Drawing.Font("Ravie", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.groupBox10.Location = new System.Drawing.Point(534, 332);
            this.groupBox10.Name = "groupBox10";
            this.groupBox10.Size = new System.Drawing.Size(224, 127);
            this.groupBox10.TabIndex = 6;
            this.groupBox10.TabStop = false;
            this.groupBox10.Text = "Price";
            // 
            // Price
            // 
            this.Price.Location = new System.Drawing.Point(28, 56);
            this.Price.Name = "Price";
            this.Price.Size = new System.Drawing.Size(184, 57);
            this.Price.TabIndex = 4;
            this.Price.Tag = "0";
            this.Price.TextChanged += new System.EventHandler(this.Price_TextChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(945, 471);
            this.Controls.Add(this.groupBox10);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.Reset_Form);
            this.Controls.Add(this.Order_Pizza);
            this.Controls.Add(this.Where_to_eat_group);
            this.Controls.Add(this.Topping_group);
            this.Controls.Add(this.Crust_Typegroup);
            this.Controls.Add(this.Size_group);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Size_group.ResumeLayout(false);
            this.Size_group.PerformLayout();
            this.Crust_Typegroup.ResumeLayout(false);
            this.Crust_Typegroup.PerformLayout();
            this.Topping_group.ResumeLayout(false);
            this.Topping_group.PerformLayout();
            this.Where_to_eat_group.ResumeLayout(false);
            this.Where_to_eat_group.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.Where_to_eat_result.ResumeLayout(false);
            this.Where_to_eat_result.PerformLayout();
            this.Crust_Type_result.ResumeLayout(false);
            this.Crust_Type_result.PerformLayout();
            this.Topping_group_result.ResumeLayout(false);
            this.Topping_group_result.PerformLayout();
            this.Sieze_group_result.ResumeLayout(false);
            this.Sieze_group_result.PerformLayout();
            this.groupBox10.ResumeLayout(false);
            this.groupBox10.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox Size_group;
        private System.Windows.Forms.RadioButton Size_large;
        private System.Windows.Forms.RadioButton Size_meduim;
        private System.Windows.Forms.RadioButton Size_Small;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.GroupBox Crust_Typegroup;
        private System.Windows.Forms.RadioButton Crust_thin;
        private System.Windows.Forms.RadioButton Crust_thick;
        private System.Windows.Forms.GroupBox Topping_group;
        private System.Windows.Forms.CheckBox Topping_pepper;
        private System.Windows.Forms.CheckBox Topping_Olives;
        private System.Windows.Forms.CheckBox Topping_Onion;
        private System.Windows.Forms.CheckBox Topping_Tomatos;
        private System.Windows.Forms.CheckBox Topping_Mashroom;
        private System.Windows.Forms.CheckBox Toping_Extracheese;
        private System.Windows.Forms.GroupBox Where_to_eat_group;
        private System.Windows.Forms.RadioButton to_takeout;
        private System.Windows.Forms.RadioButton to_eat_in;
        private System.Windows.Forms.Button Order_Pizza;
        private System.Windows.Forms.Button Reset_Form;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.GroupBox Where_to_eat_result;
        private System.Windows.Forms.TextBox Wheretoeat_textBox;
        private System.Windows.Forms.GroupBox Crust_Type_result;
        private System.Windows.Forms.TextBox Crust_type_textbox;
        private System.Windows.Forms.GroupBox Topping_group_result;
        private System.Windows.Forms.TextBox Topping_textBox;
        private System.Windows.Forms.GroupBox Sieze_group_result;
        private System.Windows.Forms.TextBox Size_result;
        private System.Windows.Forms.GroupBox groupBox10;
        public System.Windows.Forms.TextBox Price;
    }
}

