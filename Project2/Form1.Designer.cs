namespace Project2
{
    partial class fProject2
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
            System.Windows.Forms.Button btnRemoveRecipe;
            this.tbAddRecipe = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lbRecipes = new System.Windows.Forms.ListBox();
            this.btnAddRecipe = new System.Windows.Forms.Button();
            this.tbIngredients = new System.Windows.Forms.TextBox();
            this.tbInstructions = new System.Windows.Forms.TextBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            btnRemoveRecipe = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnRemoveRecipe
            // 
            btnRemoveRecipe.Location = new System.Drawing.Point(524, 337);
            btnRemoveRecipe.Name = "btnRemoveRecipe";
            btnRemoveRecipe.Size = new System.Drawing.Size(117, 32);
            btnRemoveRecipe.TabIndex = 4;
            btnRemoveRecipe.Text = "Remove Recipe";
            btnRemoveRecipe.UseVisualStyleBackColor = true;
            btnRemoveRecipe.Click += new System.EventHandler(this.btnRemoveRecipe_Click);
            // 
            // tbAddRecipe
            // 
            this.tbAddRecipe.Location = new System.Drawing.Point(506, 39);
            this.tbAddRecipe.Name = "tbAddRecipe";
            this.tbAddRecipe.Size = new System.Drawing.Size(230, 22);
            this.tbAddRecipe.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(587, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Add Recipe";
            // 
            // lbRecipes
            // 
            this.lbRecipes.FormattingEnabled = true;
            this.lbRecipes.ItemHeight = 16;
            this.lbRecipes.Location = new System.Drawing.Point(34, 52);
            this.lbRecipes.Name = "lbRecipes";
            this.lbRecipes.Size = new System.Drawing.Size(294, 308);
            this.lbRecipes.TabIndex = 2;
            this.lbRecipes.Click += new System.EventHandler(this.lbRecipes_SelectedIndexChanged);
            // 
            // btnAddRecipe
            // 
            this.btnAddRecipe.Location = new System.Drawing.Point(390, 337);
            this.btnAddRecipe.Name = "btnAddRecipe";
            this.btnAddRecipe.Size = new System.Drawing.Size(108, 32);
            this.btnAddRecipe.TabIndex = 3;
            this.btnAddRecipe.Text = "Add Recipe";
            this.btnAddRecipe.UseVisualStyleBackColor = true;
            this.btnAddRecipe.Click += new System.EventHandler(this.btnAddRecipe_Click);
            // 
            // tbIngredients
            // 
            this.tbIngredients.Location = new System.Drawing.Point(506, 98);
            this.tbIngredients.Multiline = true;
            this.tbIngredients.Name = "tbIngredients";
            this.tbIngredients.Size = new System.Drawing.Size(230, 50);
            this.tbIngredients.TabIndex = 5;
            // 
            // tbInstructions
            // 
            this.tbInstructions.Location = new System.Drawing.Point(506, 197);
            this.tbInstructions.Multiline = true;
            this.tbInstructions.Name = "tbInstructions";
            this.tbInstructions.Size = new System.Drawing.Size(230, 113);
            this.tbInstructions.TabIndex = 6;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(658, 337);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(108, 32);
            this.btnClear.TabIndex = 7;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(387, 98);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 16);
            this.label2.TabIndex = 8;
            this.label2.Text = "Add Ingredients:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(367, 39);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(122, 16);
            this.label3.TabIndex = 9;
            this.label3.Text = "Add Recipe Name:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(340, 197);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(151, 16);
            this.label4.TabIndex = 10;
            this.label4.Text = "Add Recipe Instructions:";
            // 
            // fProject2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.tbInstructions);
            this.Controls.Add(this.tbIngredients);
            this.Controls.Add(btnRemoveRecipe);
            this.Controls.Add(this.btnAddRecipe);
            this.Controls.Add(this.lbRecipes);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbAddRecipe);
            this.Name = "fProject2";
            this.Text = "Recipe Book";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbAddRecipe;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox lbRecipes;
        private System.Windows.Forms.Button btnAddRecipe;
        private System.Windows.Forms.TextBox tbIngredients;
        private System.Windows.Forms.TextBox tbInstructions;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}

