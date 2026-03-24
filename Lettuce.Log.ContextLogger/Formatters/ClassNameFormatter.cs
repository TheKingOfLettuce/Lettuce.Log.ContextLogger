using Lettuce.Log.Core;

namespace Lettuce.Log.ContextLogger.Formatters {
    internal class ClassNameFormatter : ILogFormatter {
        public const string CLASS_NAME_FORMAT_KEY = "{Class}";
        public string FormatKey => CLASS_NAME_FORMAT_KEY;

        private readonly string _className;

        public ClassNameFormatter(string className) {
            _className = className;
        }

        public string GetFormat() {
            return _className;
        }
    }
}