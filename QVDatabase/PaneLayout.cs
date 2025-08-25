using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    [Serializable]
    public class PaneLayout
    {
        public PaneLayout()
        {
            _rows = 0;
            _columns = 0;
            _leftPaneView = false;
        }

        public PaneLayout(
            uint rows,
            uint columns,
            bool leftPaneView)
        {
            _rows = rows;
            _columns = columns;
            _leftPaneView = leftPaneView;
        }

        /// <summary>
        /// Make a copy of this data.
        /// </summary>
        /// <param name="paneLayout"></param>
        public PaneLayout(PaneLayout paneLayout)
        {
            _rows = paneLayout._rows;
            _columns = paneLayout._columns;
            _leftPaneView = paneLayout._leftPaneView;
        }

        /// <summary>
        /// The number of rows in the pane layout.
        /// </summary>
        public uint Rows
        {
            get { return _rows; }
            set { _rows = value; }
        }

        /// <summary>
        /// The number of columns in the pane layout.
        /// </summary>
        public uint Columns
        {
            get { return _columns; }
            set { _columns = value; }
        }

        /// <summary>
        /// If true, then the pane layout is set up so it has a left hand hot spot view.
        /// </summary>
        public bool LeftPaneView
        {
            get { return _leftPaneView; }
            set { _leftPaneView = value; }
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            PaneLayout paneLayout = obj as PaneLayout;
            return (
                paneLayout._rows == _rows &&
                paneLayout._columns == _columns &&
                paneLayout._leftPaneView == _leftPaneView);
        }

        /// <summary>
        /// Returns the total number of panes that are contained in this PaneLayout
        /// </summary>
        /// <returns></returns>
        public uint GetTotalPanes()
        {
            // see if this pane is not a _leftPaneView
            if (_leftPaneView == false)
                // return the number of panes
                return _rows * _columns;
            else
                // This is a _leftPaneView so return the rows on the side and the
                // columns on the bottom plus one more for the big pane.
                return _rows + _columns;
        }

        public override int GetHashCode()
        {
            return (int)(_rows ^ _columns ^ (_leftPaneView == true ? 1 : 0));
        }

        /// <summary>
        /// The number of rows in the pane layout.
        /// </summary>
        private uint _rows;

        /// <summary>
        /// The number of columns in the pane layout.
        /// </summary>
        private uint _columns;

        /// <summary>
        /// If true, then the pane layout is set up so it has a left hand hot spot view.
        /// </summary>
        private bool _leftPaneView;
    }
}
