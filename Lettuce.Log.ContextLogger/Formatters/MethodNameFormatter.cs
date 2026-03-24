using Lettuce.Log.Core;

namespace Lettuce.Log.ContextLogger.Formatters {
    internal class MethodNameFormatter : ILogFormatter {
        public const string METHOD_NAME_FORMAT_KEY = "{Method}";
        public string FormatKey => METHOD_NAME_FORMAT_KEY;

        private readonly string _methodName;

        public MethodNameFormatter(string methodName) {
            _methodName = methodName;
        }

        public string GetFormat() {
            return _methodName;
        }
    }
}