namespace MyNotepad
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog fdl = new OpenFileDialog();
            fdl.Title = "Open a text file";
            fdl.Filter = "Text Documents (*.txt)|*.txt|All Files (*.*)|*.*";
            if (fdl.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.LoadFile(fdl.FileName, RichTextBoxStreamType.PlainText);
                this.Text = fdl.FileName;
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sv = new SaveFileDialog();
            sv.Title = "Save Your file";
            sv.Filter = "Text Documents (*.txt)|*.txt|All Files (*.*)|*.*";
            if (sv.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SaveFile(sv.FileName, RichTextBoxStreamType.PlainText);
                this.Text = sv.FileName;
            }
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sv = new SaveFileDialog();
            sv.Title = "Save Your file";
            sv.Filter = "Text Documents (*.txt)|*.txt|All Files (*.*)|*.*";
            if (sv.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SaveFile(sv.FileName, RichTextBoxStreamType.PlainText);
                this.Text = sv.FileName;
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Copy();
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Cut();
        }

        private void pastToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Paste();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            richTextBox1.Undo();
        }

        private void reduToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox1.CanRedo)
            {
                richTextBox1.Redo();
            }
            else
            {
                MessageBox.Show("Nothing to redo.", "Redo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectAll();
        }

        private void selectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Select();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }

        private void dateTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string s = DateTime.Now.ToString(); // get current date and time
            richTextBox1.Text = richTextBox1.Text + " " + s; // append to existing text

        }



        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fnt = new FontDialog();
            if (fnt.ShowDialog() == DialogResult.OK)
                richTextBox1.Font = fnt.Font;
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ColorDialog fnt = new ColorDialog();
            if (fnt.ShowDialog() == DialogResult.OK)
                richTextBox1.ForeColor = fnt.Color;
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
                    MessageBox.Show(
               "Notepad Application\n" +
               "Version: 1.0.0\n" +
               "Developed by: Rohit Jadhav\n" +
               "© 2025 All Rights Reserved",
               "About Notepad",
               MessageBoxButtons.OK,
               MessageBoxIcon.Information
           );
        }
    }
}
