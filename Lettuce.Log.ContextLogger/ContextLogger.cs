using System;
using System.Runtime.CompilerServices;
using Lettuce.Log.ContextLogger.Formatters;
using Lettuce.Log.Core;

namespace Lettuce.Log.ContextLogger {
    /// <summary>
    /// A logger that allows to log context information (context name, method name, line number) to a wrapped <see cref="Logger"/>
    /// </summary>
    public class ContextLogger {
        /// <summary>
        /// Default log template to use to include context info in the log outputs
        /// </summary>
        public const string DEFAULT_TEMPLATE = "{Level} ({Class}/{Method}:{Line}) {Message}";

        private readonly Logger _wrappedLogger;
        private readonly ClassNameFormatter _className;

        /// <summary>
        /// Creates the context logger with the given <see cref="Logger"/> instance to wrap
        /// </summary>
        /// <param name="log">the <see cref="Logger"/> instance to wrap</param>
        /// <param name="contextType">the context type to use for the name</param>
        public ContextLogger(Logger log, Type contextType) : this(log, contextType.Name) {}

        /// <summary>
        /// Creates the context logger with the given <see cref="Logger"/> instance to wrap
        /// </summary>
        /// <param name="log">the <see cref="Logger"/> instance to wrap</param>
        /// <param name="contextName">the name to give this context logger</param>
        public ContextLogger(Logger log, string contextName) {
            if (log == null) {
                throw new ArgumentNullException(nameof(log));
            }

            _wrappedLogger = log;
            _className = new ClassNameFormatter(contextName);
        }

        /// <summary>
        /// Logs a <see cref="LogEventLevel.VERBOSE"/> message with context info
        /// </summary>
        /// <param name="message">the message to log</param>
        /// <param name="dynamicFormats">(optional) the list of <see cref="ILogFormatter"/> to use for log message formatting that are not a part of the logger</param>
        /// <param name="methodName">the calling method via <see cref="CallerMemberNameAttribute"/></param>
        /// <param name="lineNum">the calling line number via <see cref="CallerLineNumberAttribute"/></param>
        public void Verbose(string message, ILogFormatter[]? dynamicFormats = null, 
            [CallerMemberName]string methodName = "", [CallerLineNumber]int lineNum = -1) 
            => LogMessage(LogEventLevel.VERBOSE, message, dynamicFormats, methodName, lineNum);

        /// <summary>
        /// Logs a <see cref="LogEventLevel.DEBUG"/> message with context info
        /// </summary>
        /// <param name="message">the message to log</param>
        /// <param name="dynamicFormats">(optional) the list of <see cref="ILogFormatter"/> to use for log message formatting that are not a part of the logger</param>
        /// <param name="methodName">the calling method via <see cref="CallerMemberNameAttribute"/></param>
        /// <param name="lineNum">the calling line number via <see cref="CallerLineNumberAttribute"/></param>
        public void Debug(string message, ILogFormatter[]? dynamicFormats = null, 
            [CallerMemberName]string methodName = "", [CallerLineNumber]int lineNum = -1)
            => LogMessage(LogEventLevel.DEBUG, message, dynamicFormats, methodName, lineNum);

        /// <summary>
        /// Logs a <see cref="LogEventLevel.INFORMATION"/> message with context info
        /// </summary>
        /// <param name="message">the message to log</param>
        /// <param name="dynamicFormats">(optional) the list of <see cref="ILogFormatter"/> to use for log message formatting that are not a part of the logger</param>
        /// <param name="methodName">the calling method via <see cref="CallerMemberNameAttribute"/></param>
        /// <param name="lineNum">the calling line number via <see cref="CallerLineNumberAttribute"/></param>
        public void Info(string message, ILogFormatter[]? dynamicFormats = null, 
            [CallerMemberName]string methodName = "", [CallerLineNumber]int lineNum = -1)
            => LogMessage(LogEventLevel.INFORMATION, message, dynamicFormats, methodName, lineNum);

        /// <summary>
        /// Logs a <see cref="LogEventLevel.WARNING"/> message with context info
        /// </summary>
        /// <param name="message">the message to log</param>
        /// <param name="dynamicFormats">(optional) the list of <see cref="ILogFormatter"/> to use for log message formatting that are not a part of the logger</param>
        /// <param name="methodName">the calling method via <see cref="CallerMemberNameAttribute"/></param>
        /// <param name="lineNum">the calling line number via <see cref="CallerLineNumberAttribute"/></param>
        public void Warning(string message, ILogFormatter[]? dynamicFormats = null, 
            [CallerMemberName]string methodName = "", [CallerLineNumber]int lineNum = -1)
            => LogMessage(LogEventLevel.WARNING, message, dynamicFormats, methodName, lineNum);

        /// <summary>
        /// Logs a <see cref="LogEventLevel.ERROR"/> message with context info
        /// </summary>
        /// <param name="message">the message to log</param>
        /// <param name="dynamicFormats">(optional) the list of <see cref="ILogFormatter"/> to use for log message formatting that are not a part of the logger</param>
        /// <param name="methodName">the calling method via <see cref="CallerMemberNameAttribute"/></param>
        /// <param name="lineNum">the calling line number via <see cref="CallerLineNumberAttribute"/></param>
        public void Error(string message, ILogFormatter[]? dynamicFormats = null, 
            [CallerMemberName]string methodName = "", [CallerLineNumber]int lineNum = -1)
            => LogMessage(LogEventLevel.ERROR, message, dynamicFormats, methodName, lineNum);

        /// <summary>
        /// Logs a <see cref="LogEventLevel.FATAL"/> message with context info
        /// </summary>
        /// <param name="message">the message to log</param>
        /// <param name="dynamicFormats">(optional) the list of <see cref="ILogFormatter"/> to use for log message formatting that are not a part of the logger</param>
        /// <param name="methodName">the calling method via <see cref="CallerMemberNameAttribute"/></param>
        /// <param name="lineNum">the calling line number via <see cref="CallerLineNumberAttribute"/></param>
        public void Fatal(string message, ILogFormatter[]? dynamicFormats = null, 
            [CallerMemberName]string methodName = "", [CallerLineNumber]int lineNum = -1)
            => LogMessage(LogEventLevel.FATAL, message, dynamicFormats, methodName, lineNum);

        /// <summary>
        /// Logs a message to the given log level with context info
        /// </summary>
        /// <param name="level">the <see cref="LogEventLevel"/> to log with</param>
        /// <param name="message">the message to log</param>
        /// <param name="dynamicFormats">(optional) the list of <see cref="ILogFormatter"/> to use for log message formatting that are not a part of the logger</param>
        /// <param name="methodName">the calling method via <see cref="CallerMemberNameAttribute"/></param>
        /// <param name="lineNum">the calling line number via <see cref="CallerLineNumberAttribute"/></param>
        public void LogMessage(LogEventLevel level, string message, ILogFormatter[]? dynamicFormats = null, 
            [CallerMemberName]string methodName = "", [CallerLineNumber]int lineNum = -1) {
            if (_wrappedLogger.CurrentLevel > level) {
                return;
            }
            
            MethodNameFormatter method = new MethodNameFormatter(methodName);
            LineNumberFormatter lineNumber = new LineNumberFormatter(lineNum);
            if (dynamicFormats == null) {
                dynamicFormats = Array.Empty<ILogFormatter>();
            }

            Array.Resize(ref dynamicFormats, dynamicFormats.Length+3);
            dynamicFormats[^1] = _className;
            dynamicFormats[^2] = method;
            dynamicFormats[^3] = lineNumber;

            _wrappedLogger.LogMessage(level, message, dynamicFormats);
        }

        /// <summary>
        /// Creates a context logger that wraps the <see cref="Core.Log.Logger"/> global
        /// </summary>
        /// <returns>the <see cref="ContextLogger"/> that wraps the global logger</returns>
        public static ContextLogger CreateFromGlobal<T>() => CreateFromGlobal(typeof(T));

        /// <summary>
        /// Creates a context logger that wraps the <see cref="Core.Log.Logger"/> global
        /// </summary>
        /// <param name="contextType">the type to use for the context logger</param>
        /// <returns>the <see cref="ContextLogger"/> that wraps the global logger</returns>
        public static ContextLogger CreateFromGlobal(Type contextType) => new ContextLogger(Core.Log.Logger, contextType);

        /// <summary>
        /// Creates a context logger that wraps the <see cref="Core.Log.Logger"/> global
        /// </summary>
        /// <param name="contextName">the name to use for the context logger</param>
        /// <returns>the <see cref="ContextLogger"/> that wraps the global logger</returns>
        public static ContextLogger CreateFromGlobal(string contextName) => new ContextLogger(Core.Log.Logger, contextName);
    }
}