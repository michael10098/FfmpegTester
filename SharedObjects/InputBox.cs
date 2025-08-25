using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SharedObjects
{
    public partial class InputBox : Form
    {
        /// <summary>
        /// This is a standard input box.  It can be used to get user input.
        /// </summary>
        public InputBox()
        {
            InitializeComponent();
        }

        public void SetTitle(string title)
        {
            this.Text = title;
        }

        public void SetInstructions(string instructions)
        {
            label_Instructions.Text = instructions;
        }

        public void SetInputText(string inputText)
        {
            textBox_InputText.Text = inputText;
        }

        public string GetInputText()
        {
            return textBox_InputText.Text;
        }

        /// <summary>
        /// Setup this input for for password entry.
        /// </summary>
        public void SetForPasswordInput()
        {
            textBox_InputText.Multiline = false;
            textBox_InputText.PasswordChar = '*';
        }

        private void button_Ok_Click(object sender, EventArgs e)
        {
            DialogResult = System.Windows.Forms.DialogResult.OK;
            Close();
        }

        private void button_Cancel_Click(object sender, EventArgs e)
        {
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
            Close();
        }
    }
}
