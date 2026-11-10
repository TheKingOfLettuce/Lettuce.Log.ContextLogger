using System.Runtime.CompilerServices;
using Lettuce.Log.Context.Formatters;
using Lettuce.Log.Core;

namespace Lettuce.Log.Context {
    /// <summary>
    /// Static context logging that writes to the <see cref="Core.Log.Logger"/> global, the same way <see cref="Core.Log"/> wraps it.
    /// Fills the same {Class}, {Method} and {Line} keys as <see cref="ContextLogger"/>, with no instance needed.
    /// </summary>
    /// <remarks>
    /// The global is resolved on every call, so <see cref="Core.Log.ReassignLogger(Logger, bool)"/> is always respected.
    /// C# does not allow static classes as type arguments; inside a static class, use
    /// <c>private static readonly ContextLogger _log = ContextLogger.CreateFromGlobal(typeof(MyStaticClass));</c> instead,
    /// which also follows the global logger.
    /// </remarks>
    /// <typeparam name="T">the type to use for the context name, typically the calling class</typeparam>
    public static class ContextLog<T> {
        /// <summary>
        /// The context name formatter for <typeparamref name="T"/>, built once per closed generic type
        /// </summary>
        private static readonly ClassNameFormatter _className = new ClassNameFormatter(ContextName.FromType(typeof(T)));

        /// <summary>
        /// Logs a <see cref="LogEventLevel.VERBOSE"/> message with context info to the global logger
        /// </summary>
        /// <param name="message">the message to log</param>
        /// <param name="dynamicFormats">(optional) the list of <see cref="ILogFormatter"/> to use for log message formatting that are not a part of the logger</param>
        /// <param name="methodName">the calling method via <see cref="CallerMemberNameAttribute"/></param>
        /// <param name="lineNum">the calling line number via <see cref="CallerLineNumberAttribute"/></param>
        public static void Verbose(string message, ILogFormatter[]? dynamicFormats = null,
            [CallerMemberName]string methodName = "", [CallerLineNumber]int lineNum = -1)
            => LogMessage(LogEventLevel.VERBOSE, message, dynamicFormats, methodName, lineNum);

        /// <summary>
        /// Logs a <see cref="LogEventLevel.DEBUG"/> message with context info to the global logger
        /// </summary>
        /// <inheritdoc cref="Verbose" path="/param"/>
        public static void Debug(string message, ILogFormatter[]? dynamicFormats = null,
            [CallerMemberName]string methodName = "", [CallerLineNumber]int lineNum = -1)
            => LogMessage(LogEventLevel.DEBUG, message, dynamicFormats, methodName, lineNum);

        /// <summary>
        /// Logs a <see cref="LogEventLevel.INFORMATION"/> message with context info to the global logger
        /// </summary>
        /// <inheritdoc cref="Verbose" path="/param"/>
        public static void Info(string message, ILogFormatter[]? dynamicFormats = null,
            [CallerMemberName]string methodName = "", [CallerLineNumber]int lineNum = -1)
            => LogMessage(LogEventLevel.INFORMATION, message, dynamicFormats, methodName, lineNum);

        /// <summary>
        /// Logs a <see cref="LogEventLevel.WARNING"/> message with context info to the global logger
        /// </summary>
        /// <inheritdoc cref="Verbose" path="/param"/>
        public static void Warning(string message, ILogFormatter[]? dynamicFormats = null,
            [CallerMemberName]string methodName = "", [CallerLineNumber]int lineNum = -1)
            => LogMessage(LogEventLevel.WARNING, message, dynamicFormats, methodName, lineNum);

        /// <summary>
        /// Logs a <see cref="LogEventLevel.ERROR"/> message with context info to the global logger
        /// </summary>
        /// <inheritdoc cref="Verbose" path="/param"/>
        public static void Error(string message, ILogFormatter[]? dynamicFormats = null,
            [CallerMemberName]string methodName = "", [CallerLineNumber]int lineNum = -1)
            => LogMessage(LogEventLevel.ERROR, message, dynamicFormats, methodName, lineNum);

        /// <summary>
        /// Logs a <see cref="LogEventLevel.FATAL"/> message with context info to the global logger
        /// </summary>
        /// <inheritdoc cref="Verbose" path="/param"/>
        public static void Fatal(string message, ILogFormatter[]? dynamicFormats = null,
            [CallerMemberName]string methodName = "", [CallerLineNumber]int lineNum = -1)
            => LogMessage(LogEventLevel.FATAL, message, dynamicFormats, methodName, lineNum);

        /// <summary>
        /// Logs a message to the given log level with context info to the global logger
        /// </summary>
        /// <param name="level">the <see cref="LogEventLevel"/> to log with</param>
        /// <param name="message">the message to log</param>
        /// <param name="dynamicFormats">(optional) the list of <see cref="ILogFormatter"/> to use for log message formatting that are not a part of the logger</param>
        /// <param name="methodName">the calling method via <see cref="CallerMemberNameAttribute"/></param>
        /// <param name="lineNum">the calling line number via <see cref="CallerLineNumberAttribute"/></param>
        public static void LogMessage(LogEventLevel level, string message, ILogFormatter[]? dynamicFormats = null,
            [CallerMemberName]string methodName = "", [CallerLineNumber]int lineNum = -1) {
            Logger logger = Core.Log.Logger;
            if (logger.CurrentLevel > level) {
                return;
            }

            ContextLogger.Write(logger, level, message, dynamicFormats, _className, methodName, lineNum);
        }
    }
}
