using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;

namespace SharedObjects
{
    /// <summary>
    /// The WaitForProgram class has two public funcations CreateWaitForProgramForm and
    /// CloseWaitForProgramForm.  These two function control the startup and shutdown of
    /// the WaitForProgram form.  The WaitForProgram form runs in it own user interface
    /// thread.  This was done because the other UI thread that calls for this window to 
    /// be displayed has not yet started its Application.Run.  This allows the 
    /// WaitForProgram Application.Run to run and enables all animation in this window.
    /// All of the AutoResetEvents are used to make sure this window cleanly starts and 
    /// exits correctly.
    /// </summary>
    public partial class WaitForProgram : Form
    {
        private WaitForProgram(string message, bool percentProgress)
        {
            InitializeComponent();

            _closeWaitForProgram = false;
            label_Message.Text = message;
            if (percentProgress)
                progressBar1.Style = ProgressBarStyle.Continuous;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            // indicate that this window has been created
            _waitForProgramStarted.Set();

        }

        /// <summary>
        /// Create a WaitForProgram window.
        /// It is the CreateWaitForProgramForm and CloseWaitForProgramForm shall
        /// be called from the same thread.
        /// </summary>
        public static void CreateWaitForProgramForm(string message, bool percentProgress = false)
        {
            if (_waitThread == null)
            {
                _waitThread = new Thread(WaitForProgramThread);
                _waitThread.Name = "WaitForProgramThread";
                _waitThread.Start(new DataForThread(message, percentProgress));
                // wait for the window to be created
                _waitForProgramStarted.WaitOne();
            }
        }

        /// <summary>
        /// Place a text message on the WaitForProgramForm.  This can only be called after
        /// the CreateWaitForProgramForm has been called but before the CloseWaitForProgramForm
        /// has been called.
        /// </summary>
        /// <param name="text"></param>
        public static void PlaceTextOnWaitForProgramForm(string text)
        {
            if (_waitThread != null)
            {
                // invoke the PlaceText function on the thread that created the _waitForProgram.
                _waitForProgram.Invoke(new PlaceTextCallback(PlaceText), new object[] { text });
            }
        }

        public static void ChangePercentProgressOnWaitForProgramForm(int percentProgress)
        {
            if (_waitThread != null)
            {
                // invoke the Place percent progress thread that created the _waitForProgram.
                _waitForProgram.Invoke(new ChangePercentProgressCallback(ChangePercentProgress), new object[] { percentProgress });
            }
        }

        /// <summary>
        /// Close the WaitForProgram window.
        /// It is the CreateWaitForProgramForm and CloseWaitForProgramForm shall
        /// be called from the same thread.
        /// </summary>
        public static void CloseWaitForProgramForm()
        {
            // has the thread been created and started
            if (_waitThread != null)
            {
                // invoke the CloseForm function on the thread that created the _waitForProgram.
                _waitForProgram.BeginInvoke(new CloseFormCallback(CloseForm));

                // indicate that is now ok to close this form
                _waitForProgramOkToClose.Set();

                // wait for the WaitForProgram window to close
                _waitForProgramStopped.WaitOne();
                _waitThread = null;
            }
        }

        delegate void PlaceTextCallback(string text);
        static void PlaceText(string text)
        {
            _waitForProgram.label_Text.Text = text;
        }

        delegate void ChangePercentProgressCallback(int percentProgress);
        static void ChangePercentProgress(int percentProgress)
        {
            _waitForProgram.progressBar1.Value = percentProgress;
        }

        delegate void CloseFormCallback();
        static void CloseForm()
        {
            // wait until it is ok to close the form
            _waitForProgramOkToClose.WaitOne();

            // close the form
            _waitForProgram._closeWaitForProgram = true;
            _waitForProgram.Close();
        }

        static private void WaitForProgramThread(object data)
        {
            DataForThread dataForThread = data as DataForThread;
            _waitForProgram = new WaitForProgram(dataForThread.Message, dataForThread.PercentProgress);

            Application.Run(_waitForProgram);

            // indicate that the WaitForProgram windows has closed.
            _waitForProgramStopped.Set();
        }

        class DataForThread
        {
            public DataForThread(
                string message,
                bool percentProgress)
            {
                Message = message;
                PercentProgress = percentProgress;
            }

            public string Message;
            public bool PercentProgress;
        }

        private void WaitForProgram_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_closeWaitForProgram == false)
                e.Cancel = true;
        }

        static private Thread _waitThread = null;
        static private WaitForProgram _waitForProgram = null;
        static private AutoResetEvent _waitForProgramStarted = new AutoResetEvent(false);
        static private AutoResetEvent _waitForProgramStopped = new AutoResetEvent(false);
        static private AutoResetEvent _waitForProgramOkToClose = new AutoResetEvent(false);
        private bool _closeWaitForProgram = false;
    }
}
