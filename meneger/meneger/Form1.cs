using Entities;
using Reposetory;
namespace meneger
{
    public partial class Form1 : Form
    {
        private CategoryReposetory categoryReposetory = new CategoryReposetory();
        private ProductReposetory productReposetory = new ProductReposetory();
        public Form1()
        {
            InitializeComponent();
            List<Category> categoryForCombo = categoryReposetory.GetCategorys();
            if (categoryForCombo != null)
            {
                foreach (Category category in categoryForCombo)
                {
                    comboBox1.Items.Add(category.CategoryName);
                }
            }

        }
        private void button2_Click(object sender, EventArgs e)
        {

            categoryReposetory.SetCategory(textBox8.Text);
            List<Category> categoryForCombo = categoryReposetory.GetCategorys();
            if (categoryForCombo != null)
            {
                comboBox1.Items.Clear();
                foreach (Category category in categoryForCombo)
                {
                    comboBox1.Items.Add(category.CategoryName);
                }
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            List<Category> categoryForCombo = categoryReposetory.GetCategorys();
            int id = 0;
            foreach (Category category in categoryForCombo)
            {
                if (category.CategoryName.Equals(comboBox1.SelectedItem))
                {
                    id = category.CategoryID;
                    break;
                }
            }
            productReposetory.SetProduct(id, textBox1.Text, textBox5.Text, Convert.ToSingle(textBox4.Text), textBox6.Text);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            List<Category> categoryFordataGridView = categoryReposetory.GetCategorys();
            dataGridView1.DataSource = categoryFordataGridView;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            List<Product> productFordataGridView = productReposetory.GetProducts();
            dataGridView1.DataSource = productFordataGridView;
        }
    }
}
