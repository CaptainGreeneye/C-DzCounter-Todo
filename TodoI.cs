using System;


namespace DzTodoItem
{
    public class TodoItem
    {
        private string _title;
        private bool _isDone;
        public string Title => _title;
        public bool IsDone => _isDone;
        public TodoItem(string title) : this(title, false) { }
        public TodoItem(string title, bool isDone)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Тайтл не може бути порожнім.", nameof(title));

            this._title = title;
            this._isDone = isDone;
        }

        public void MarkDone()
        {
            this._isDone = true;
        }

        public void MarkUndone()
        {
            this._isDone = false;
        }

        public bool TryRename(string newTitle)
        {
            if (string.IsNullOrWhiteSpace(newTitle))
                return false;

            this._title = newTitle;
            return true;
        }

        public override string ToString()
        {
            return $"{(IsDone ? "[x]" : "[ ]")} {Title}";
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            var item = new TodoItem("Sample Task");
            Console.WriteLine(item);

            item.MarkDone();
            Console.WriteLine(item);
        }
    }
}