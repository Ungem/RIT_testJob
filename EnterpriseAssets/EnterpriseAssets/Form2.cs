using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EnterpriseAssets
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            assetTypeComboBox.Items.Clear();
            assetTypeComboBox.Items.Add("Денежные средства");
            assetTypeComboBox.Items.Add("Недвижимость");
            assetTypeComboBox.Items.Add("Физический предмет");
        }

        /// <summary>
        /// Выбранный тип актива
        /// </summary>
        internal AssetType SelectedAssetType;

        private void okButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void assetTypeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            okButton.Enabled = true;
            if (assetTypeComboBox.SelectedIndex == 0)
                SelectedAssetType = AssetType.Money;
            else if (assetTypeComboBox.SelectedIndex == 1)
                SelectedAssetType = AssetType.RealEstate;
            else if (assetTypeComboBox.SelectedIndex == 2)
                SelectedAssetType = AssetType.RealObject;
        }
    }
}
