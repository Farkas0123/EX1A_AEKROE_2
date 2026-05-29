using System.ComponentModel;
using System.IO;

namespace EX1A_AEKROE
{
    public partial class Form1 : Form
    {
        BindingList<Star> stars = new BindingList<Star>();
        BindingList<KeyValue> kv = new BindingList<KeyValue>();


        public Form1()
        {
            InitializeComponent();
        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
            try
            {
                using (StreamReader r = new StreamReader("stars_dataset.csv"))
                {
                    r.ReadLine();
                    while (!r.EndOfStream)
                    {
                        string[] line = r.ReadLine().Split(',');
                        Star s = new Star(
                            line[0],
                            int.Parse(line[1]),
                            decimal.Parse(line[2]),
                            line[3],
                            line[4]
                        );
                        stars.Add(s);
                    }
                }
                dataGridView1.DataSource = stars;
            }
            catch (Exception)
            {
                MessageBox.Show("An error occured during loading the data.", "Error");
                return;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Star s2 = new Star();
            int faliours = 0;
            if (textBoxName.Text != string.Empty)
            {
                s2.Name = textBoxName.Text;
                textBoxName.BackColor = Color.Empty;
            }
            else
            {
                textBoxName.Clear();
                textBoxName.BackColor = Color.Fuchsia;
                faliours++;
            }

            try
            {
                s2.Distance = int.Parse(textBoxDist.Text);
                textBoxDist.BackColor = Color.Empty;
            }
            catch (Exception)
            {
                textBoxDist.Clear();
                textBoxDist.BackColor = Color.Fuchsia;
                faliours++;
            }

            try
            {
                s2.Magnitude = decimal.Parse(textBoxMagn.Text);
                textBoxMagn.BackColor = Color.Empty;
            }
            catch (Exception)
            {
                textBoxMagn.Clear();
                textBoxMagn.BackColor = Color.Fuchsia;
                faliours++;
            }

            if (textBoxType.Text != string.Empty)
            {
                s2.Type = textBoxType.Text;
                textBoxType.BackColor = Color.Empty;
            }
            else
            {
                textBoxType.Clear();
                textBoxType.BackColor = Color.Fuchsia;
                faliours++;
            }

            if (textBoxConst.Text != string.Empty)
            {
                s2.Constellation = textBoxConst.Text;
                textBoxConst.BackColor = Color.Empty;
            }
            else
            {
                textBoxConst.Clear();
                textBoxConst.BackColor = Color.Fuchsia;
                faliours++;
            }

            if (faliours > 0)
            {
                MessageBox.Show("Correct the colored background parameters' format", "Error");
            }
            else
            {
                stars.Add(s2);
                textBoxName.Clear();
                textBoxDist.Clear();
                textBoxMagn.Clear();
                textBoxType.Clear();
                textBoxConst.Clear();
                MessageBox.Show("The new star was added successfully!");
            }
            return;
        }

        private void buttonStats_Click(object sender, EventArgs e)
        {
            kv.Clear();
            KeyValue kv1 = new KeyValue();
            kv1.Key = "The distance of the nearest Star";
            kv1.Value = (from x in stars
                         select x.Distance).Min().ToString();
            kv.Add(kv1);

            KeyValue kv2 = new KeyValue();
            kv2.Key = "The name of that Star is ";
            kv2.Value = (from x in stars
                         where x.Distance == int.Parse(kv1.Value)
                         select x).FirstOrDefault().Name;
            kv.Add(kv2);

            KeyValue kv3 = new KeyValue();
            kv3.Key = "Number of Stars in 'Orion' ";
            kv3.Value = (from x in stars
                         where x.Constellation == "Orion"
                         select x).Count().ToString();
            kv.Add(kv3);

            KeyValue kv4 = new KeyValue();
            kv4.Key = "Average distance of all the stars in the dataset";
            kv4.Value = (from x in stars
                         select x.Distance).Average().ToString();
            kv.Add(kv4);

            KeyValue kv5 = new KeyValue();
            kv5.Key = "The distance between the two edge of the 'galaxy'";
            kv5.Value = ((from x in stars select x.Distance).Max() - (from x in stars select x.Distance).Min()).ToString();
            kv.Add(kv5);

            KeyValue kv6 = new KeyValue();
            kv6.Key = "Number of stars with magnitude lower than 1";
            kv6.Value = (from x in stars
                         where x.Magnitude < 1
                         select x).Count().ToString();
            kv.Add(kv6);

            dataGridViewUpper.DataSource = kv;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var q1 = (from x in stars
                      where x.Constellation == "Orion"
                      orderby x.Magnitude
                      select x);
            dataGridViewBottom.DataSource = q1.ToList();
        }
    }
}
