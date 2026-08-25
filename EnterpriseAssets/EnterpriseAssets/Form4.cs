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
    public partial class Form4 : Form
    {
        public Form4(AssetType assetType)
        {
            InitializeComponent();
            primatyPriceLabel.Text = assetType == AssetType.RealEstate ? "Оценочная стоимость" : "Рыночная стоимость";
            propertyLabel.Text = assetType == AssetType.RealEstate ? "Год строительства" : "Количество";
            measureLabel.Visible = assetType == AssetType.RealObject;
            measureTextBox.Visible = assetType == AssetType.RealObject;
            adressLabel.Visible = assetType == AssetType.RealEstate;
            adressTextBox.Visible = assetType == AssetType.RealEstate;
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
