using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SharedObjects
{
    /// <summary>
    /// Asks a user to confirm with a yes or no.
    /// </summary>
    public class AreYouSure
    {
        /// <summary>
        /// Shows a message box that asks the user if they are sure they want to do an operation.
        /// A yes answer sets the result to true.
        /// </summary>
        public AreYouSure()
        {
            if (MessageBox.Show(
                "Are you sure?",
                "Confirm",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Hand) == DialogResult.OK)
            {
                _result = true;
            }
        }

        /// <summary>
        /// Shows a message box that asks the user if they are sure they want to do an operation.
        /// A yes answer sets the result to true.
        /// </summary>
        /// <param name="message">The message to ask.</param>
        public AreYouSure(string message)
        {
            if (MessageBox.Show(
                message,
                "Confirm",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Hand) == DialogResult.OK)
            {
                _result = true;
            }
        }

        /// <summary>
        /// Gets the result of the AreYouSure question.  True indicates a yes by the user.
        /// </summary>
        public bool Result
        {
            get { return _result; }
        }

        private bool _result = false;
    }
}
