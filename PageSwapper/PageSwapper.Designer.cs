namespace PageSwapper
{
    partial class PageSwapper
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
            this.radioBtnFIFO = new System.Windows.Forms.RadioButton();
            this.radioBtnLRU = new System.Windows.Forms.RadioButton();
            this.radioBtnLFU = new System.Windows.Forms.RadioButton();
            this.radioBtnOptimal = new System.Windows.Forms.RadioButton();
            this.pageInputTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pageExecuteButton = new System.Windows.Forms.Button();
            this.pageDataView = new System.Windows.Forms.DataGridView();
            this.frameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cache1Column = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cache2Column = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cache3Column = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.faultBoolColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.faultCountColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.pageDataView)).BeginInit();
            this.SuspendLayout();
            // 
            // radioBtnFIFO
            // 
            this.radioBtnFIFO.AutoSize = true;
            this.radioBtnFIFO.Location = new System.Drawing.Point(12, 143);
            this.radioBtnFIFO.Name = "radioBtnFIFO";
            this.radioBtnFIFO.Size = new System.Drawing.Size(120, 20);
            this.radioBtnFIFO.TabIndex = 0;
            this.radioBtnFIFO.TabStop = true;
            this.radioBtnFIFO.Text = "First In, First Out";
            this.radioBtnFIFO.UseVisualStyleBackColor = true;
            // 
            // radioBtnLRU
            // 
            this.radioBtnLRU.AutoSize = true;
            this.radioBtnLRU.Location = new System.Drawing.Point(12, 198);
            this.radioBtnLRU.Name = "radioBtnLRU";
            this.radioBtnLRU.Size = new System.Drawing.Size(145, 20);
            this.radioBtnLRU.TabIndex = 1;
            this.radioBtnLRU.TabStop = true;
            this.radioBtnLRU.Text = "Last Recently Used";
            this.radioBtnLRU.UseVisualStyleBackColor = true;
            // 
            // radioBtnLFU
            // 
            this.radioBtnLFU.AutoSize = true;
            this.radioBtnLFU.Location = new System.Drawing.Point(12, 256);
            this.radioBtnLFU.Name = "radioBtnLFU";
            this.radioBtnLFU.Size = new System.Drawing.Size(163, 20);
            this.radioBtnLFU.TabIndex = 2;
            this.radioBtnLFU.TabStop = true;
            this.radioBtnLFU.Text = "Least Frequently Used";
            this.radioBtnLFU.UseVisualStyleBackColor = true;
            // 
            // radioBtnOptimal
            // 
            this.radioBtnOptimal.AutoSize = true;
            this.radioBtnOptimal.Location = new System.Drawing.Point(12, 313);
            this.radioBtnOptimal.Name = "radioBtnOptimal";
            this.radioBtnOptimal.Size = new System.Drawing.Size(74, 20);
            this.radioBtnOptimal.TabIndex = 3;
            this.radioBtnOptimal.TabStop = true;
            this.radioBtnOptimal.Text = "Optimal";
            this.radioBtnOptimal.UseVisualStyleBackColor = true;
            // 
            // pageInputTextBox
            // 
            this.pageInputTextBox.Location = new System.Drawing.Point(22, 52);
            this.pageInputTextBox.Name = "pageInputTextBox";
            this.pageInputTextBox.Size = new System.Drawing.Size(153, 22);
            this.pageInputTextBox.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Input Pages:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(22, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Strategies:";
            // 
            // pageExecuteButton
            // 
            this.pageExecuteButton.Location = new System.Drawing.Point(57, 377);
            this.pageExecuteButton.Name = "pageExecuteButton";
            this.pageExecuteButton.Size = new System.Drawing.Size(75, 32);
            this.pageExecuteButton.TabIndex = 7;
            this.pageExecuteButton.Text = "Page";
            this.pageExecuteButton.UseVisualStyleBackColor = true;
            this.pageExecuteButton.Click += new System.EventHandler(this.pageExecuteButton_Click);
            // 
            // pageDataView
            // 
            this.pageDataView.AllowUserToAddRows = false;
            this.pageDataView.AllowUserToDeleteRows = false;
            this.pageDataView.AllowUserToResizeColumns = false;
            this.pageDataView.AllowUserToResizeRows = false;
            this.pageDataView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pageDataView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.pageDataView.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            this.pageDataView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.pageDataView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.frameColumn,
            this.cache1Column,
            this.cache2Column,
            this.cache3Column,
            this.faultBoolColumn,
            this.faultCountColumn});
            this.pageDataView.Location = new System.Drawing.Point(226, 33);
            this.pageDataView.Name = "pageDataView";
            this.pageDataView.ReadOnly = true;
            this.pageDataView.RowHeadersWidth = 51;
            this.pageDataView.RowTemplate.Height = 24;
            this.pageDataView.Size = new System.Drawing.Size(578, 405);
            this.pageDataView.TabIndex = 8;
            // 
            // frameColumn
            // 
            this.frameColumn.HeaderText = "Frame";
            this.frameColumn.MinimumWidth = 6;
            this.frameColumn.Name = "frameColumn";
            this.frameColumn.ReadOnly = true;
            this.frameColumn.Width = 75;
            // 
            // cache1Column
            // 
            this.cache1Column.HeaderText = "Cache #1";
            this.cache1Column.MinimumWidth = 6;
            this.cache1Column.Name = "cache1Column";
            this.cache1Column.ReadOnly = true;
            this.cache1Column.Width = 92;
            // 
            // cache2Column
            // 
            this.cache2Column.HeaderText = "Cache #2";
            this.cache2Column.MinimumWidth = 6;
            this.cache2Column.Name = "cache2Column";
            this.cache2Column.ReadOnly = true;
            this.cache2Column.Width = 92;
            // 
            // cache3Column
            // 
            this.cache3Column.HeaderText = "Cache #3";
            this.cache3Column.MinimumWidth = 6;
            this.cache3Column.Name = "cache3Column";
            this.cache3Column.ReadOnly = true;
            this.cache3Column.Width = 92;
            // 
            // faultBoolColumn
            // 
            this.faultBoolColumn.HeaderText = "Fault?";
            this.faultBoolColumn.MinimumWidth = 6;
            this.faultBoolColumn.Name = "faultBoolColumn";
            this.faultBoolColumn.ReadOnly = true;
            this.faultBoolColumn.Width = 72;
            // 
            // faultCountColumn
            // 
            this.faultCountColumn.HeaderText = "Fault Count";
            this.faultCountColumn.MinimumWidth = 6;
            this.faultCountColumn.Name = "faultCountColumn";
            this.faultCountColumn.ReadOnly = true;
            this.faultCountColumn.Width = 102;
            // 
            // PageSwapper
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(825, 450);
            this.Controls.Add(this.pageDataView);
            this.Controls.Add(this.pageExecuteButton);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pageInputTextBox);
            this.Controls.Add(this.radioBtnOptimal);
            this.Controls.Add(this.radioBtnLFU);
            this.Controls.Add(this.radioBtnLRU);
            this.Controls.Add(this.radioBtnFIFO);
            this.Name = "PageSwapper";
            this.Text = "Page Swapper";
            ((System.ComponentModel.ISupportInitialize)(this.pageDataView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton radioBtnFIFO;
        private System.Windows.Forms.RadioButton radioBtnLRU;
        private System.Windows.Forms.RadioButton radioBtnLFU;
        private System.Windows.Forms.RadioButton radioBtnOptimal;
        private System.Windows.Forms.TextBox pageInputTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button pageExecuteButton;
        private System.Windows.Forms.DataGridView pageDataView;
        private System.Windows.Forms.DataGridViewTextBoxColumn frameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cache1Column;
        private System.Windows.Forms.DataGridViewTextBoxColumn cache2Column;
        private System.Windows.Forms.DataGridViewTextBoxColumn cache3Column;
        private System.Windows.Forms.DataGridViewTextBoxColumn faultBoolColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn faultCountColumn;
    }
}

