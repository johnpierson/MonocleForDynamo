using System;
using System.Collections.Generic;
using System.Linq;

namespace MonocleViewExtension.NodeSwapper
{
    internal static class NodeSwapTargetResolver
    {
        /// <summary>
        /// Picks the node a paint-brush click should act on. The node under the cursor always wins.
        /// Without one, fall back to the selection only when it is unambiguous; taking the first
        /// selected node in workspace order picks the wrong node when a whole group is selected (#78).
        /// </summary>
        public static T Resolve<T>(IEnumerable<T> nodesInWorkspaceOrder, Func<T, bool> isSelected, T clickedNode) where T : class
        {
            if (clickedNode != null) return clickedNode;
            if (nodesInWorkspaceOrder == null || isSelected == null) return null;

            var selected = nodesInWorkspaceOrder.Where(isSelected).Take(2).ToList();
            return selected.Count == 1 ? selected[0] : null;
        }
    }
}
