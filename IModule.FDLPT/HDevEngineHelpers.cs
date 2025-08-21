using HalconDotNet;
using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;

namespace IModule.FDLPT
{
    internal static class HDevEngineHelpers
    {
        /// <summary>
        /// Loads and initializes all static <see cref="Lazy{T}"/> fields of type <see cref="HDevProcedure"/> in the
        /// specified type, ensuring that the procedures are properly initialized and ready for use.
        /// </summary>
        /// <remarks>This method sets the current directory to the location of the executing assembly
        /// before processing the fields. It iterates through all static fields of the specified type that are of type
        /// <see cref="Lazy{T}"/>  with a generic argument of <see cref="HDevProcedure"/>. Each procedure is accessed
        /// and initialized  to ensure it is ready for use. Additionally, if the specified type contains a static method
        /// named  "AddResourcePathToProcedurePath", it is invoked to configure resource paths for the
        /// procedures.</remarks>
        /// <param name="type">The <see cref="Type"/> containing the static fields to be loaded and initialized.</param>
        public static void Load(Type type)
        {
            // Set the current directory to the location of the executing assembly
            Directory.SetCurrentDirectory(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location));
            HDevProcedure hDevProcedure = null;
            type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(f => f.FieldType == typeof(Lazy<HDevProcedure>))
                .ToList()
                .ForEach(f =>
                {
                    var value = f.GetValue(null);
                    if (value is Lazy<HDevProcedure> procedure)
                    {
                        hDevProcedure = procedure.Value; // Access the value to ensure the procedure is loaded
                        using (HDevProcedureCall call = new HDevProcedureCall(procedure.Value))
                        {
                            // Call the procedure to ensure it is initialized                            
                        }
                    }
                });

            type.GetMethod("AddResourcePathToProcedurePath", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                ?.Invoke(null, null);
            type.GetMethod("Init", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                ?.Invoke(null, null);

            hDevProcedure = null;
        }

        /// <summary>
        /// Reloads all Halcon procedures and programs defined as static fields in the specified type.
        /// </summary>
        /// <remarks>This method performs the following actions: <list type="bullet">
        /// <item><description>Disposes of all existing Halcon procedures and programs in the specified
        /// type.</description></item> <item><description>Reinitializes the Halcon programs using the resource path
        /// defined in the type's <c>ResourcePath</c> property.</description></item> <item><description>Reinitializes
        /// the Halcon procedures based on the newly reloaded programs.</description></item> </list> The method assumes
        /// that the type contains a static property named <c>ResourcePath</c> that provides the base path for locating
        /// Halcon program files.</remarks>
        /// <param name="type">The type containing static fields of type <see cref="Lazy{HDevProcedure}"/> and <see
        /// cref="Lazy{HDevProgram}"/> that represent Halcon procedures and programs to be reloaded.</param>
        public static void ReloadHalconProceduresAndPrograms(Type type)
        {
            Directory.SetCurrentDirectory(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location));
            // Dispose of all procedures in the HalconSourceCode class
            type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(f => f.FieldType == typeof(Lazy<HDevProcedure>))
                .ToList()
                .ForEach(f =>
                {
                    var value = f.GetValue(null);
                    if (value is Lazy<HDevProcedure> procedure)
                    {
                        procedure.Value.Dispose();
                    }
                });
            // Dispose of all programs in the HalconSourceCode class
            type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(f => f.FieldType == typeof(Lazy<HDevProgram>))
                .ToList()
                .ForEach(f =>
                {
                    var value = f.GetValue(null);
                    if (value is Lazy<HDevProgram> program)
                    {
                        program.Value.Dispose();
                    }
                });

            Directory.SetCurrentDirectory(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location));
            // Reinitialize the programs
            Lazy<HDevProgram> newProgram = null;
            type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(f => f.FieldType == typeof(Lazy<HDevProgram>))
                .ToList()
                .ForEach(f =>
                {
                    var value = f.GetValue(null);
                    if (value is Lazy<HDevProgram> program)
                    {
                        string resourcePath = type.GetProperty("ResourcePath").GetValue(null) as string;
                        newProgram = new Lazy<HDevProgram>(() => new HDevProgram(Path.Combine(resourcePath, program.Value.Name + ".hdev")));
                        f.SetValue(null, newProgram);
                    }
                });
            // Reinitialize the procedures
            type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(f => f.FieldType == typeof(Lazy<HDevProcedure>))
                .ToList()
                .ForEach(f =>
                {
                    var value = f.GetValue(null);
                    if (value is Lazy<HDevProcedure> procedure)
                    {
                        f.SetValue(null, new Lazy<HDevProcedure>(() => new HDevProcedure(newProgram.Value, procedure.Value.Name)));
                    }
                });

            Load(type);
        }

        /// <summary>
        /// Enables or disables debug mode for the engine.
        /// </summary>
        /// <param name="enable">A value indicating whether to enable debug mode.  <see langword="true"/> enables debug mode, starting the
        /// debug server and disabling JIT compilation for procedures.  <see langword="false"/> disables debug mode,
        /// stopping the debug server and enabling JIT compilation for procedures.</param>
        public static void SetDebugMode(bool enable)
        {
            using (var engine = new HDevEngine())
            {
                if (enable)
                {
                    engine.SetEngineAttribute("execute_procedures_jit_compiled", "false");
                    engine.StartDebugServer();
                }
                else
                {
                    engine.StopDebugServer();
                    engine.SetEngineAttribute("execute_procedures_jit_compiled", "true");
                }
            }
        }
    }

}