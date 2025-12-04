namespace Ideal_Weight
{
    public partial class IdealWeight : Form
    {
        public IdealWeight()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void IdealWeight_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }


        private void numericUpDownHeight_ValueChanged(object sender, EventArgs e)
        {
            CalBMI();
        }

        private void numericUpDownWeight_ValueChanged(object sender, EventArgs e)
        {
            CalBMI();

        }

        private void buttonStart_Click(object sender, EventArgs e)
        {

        }

        private void textBoxResult_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonStart_Click_1(object sender, EventArgs e)
        {
            //Load sample data
            var sampleData = new MLModel1.ModelInput()
            {
                Age = (float)numericUpDownAge.Value,
                Gender = comboBoxGender.SelectedItem.ToString(),
                Height = (float)numericUpDownHeight.Value,
                Weight = (float)numericUpDownWeight.Value,
                BMI = (float)Convert.ToDecimal(textBoxBMI.Text),
                PhysicalActivityLevel = (float)Convert.ToDecimal(comboBoxPAL.SelectedItem),
            };

            //Load model and predict output
            var result = MLModel1.Predict(sampleData);
            textBoxResult.Text = result.PredictedLabel;
        }

        private void CalBMI()
        {
            var Weight = numericUpDownWeight.Value;
            var Height = numericUpDownHeight.Value / 100;
            textBoxBMI.Text = (Weight / (Height * Height)).ToString();
        }

    }

}
