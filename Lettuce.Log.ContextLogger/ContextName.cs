using System;
using System.Text;

namespace Lettuce.Log.Context {
    /// <summary>
    /// Builds readable context names from types, e.g. <c>Outer.Repo&lt;User&gt;</c> instead of <c>Repo`1</c>
    /// </summary>
    internal static class ContextName {
        public static string FromType(Type type) {
            if (type == null) {
                throw new ArgumentNullException(nameof(type));
            }

            StringBuilder builder = new StringBuilder();
            Append(builder, type, type.IsGenericType ? type.GetGenericArguments() : Type.EmptyTypes);
            return builder.ToString();
        }

        /// <param name="builder">the builder to append to</param>
        /// <param name="type">the (possibly nested) type to append</param>
        /// <param name="allArgs">the generic arguments of the outermost requested type; nested types share their declaring types' arguments</param>
        private static void Append(StringBuilder builder, Type type, Type[] allArgs) {
            Type? declaring = type.IsGenericParameter ? null : type.DeclaringType;
            int offset = 0;
            if (declaring != null) {
                Append(builder, declaring, allArgs);
                builder.Append('.');
                offset = declaring.IsGenericType ? declaring.GetGenericArguments().Length : 0;
            }

            string name = type.Name;
            int tick = name.IndexOf('`');
            if (tick < 0) {
                builder.Append(name);
                return;
            }

            builder.Append(name, 0, tick);
            int arity = int.Parse(name.Substring(tick + 1));
            builder.Append('<');
            for (int i = 0; i < arity; i++) {
                if (i > 0) {
                    builder.Append(", ");
                }
                int argIndex = offset + i;
                builder.Append(argIndex < allArgs.Length ? FromType(allArgs[argIndex]) : "?");
            }
            builder.Append('>');
        }
    }
}
