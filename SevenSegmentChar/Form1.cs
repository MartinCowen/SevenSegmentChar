// Application to allow characters to be designed using 7 segment display
// Sets of characters can be saved into files and exported as .h files for embedded C programs to use

namespace SevenSegmentChar
{
    public partial class Form1 : Form
    {
        public class data_t
        {
            public string c;
            public bool[] segs = new bool[7];           
        };

        List<data_t> datas = new List<data_t>();
        data_t current = new data_t();

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {  
            for (int i = 0; i < 10; i++)
            {
                data_t d = new data_t();
                d.c = i.ToString();
                datas.Add(d);
            }
            display.segs_changed += display_segs_changed;
            RefreshList();
        }

        private void RefreshList()
        {
            cmbList.Items.Clear();
            foreach (data_t d in datas)
            {
                cmbList.Items.Add(d.c);
            }
            ShowSegments(current);
        }

        private void display_segs_changed(object? sender, EventArgs e)
        {
            current.segs = display.GetSegsOn();
        }

        private void cmbList_SelectedIndexChanged(object sender, EventArgs e)
        {
            current = datas[cmbList.SelectedIndex];
            ShowSegments(current);
        }

        private void ShowSegments(data_t data)
        {
            display.SetSegsOn( current.segs);
        }

        private void btnSet_Click(object sender, EventArgs e)
        {
            if (cmbList.Items.Count < 0 || cmbList.SelectedIndex < 0 || cmbList.SelectedIndex > datas.Count)
                return;

            current.c = cmbList.Items[cmbList.SelectedIndex].ToString();
            datas[cmbList.SelectedIndex] = current;

        }

        private string MakeSaveFile()
        {
            string s = string.Empty;
            foreach (data_t d in datas)
            {
                s += d.c + ',';
                for (int i = 0; i < 7; i++)
                {
                    s += d.segs[i].ToString() + ",";
                }
                s = s.Remove(s.Length - 1) + '\n';               
            }
            return s;
        }

        private bool OpenSaveFile(string filecontents)
        {
            string[] line = filecontents.Split('\n');
            if (line.Length > 0)
            {
                datas.Clear();
                foreach (string c in line)
                {
                    if (c != String.Empty)
                    {
                        string[] segs = c.Split(',');
                        if (segs.Length != 8)
                            return false;
                        data_t data = new data_t();
                        data.c = segs[0].ToString();
                        for (int i = 0; i < 7; i++)
                        {
                            data.segs[i] = Convert.ToBoolean(segs[i+1].ToString());
                        }

                        datas.Add(data);
                    }
                }
                RefreshList();
                return true;
            }
            return false;
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt";
            saveFileDialog.Title = "Save as...";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filename = saveFileDialog.FileName;
                try
                {
                    File.WriteAllText(filename, MakeSaveFile());
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Text Files (*.txt)|*.txt";
            openFileDialog.Multiselect = false;
            openFileDialog.Title = "Open File";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filename = openFileDialog.FileName;
                if (!OpenSaveFile(File.ReadAllText(filename)))
                {
                    MessageBox.Show(filename + " was not parsed!");
                }
            }
        }

        private int BoolsToInt(data_t d)
        {
            int b = 0;
            if (chkExportSegGMSB.Checked)
            {
                b |= d.segs[0] ? 1 : 0;
                b |= d.segs[1] ? 2 : 0;
                b |= d.segs[2] ? 4 : 0;
                b |= d.segs[3] ? 8 : 0;
                b |= d.segs[4] ? 16 : 0;
                b |= d.segs[5] ? 32 : 0;
                b |= d.segs[6] ? 64 : 0;
            }
            else
            {
                b |= d.segs[0] ? 64 : 0;
                b |= d.segs[1] ? 32 : 0;
                b |= d.segs[2] ? 16 : 0;
                b |= d.segs[3] ? 8 : 0;
                b |= d.segs[4] ? 4 : 0;
                b |= d.segs[5] ? 2 : 0;
                b |= d.segs[6] ? 1 : 0;
            }
            return b;
        }

        private string MakeHFile()
        {
            string s = string.Empty;
            foreach (data_t d in datas)
            {
                string line = "    {\"" + d.c + "\", " + BoolsToInt(d).ToString() + "}," + Environment.NewLine;
                s = s + line;
            }
            return s;
        }

        private void exportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Header files (*.h)|*.h";
            saveFileDialog.Title = "Save as...";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filename = saveFileDialog.FileName;
                try
                {
                    File.WriteAllText(filename, MakeHFile());
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //check for dups, else add as new
            foreach (data_t d in datas)
            {
                if (d.c == txtAdd.Text)
                {
                    MessageBox.Show(d.c + " already exists!");
                    return;
                }
            }
            data_t dn = new data_t();
            dn.c = txtAdd.Text;
            datas.Add(dn);
            txtAdd.Text = String.Empty;
            RefreshList();
        }

        private void txtAdd_TextChanged(object sender, EventArgs e)
        {
            if (txtAdd.Text.Trim() == String.Empty)
                btnAdd.Enabled = false;
            else
                btnAdd.Enabled = true;
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (cmbList.Items.Count < 0 || cmbList.SelectedIndex < 0 || cmbList.SelectedIndex > datas.Count)
                return;

            foreach (data_t d in datas)
            {
                if (d.c == cmbList.Items[cmbList.SelectedIndex].ToString())
                {
                    datas.Remove(d);
                    RefreshList();
                    return;
                }
            }
        }
    }
}
