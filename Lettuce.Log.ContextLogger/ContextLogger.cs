using System;
using System.Runtime.CompilerServices;
using Lettuce.Log.Context.Formatters;
using Lettuce.Log.Core;

namespace Lettuce.Log.Context {
    /// <summary>
    /// A logger that allows to log context information (context name, method name, line number) to a wrapped <see cref="Logger"/>
    /// </summary>
    public class ContextLogger {
        /// <summary>
        /// Default log template to use to include context info in the log outputs
        /// </summary>
        public const string DEFAULT_TEMPLATE = "{Level} ({Class}/{Method}:{Line}) {Message}";

        /// <summary>
        /// The explicitly wrapped logger, or null when this context logger follows the <see cref="Core.Log.Logger"/> global
        /// </summary>
        private readonly Logger? _explicitLogger;
        private readonly ClassNameFormatter _className;

        /// <summary>
        /// The logger to write to, resolving the <see cref="Core.Log.Logger"/> global at call time when no explicit logger was given
        /// </summary>
        private Logger WrappedLogger => _explicitLogger ?? Core.Log.Logger;

        /// <summary>
        /// Creates the context logger with the given <see cref="Logger"/> instance to wrap
        /// </summary>
        /// <param name="log">the <see cref="Logger"/> instance to wrap</param>
        /// <param name="contextType">the context type to use for the name</param>
        /// <remarks>
        /// The context logger stays bound to this exact <see cref="Logger"/> instance. Passing <see cref="Core.Log.Logger"/> here does
        /// <b>not</b> follow the global: <see cref="Core.Log.ReassignLogger(Logger, bool)"/> disposes the old logger by default, after which this context
        /// logger throws <see cref="ObjectDisposedException"/>. To follow the global, use <see cref="ContextLogger.CreateFromGlobal(Type)"/>
        /// (or <see cref="ContextLog{T}"/>) instead.
        /// </remarks>
        public ContextLogger(Logger log, Type contextType) : this(log, ContextName.FromType(contextType ?? throw new ArgumentNullException(nameof(contextType)))) {}

        /// <summary>
        /// Creates the context logger with the given <see cref="Logger"/> instance to wrap
        /// </summary>
        /// <param name="log">the <see cref="Logger"/> instance to wrap</param>
        /// <param name="contextName">the name to give this context logger</param>
        /// <remarks>
        /// The context logger stays bound to this exact <see cref="Logger"/> instance. Passing <see cref="Core.Log.Logger"/> here does
        /// <b>not</b> follow the global: <see cref="Core.Log.ReassignLogger(Logger, bool)"/> disposes the old logger by default, after which this context
        /// logger throws <see cref="ObjectDisposedException"/>. To follow the global, use <see cref="ContextLogger.CreateFromGlobal(Type)"/>
        /// (or <see cref="ContextLog{T}"/>) instead.
        /// </remarks>
        public ContextLogger(Logger log, string contextName) : this(contextName) {
            _explicitLogger = log ?? throw new ArgumentNullException(nameof(log));
        }

        /// <summary>
        /// Creates a context logger that always writes to the current <see cref="Core.Log.Logger"/> global
        /// </summary>
        /// <param name="contextName">the name to give this context logger</param>
        private ContextLogger(string contextName) {
            _className = new ClassNameFormatter(contextName ?? throw new ArgumentNullException(nameof(contextName)));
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
            Logger logger = WrappedLogger;
            if (logger.CurrentLevel > level) {
                return;
            }

            Write(logger, level, message, dynamicFormats, _className, methodName, lineNum);
        }

        /// <summary>
        /// Appends the context formatters to <paramref name="dynamicFormats"/> and writes to <paramref name="logger"/>.
        /// Callers are expected to have already checked the level.
        /// </summary>
        internal static void Write(Logger logger, LogEventLevel level, string message, ILogFormatter[]? dynamicFormats,
            ClassNameFormatter className, string methodName, int lineNum) {
            MethodNameFormatter method = new MethodNameFormatter(methodName);
            LineNumberFormatter lineNumber = new LineNumberFormatter(lineNum);
            if (dynamicFormats == null) {
                dynamicFormats = Array.Empty<ILogFormatter>();
            }

            Array.Resize(ref dynamicFormats, dynamicFormats.Length+3);
            dynamicFormats[^1] = className;
            dynamicFormats[^2] = method;
            dynamicFormats[^3] = lineNumber;

            logger.LogMessage(level, message, dynamicFormats);
        }

        /// <summary>
        /// Creates a context logger that wraps the <see cref="Core.Log.Logger"/> global.
        /// The global is resolved on every log call, so later calls to <see cref="Core.Log.ReassignLogger(Logger, bool)"/> are respected.
        /// </summary>
        /// <returns>the <see cref="ContextLogger"/> that wraps the global logger</returns>
        public static ContextLogger CreateFromGlobal<T>() => CreateFromGlobal(typeof(T));

        /// <summary>
        /// Creates a context logger that wraps the <see cref="Core.Log.Logger"/> global.
        /// The global is resolved on every log call, so later calls to <see cref="Core.Log.ReassignLogger(Logger, bool)"/> are respected.
        /// </summary>
        /// <param name="contextType">the type to use for the context logger</param>
        /// <returns>the <see cref="ContextLogger"/> that wraps the global logger</returns>
        public static ContextLogger CreateFromGlobal(Type contextType) => new ContextLogger(ContextName.FromType(contextType ?? throw new ArgumentNullException(nameof(contextType))));

        /// <summary>
        /// Creates a context logger that wraps the <see cref="Core.Log.Logger"/> global.
        /// The global is resolved on every log call, so later calls to <see cref="Core.Log.ReassignLogger(Logger, bool)"/> are respected.
        /// </summary>
        /// <param name="contextName">the name to use for the context logger</param>
        /// <returns>the <see cref="ContextLogger"/> that wraps the global logger</returns>
        public static ContextLogger CreateFromGlobal(string contextName) => new ContextLogger(contextName);
    }
}