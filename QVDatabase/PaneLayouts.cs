using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QVDatabase
{
    /// <summary>
    /// PaneLayouts defines a set of pre-defined pane layouts.
    /// </summary>
    public class PaneLayouts
    {
        /// <summary>
        /// Finds the pane associated with the paneName.  If no pane is found 
        /// then returns null.
        /// </summary>
        /// <param name="paneName"></param>
        /// <returns></returns>
        static public PaneLayout GetPaneLayout(String paneName)
        {
            return _paneLayoutDictionary[paneName];
        }

        /// <summary>
        /// Return the default pane
        /// </summary>
        /// <returns></returns>
        static public PaneLayout GetDefaultPane()
        {
            return _paneLayoutDictionary["Layout 4 Pane"];
        }

        static private PaneLayout _layoutUndefined =
            new PaneLayout(0, 0, false);

        static private Dictionary<String, PaneLayout> _paneLayoutDictionary =
            new Dictionary<String, PaneLayout>()
            {
                {"Layout 1 Pane", 
                    new PaneLayout(1, 1, false)},
                {"Layout 4 Pane", 
                    new PaneLayout(2, 2, false)},
                {"Layout 9 Pane", 
                    new PaneLayout(3, 3, false)},
                {"Layout Left Hot Spot 5", 
                    new PaneLayout(3, 3, true)},
            };
    }
}
