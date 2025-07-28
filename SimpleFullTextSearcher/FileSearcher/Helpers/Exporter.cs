using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.IO;

namespace SimpleFullTextSearcher.FileSearcher.Helpers
{
  class Exporter
  {
    public static void TreeViewToTxt(TreeView treeView, String path) 
    {
      
      File.WriteAllText(path, TextExport(treeView.Nodes));
    }

    private static string TextExport(TreeNodeCollection treeNodeCollection)
    {

      StringBuilder sb = new StringBuilder();

      foreach (TreeNode treeNode in treeNodeCollection)
      {
        sb.Append($"{treeNode.Name} - {treeNode.Text}");
        if (treeNode.Nodes.Count > 0 )
        {
          sb.Append(ExportChildNodes(treeNode.Nodes));
        }
      }

      return sb.ToString();
    }
    private static string ExportChildNodes(TreeNodeCollection treeNodeCollection)
    {
      StringBuilder sb = new StringBuilder();
      foreach (TreeNode treeNode in treeNodeCollection)
      {
        sb.Append($"{treeNode.FullPath} - {treeNode.Text}\n");
        if (treeNode.Nodes.Count > 0)
        {
          sb.Append(ExportChildNodes(treeNode.Nodes));
        }
      }

      return sb.ToString();
    }
  }
}
