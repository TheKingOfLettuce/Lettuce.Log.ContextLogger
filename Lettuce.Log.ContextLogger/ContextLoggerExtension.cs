using System;
using Lettuce.Log.Core;

namespace Lettuce.Log.Context {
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
        /// <remarks>
        /// The context logger stays bound to this exact <see cref="Logger"/> instance. Passing <see cref="Core.Log.Logger"/> here does
        /// <b>not</b> follow the global: <see cref="Core.Log.ReassignLogger(Logger, bool)"/> disposes the old logger by default, after which this context
        /// logger throws <see cref="ObjectDisposedException"/>. To follow the global, use <see cref="ContextLogger.CreateFromGlobal(Type)"/>
        /// (or <see cref="ContextLog{T}"/>) instead.
        /// </remarks>
        public static ContextLogger CreateContextLogger<T>(this Logger log) => CreateContextLogger(log, typeof(T));

        /// <inheritdoc cref="ContextLogger(Logger, Type)"/>
        public static ContextLogger CreateContextLogger(this Logger log, Type contextType) => new ContextLogger(log, contextType);

        /// <inheritdoc cref="ContextLogger(Logger, string)"/>
        public static ContextLogger CreateContextLogger(this Logger log, string contextName) => new ContextLogger(log, contextName);
    }
}