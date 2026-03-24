using System;
using Lettuce.Log.Core;

namespace Lettuce.Log.ContextLogger {
    /// <summary>
    /// Extension methods to create context loggers from logger instances
    /// </summary>
    public static class ContextLoggerExtension {

        /// <summary>
        /// Takes a <see cref="Logger"/> instance and creates the <see cref="ContextLogger"/> that wraps it
        /// </summary>
        /// <param name="log">the <see cref="Logger"/> instance to wrap</param>
        /// <typeparam name="T">the type information to use for the context</typeparam>
        /// <returns>the <see cref="ContextLogger"/> that wraps the logger instance</returns>
        public static ContextLogger CreateContextLogger<T>(this Logger log) => CreateContextLogger(log, typeof(T));

        /// <inheritdoc cref="ContextLogger(Logger, Type)"/>
        public static ContextLogger CreateContextLogger(this Logger log, Type contextType) => new ContextLogger(log, contextType);

        /// <inheritdoc cref="ContextLogger(Logger, string)"/>
        public static ContextLogger CreateContextLogger(this Logger log, string contextName) => new ContextLogger(log, contextName);
    }
}