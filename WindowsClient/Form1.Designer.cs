namespace WindowsClient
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
            btLoad = new Button();
            dataFromApi = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataFromApi).BeginInit();
            SuspendLayout();
            // 
            // btLoad
            // 
            btLoad.Location = new Point(923, 58);
            btLoad.Name = "btLoad";
            btLoad.Size = new Size(429, 108);
            btLoad.TabIndex = 0;
            btLoad.Text = "LoadData";
            btLoad.UseVisualStyleBackColor = true;
            btLoad.Click += btLoad_Click;
            // 
            // dataFromApi
            // 
            dataFromApi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataFromApi.Location = new Point(251, 318);
            dataFromApi.Name = "dataFromApi";
            dataFromApi.RowHeadersWidth = 102;
            dataFromApi.Size = new Size(1792, 362);
            dataFromApi.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2163, 793);
            Controls.Add(dataFromApi);
            Controls.Add(btLoad);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataFromApi).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btLoad;
        private DataGridView dataFromApi;
    }
}
