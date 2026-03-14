namespace ParkolohazSzimulacio
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            indításToolStripMenuItem = new ToolStripMenuItem();
            asztaliToolStripMenuItem = new ToolStripMenuItem();
            webesToolStripMenuItem = new ToolStripMenuItem();
            kilepesMenu = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { indításToolStripMenuItem, kilepesMenu });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "&File";
            // 
            // indításToolStripMenuItem
            // 
            indításToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { asztaliToolStripMenuItem, webesToolStripMenuItem });
            indításToolStripMenuItem.Name = "indításToolStripMenuItem";
            indításToolStripMenuItem.Size = new Size(180, 22);
            indításToolStripMenuItem.Text = "&Indítás";
            // 
            // asztaliToolStripMenuItem
            // 
            asztaliToolStripMenuItem.Name = "asztaliToolStripMenuItem";
            asztaliToolStripMenuItem.Size = new Size(180, 22);
            asztaliToolStripMenuItem.Text = "&Asztali";
            asztaliToolStripMenuItem.Click += asztaliToolStripMenuItem_Click;
            // 
            // webesToolStripMenuItem
            // 
            webesToolStripMenuItem.Name = "webesToolStripMenuItem";
            webesToolStripMenuItem.Size = new Size(180, 22);
            webesToolStripMenuItem.Text = "&Webes";
            // 
            // kilepesMenu
            // 
            kilepesMenu.Name = "kilepesMenu";
            kilepesMenu.Size = new Size(180, 22);
            kilepesMenu.Text = "&Kilépés";
            kilepesMenu.Click += kilepesMenu_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Parkolóház szimuláció";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem indításToolStripMenuItem;
        private ToolStripMenuItem asztaliToolStripMenuItem;
        private ToolStripMenuItem webesToolStripMenuItem;
        private ToolStripMenuItem kilepesMenu;
    }
}
