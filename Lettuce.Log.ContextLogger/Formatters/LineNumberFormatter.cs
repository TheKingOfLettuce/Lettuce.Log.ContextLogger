using Lettuce.Log.Core;

namespace Lettuce.Log.ContextLogger.Formatters {
    internal class LineNumberFormatter : ILogFormatter {
        public const string LINE_NUMBER_FORMAT_KEY = "{Line}";
        public string FormatKey => LINE_NUMBER_FORMAT_KEY;

        private readonly int _lineNumber;

        public LineNumberFormatter(int lineNumber) {
            _lineNumber = lineNumber;
        }

        public string GetFormat() {
            return _lineNumber.ToString();
        }
    }
}