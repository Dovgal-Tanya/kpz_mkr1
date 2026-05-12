using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace CompositePattern
{
    // --- ПАТЕРН СТЕЙТ (STATE) ---
    public interface INodeState
    {
        string Render(LightElementNode node, Func<string> defaultRender);
    }

    public class VisibleState : INodeState
    {
        public string Render(LightElementNode node, Func<string> defaultRender) => defaultRender();
    }

    public class HiddenState : INodeState
    {
        public string Render(LightElementNode node, Func<string> defaultRender) => "";
    }

    public abstract class LightNode
    {
        public string Render()
        {
            OnBeforeRender();
            string html = GetHTML();
            OnAfterRender();
            return html;
        }

        protected abstract string GetHTML();
        public abstract string InnerHTML();

        protected virtual void OnBeforeRender() { }
        protected virtual void OnAfterRender() { }
    }

    public class LightTextNode : LightNode
    {
        private readonly string _text;
        public LightTextNode(string text) => _text = text;

        protected override string GetHTML() => _text;
        public override string InnerHTML() => _text;

        protected override void OnAfterRender()
        {
            Console.WriteLine($"[Hook]: Текст '{_text}' успішно додано.");
        }
    }

    public class LightElementNode : LightNode, IEnumerable<LightNode>
    {
        private readonly string _tagName;
        private readonly string _displayType;
        private readonly bool _isSelfClosing;
        private readonly List<string> _cssClasses = new List<string>();
        private readonly List<LightNode> _children = new List<LightNode>();

        // НОВЕ: Поле для стану
        private INodeState _state = new VisibleState();

        public LightElementNode(string tagName, string displayType, bool isSelfClosing)
        {
            _tagName = tagName;
            _displayType = displayType;
            _isSelfClosing = isSelfClosing;
        }

        // НОВЕ: Метод для зміни стану
        public void SetState(INodeState state) => _state = state;

        public void AddClass(string className) => _cssClasses.Add(className);
        public void RemoveClass(string className) => _cssClasses.Remove(className);
        public void AddChild(LightNode node) => _children.Add(node);

        public IEnumerator<LightNode> GetEnumerator()
        {
            foreach (var child in _children)
            {
                yield return child;
                if (child is LightElementNode element)
                {
                    foreach (var grandchild in element) yield return grandchild;
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public override string InnerHTML()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var child in _children)
            {
                sb.Append(child.Render());
            }
            return sb.ToString();
        }

        protected override string GetHTML()
        {
            // НОВЕ: Тепер рендеринг залежить від стану
            return _state.Render(this, () =>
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
            });
        }

        protected override void OnBeforeRender()
        {
            Console.WriteLine($"[Hook]: Починаємо генерацію тега <{_tagName}>...");
        }
    }

    public interface ICommand { void Execute(); void Undo(); }
    public class AddClassCommand : ICommand
    {
        private readonly LightElementNode _node;
        private readonly string _className;
        public AddClassCommand(LightElementNode node, string className) { _node = node; _className = className; }
        public void Execute() => _node.AddClass(_className);
        public void Undo() => _node.RemoveClass(_className);
    }

    public class CommandInvoker
    {
        private readonly Stack<ICommand> _commands = new Stack<ICommand>();
        public void Execute(ICommand command) { command.Execute(); _commands.Push(command); }
        public void Undo() { if (_commands.Count > 0) _commands.Pop().Undo(); }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // --- Твій стандартний Main ---
            LightElementNode table = new LightElementNode("table", "block", false);
            CommandInvoker invoker = new CommandInvoker();

            Console.WriteLine("=== ТЕСТ ПАТЕРНУ КОМАНДА ===");
            var cmd = new AddClassCommand(table, "table-dark");
            invoker.Execute(cmd);
            Console.WriteLine("Клас 'table-dark' додано через команду.");

            LightElementNode tr = new LightElementNode("tr", "block", false);
            LightElementNode th1 = new LightElementNode("th", "inline", false);
            th1.AddChild(new LightTextNode("Ім'я"));
            LightElementNode th2 = new LightElementNode("th", "inline", false);
            th2.AddChild(new LightTextNode("Роль"));

            tr.AddChild(th1);
            tr.AddChild(th2);
            table.AddChild(tr);

            Console.WriteLine("\n=== ТЕСТ ШАБЛОННОГО МЕТОДУ (Рендеринг з хуками) ===");
            string result = table.Render();

            Console.WriteLine("\n=== ТЕСТ ІТЕРАТОРА (Обхід дерева) ===");
            int count = 0;
            foreach (var node in table)
            {
                count++;
                Console.WriteLine($"{count}. Знайдено вузол: {node.GetType().Name}");
            }

            Console.WriteLine("\n=== ТЕСТ UNDO (Скасування класу таблиці) ===");
            invoker.Undo();
            Console.WriteLine("Після Undo (клас має зникнути):");
            Console.WriteLine(table.Render().Substring(0, 50) + "...");

            // --- НОВЕ: Тест патерну СТАН (додаємо в кінець твого Main) ---
            Console.WriteLine("\n=== ТЕСТ ПАТЕРНУ СТАН ===");
            Console.WriteLine("Приховуємо таблицю...");
            table.SetState(new HiddenState());
            Console.WriteLine("Результат рендеру прихованої таблиці: '" + table.Render() + "'");

            Console.WriteLine("\nПовертаємо видимість...");
            table.SetState(new VisibleState());
            Console.WriteLine(table.Render());
        }
    }
}