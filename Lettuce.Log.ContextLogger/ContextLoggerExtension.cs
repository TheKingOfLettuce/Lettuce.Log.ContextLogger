using Lettuce.Log.Core;

namespace Lettuce.Log.ContextLogger {
    /// <summary>
    /// Extension methods to create context loggers from logger instances
    /// </summary>
    public static class ContextLoggerExtension {

        /// <summary>
        /// Default log template to use to include context info in the log outputs
        /// </summary>
        public const string DEFAULT_TEMPLATE = "{Level} ({Class}/{Method}:{Line}) {Message}";

        /// <summary>
        /// Takes a <see cref="Logger"/> instance and creates the <see cref="ContextLogger"/> that wraps it
        /// </summary>
        /// <param name="log">the <see cref="Logger"/> instance to wrap</param>
        /// <typeparam name="T">the type information to use for the context</typeparam>
        /// <returns>the <see cref="ContextLogger"/> that wraps the logger instance</returns>
        public static ContextLogger<T> CreateContextLogger<T>(this Logger log) {
            return new ContextLogger<T>(log);
        }
    }
}