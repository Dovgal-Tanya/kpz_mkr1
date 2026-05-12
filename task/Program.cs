using System;
using System.Collections.Generic;
using System.Text;

namespace CompositePattern
{
    public abstract class LightNode
    {

        public abstract string OuterHTML();
        public abstract string InnerHTML();
    }

    public class LightTextNode : LightNode
    {
        private readonly string _text;
        public LightTextNode(string text) => _text = text;

        public override string OuterHTML() => _text;
        public override string InnerHTML() => _text;
    }

    public class LightElementNode : LightNode
    {
        private readonly string _tagName;
        private readonly string _displayType;
        private readonly bool _isSelfClosing;
        private readonly List<string> _cssClasses = new List<string>();
        private readonly List<LightNode> _children = new List<LightNode>();

        public LightElementNode(string tagName, string displayType, bool isSelfClosing)
        {
            _tagName = tagName;
            _displayType = displayType;
            _isSelfClosing = isSelfClosing;
        }

        public void AddClass(string className) => _cssClasses.Add(className);
        public void AddChild(LightNode node) => _children.Add(node);

        public override string InnerHTML()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var child in _children)
            {
                sb.Append(child.OuterHTML());
            }
            return sb.ToString();
        }

        public override string OuterHTML()
        {
            StringBuilder sb = new StringBuilder();
            string classes = _cssClasses.Count > 0 ? $" class=\"{string.Join(" ", _cssClasses)}\"" : "";

            sb.Append($"<{_tagName}{classes}");

            if (_isSelfClosing)
            {
                sb.Append(" />");
            }
            else
            {
                sb.Append(">");
                sb.Append(InnerHTML());
                sb.Append($"</{_tagName}>");
            }

            return sb.ToString();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            LightElementNode table = new LightElementNode("table", "block", false);
            table.AddClass("table-dark");

            LightElementNode tr = new LightElementNode("tr", "block", false);

            LightElementNode th1 = new LightElementNode("th", "inline", false);
            th1.AddChild(new LightTextNode("Ім'я"));

            LightElementNode th2 = new LightElementNode("th", "inline", false);
            th2.AddChild(new LightTextNode("Роль"));

            tr.AddChild(th1);
            tr.AddChild(th2);
            table.AddChild(tr);

            LightElementNode row = new LightElementNode("tr", "block", false);
            LightElementNode td1 = new LightElementNode("td", "inline", false);
            td1.AddChild(new LightTextNode("Тетяна"));

            LightElementNode td2 = new LightElementNode("td", "inline", false);
            td2.AddChild(new LightTextNode("Розробниця"));

            row.AddChild(td1);
            row.AddChild(td2);
            table.AddChild(row);

            Console.WriteLine("Тест мови LightHTML ");
            Console.WriteLine("\n[InnerHTML таблиці]:");
            Console.WriteLine(table.InnerHTML());

            Console.WriteLine("\n[OuterHTML таблиці]:");
            Console.WriteLine(table.OuterHTML());
        }
    }
}