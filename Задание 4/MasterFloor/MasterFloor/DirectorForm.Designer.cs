namespace MasterFloor
{
    partial class DirectorForm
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.masterFloorGorinovDataSet = new MasterFloor.MasterFloorGorinovDataSet();
            this.eMPLOYEESBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.eMPLOYEESTableAdapter = new MasterFloor.MasterFloorGorinovDataSetTableAdapters.EMPLOYEESTableAdapter();
            this.tableAdapterManager = new MasterFloor.MasterFloorGorinovDataSetTableAdapters.TableAdapterManager();
            ((System.ComponentModel.ISupportInitialize)(this.masterFloorGorinovDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.eMPLOYEESBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(155, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "ЙоуЧувакТыДиректор";
            // 
            // masterFloorGorinovDataSet
            // 
            this.masterFloorGorinovDataSet.DataSetName = "MasterFloorGorinovDataSet";
            this.masterFloorGorinovDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // eMPLOYEESBindingSource
            // 
            this.eMPLOYEESBindingSource.DataMember = "EMPLOYEES";
            this.eMPLOYEESBindingSource.DataSource = this.masterFloorGorinovDataSet;
            // 
            // eMPLOYEESTableAdapter
            // 
            this.eMPLOYEESTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.DELIVEREDMATERIALSTableAdapter = null;
            this.tableAdapterManager.EMPLOYEESTableAdapter = this.eMPLOYEESTableAdapter;
            this.tableAdapterManager.MATERIALSTableAdapter = null;
            this.tableAdapterManager.PARTNERSTableAdapter = null;
            this.tableAdapterManager.PRODUCTSFORREQUESTSTableAdapter = null;
            this.tableAdapterManager.PRODUCTSMATERIALSTableAdapter = null;
            this.tableAdapterManager.PRODUCTSTableAdapter = null;
            this.tableAdapterManager.REQUESTSTableAdapter = null;
            this.tableAdapterManager.SUPPLIERSTableAdapter = null;
            this.tableAdapterManager.SUPPLIESTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = MasterFloor.MasterFloorGorinovDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.WORKPOSITIONSTableAdapter = null;
            // 
            // DirectorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(462, 334);
            this.Controls.Add(this.label1);
            this.Name = "DirectorForm";
            this.Text = "DirectorForm";
            this.Load += new System.EventHandler(this.DirectorForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.masterFloorGorinovDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.eMPLOYEESBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private MasterFloorGorinovDataSet masterFloorGorinovDataSet;
        private System.Windows.Forms.BindingSource eMPLOYEESBindingSource;
        private MasterFloorGorinovDataSetTableAdapters.EMPLOYEESTableAdapter eMPLOYEESTableAdapter;
        private MasterFloorGorinovDataSetTableAdapters.TableAdapterManager tableAdapterManager;
    }
}