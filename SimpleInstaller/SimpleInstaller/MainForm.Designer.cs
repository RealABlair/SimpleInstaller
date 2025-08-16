
namespace SimpleInstaller
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.ControlPanel = new ABSoftware.UI.DraggablePanel();
            this.FormCaption = new ABSoftware.UI.DraggableLabel();
            this.ExitButton = new System.Windows.Forms.Button();
            this.FilePaths = new System.Windows.Forms.ListBox();
            this.BrowseButton = new System.Windows.Forms.Button();
            this.CompileButton = new System.Windows.Forms.Button();
            this.CurrentPathFolder = new System.Windows.Forms.TextBox();
            this.FolderLabel = new ABSoftware.UI.DraggableLabel();
            this.SetupNameLabel = new ABSoftware.UI.DraggableLabel();
            this.SetupName = new System.Windows.Forms.TextBox();
            this.ControlPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // ControlPanel
            // 
            this.ControlPanel.BackColor = System.Drawing.Color.SlateBlue;
            this.ControlPanel.Controls.Add(this.FormCaption);
            this.ControlPanel.Controls.Add(this.ExitButton);
            this.ControlPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.ControlPanel.Location = new System.Drawing.Point(0, 0);
            this.ControlPanel.Name = "ControlPanel";
            this.ControlPanel.Size = new System.Drawing.Size(800, 29);
            this.ControlPanel.TabIndex = 0;
            // 
            // FormCaption
            // 
            this.FormCaption.Dock = System.Windows.Forms.DockStyle.Left;
            this.FormCaption.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormCaption.ForeColor = System.Drawing.Color.White;
            this.FormCaption.Location = new System.Drawing.Point(0, 0);
            this.FormCaption.Name = "FormCaption";
            this.FormCaption.Size = new System.Drawing.Size(157, 29);
            this.FormCaption.TabIndex = 1;
            this.FormCaption.Text = "Installer Generator";
            this.FormCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ExitButton
            // 
            this.ExitButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.ExitButton.FlatAppearance.BorderSize = 2;
            this.ExitButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExitButton.ForeColor = System.Drawing.Color.White;
            this.ExitButton.Location = new System.Drawing.Point(771, 0);
            this.ExitButton.Name = "ExitButton";
            this.ExitButton.Size = new System.Drawing.Size(29, 29);
            this.ExitButton.TabIndex = 0;
            this.ExitButton.Text = "X";
            this.ExitButton.UseVisualStyleBackColor = true;
            this.ExitButton.Click += new System.EventHandler(this.ExitButton_Click);
            // 
            // FilePaths
            // 
            this.FilePaths.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.FilePaths.ForeColor = System.Drawing.Color.White;
            this.FilePaths.FormattingEnabled = true;
            this.FilePaths.Location = new System.Drawing.Point(12, 35);
            this.FilePaths.Name = "FilePaths";
            this.FilePaths.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.FilePaths.Size = new System.Drawing.Size(483, 394);
            this.FilePaths.TabIndex = 1;
            this.FilePaths.SelectedIndexChanged += new System.EventHandler(this.FilePaths_SelectedIndexChanged);
            // 
            // BrowseButton
            // 
            this.BrowseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BrowseButton.ForeColor = System.Drawing.Color.White;
            this.BrowseButton.Location = new System.Drawing.Point(501, 35);
            this.BrowseButton.Name = "BrowseButton";
            this.BrowseButton.Size = new System.Drawing.Size(137, 30);
            this.BrowseButton.TabIndex = 2;
            this.BrowseButton.Text = "Browse";
            this.BrowseButton.UseVisualStyleBackColor = true;
            this.BrowseButton.Click += new System.EventHandler(this.BrowseButton_Click);
            // 
            // CompileButton
            // 
            this.CompileButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CompileButton.ForeColor = System.Drawing.Color.White;
            this.CompileButton.Location = new System.Drawing.Point(501, 71);
            this.CompileButton.Name = "CompileButton";
            this.CompileButton.Size = new System.Drawing.Size(137, 30);
            this.CompileButton.TabIndex = 3;
            this.CompileButton.Text = "Compile";
            this.CompileButton.UseVisualStyleBackColor = true;
            this.CompileButton.Click += new System.EventHandler(this.CompileButton_Click);
            // 
            // CurrentPathFolder
            // 
            this.CurrentPathFolder.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.CurrentPathFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.CurrentPathFolder.ForeColor = System.Drawing.Color.White;
            this.CurrentPathFolder.Location = new System.Drawing.Point(501, 204);
            this.CurrentPathFolder.Multiline = true;
            this.CurrentPathFolder.Name = "CurrentPathFolder";
            this.CurrentPathFolder.Size = new System.Drawing.Size(287, 57);
            this.CurrentPathFolder.TabIndex = 4;
            this.CurrentPathFolder.TextChanged += new System.EventHandler(this.CurrentPathFolder_TextChanged);
            // 
            // FolderLabel
            // 
            this.FolderLabel.AutoSize = true;
            this.FolderLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FolderLabel.ForeColor = System.Drawing.Color.White;
            this.FolderLabel.Location = new System.Drawing.Point(501, 188);
            this.FolderLabel.Name = "FolderLabel";
            this.FolderLabel.Size = new System.Drawing.Size(208, 13);
            this.FolderLabel.TabIndex = 5;
            this.FolderLabel.Text = "File extraction folder (e.g \'Folder\\\'):";
            // 
            // SetupNameLabel
            // 
            this.SetupNameLabel.AutoSize = true;
            this.SetupNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SetupNameLabel.ForeColor = System.Drawing.Color.White;
            this.SetupNameLabel.Location = new System.Drawing.Point(501, 391);
            this.SetupNameLabel.Name = "SetupNameLabel";
            this.SetupNameLabel.Size = new System.Drawing.Size(78, 13);
            this.SetupNameLabel.TabIndex = 7;
            this.SetupNameLabel.Text = "Setup name:";
            // 
            // SetupName
            // 
            this.SetupName.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.SetupName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SetupName.ForeColor = System.Drawing.Color.White;
            this.SetupName.Location = new System.Drawing.Point(501, 407);
            this.SetupName.Name = "SetupName";
            this.SetupName.Size = new System.Drawing.Size(287, 22);
            this.SetupName.TabIndex = 6;
            this.SetupName.Text = "setup.exe";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.SetupNameLabel);
            this.Controls.Add(this.SetupName);
            this.Controls.Add(this.FolderLabel);
            this.Controls.Add(this.CurrentPathFolder);
            this.Controls.Add(this.CompileButton);
            this.Controls.Add(this.BrowseButton);
            this.Controls.Add(this.FilePaths);
            this.Controls.Add(this.ControlPanel);
            this.Name = "MainForm";
            this.Text = "Installer Generator";
            this.ControlPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ABSoftware.UI.DraggablePanel ControlPanel;
        private System.Windows.Forms.Button ExitButton;
        private ABSoftware.UI.DraggableLabel FormCaption;
        private System.Windows.Forms.ListBox FilePaths;
        private System.Windows.Forms.Button BrowseButton;
        private System.Windows.Forms.Button CompileButton;
        private System.Windows.Forms.TextBox CurrentPathFolder;
        private ABSoftware.UI.DraggableLabel FolderLabel;
        private ABSoftware.UI.DraggableLabel SetupNameLabel;
        private System.Windows.Forms.TextBox SetupName;
    }
}

