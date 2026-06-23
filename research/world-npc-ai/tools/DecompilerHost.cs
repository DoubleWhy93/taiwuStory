using System;
using System.IO;
using System.Linq;
using System.Reflection;

internal static class DecompilerHost
{
    public static int Main(string[] args)
    {
        if (args.Length != 4)
        {
            Console.Error.WriteLine(
                "Usage: DecompilerHost <ICSharpCode.Decompiler.dll> <assembly> <type-map.tsv> <output-directory>");
            return 2;
        }

        string decompilerAssemblyPath = Path.GetFullPath(args[0]);
        string inputAssemblyPath = Path.GetFullPath(args[1]);
        string typeMapPath = Path.GetFullPath(args[2]);
        string outputDirectory = Path.GetFullPath(args[3]);

        Assembly decompilerAssembly = Assembly.LoadFrom(decompilerAssemblyPath);
        Type settingsType = RequireType(decompilerAssembly, "ICSharpCode.Decompiler.DecompilerSettings");
        Type decompilerType = RequireType(decompilerAssembly, "ICSharpCode.Decompiler.CSharp.CSharpDecompiler");
        Type fullTypeNameType = RequireType(decompilerAssembly, "ICSharpCode.Decompiler.TypeSystem.FullTypeName");

        object settings = Activator.CreateInstance(settingsType);
        ConstructorInfo constructor = decompilerType.GetConstructor(new[] { typeof(string), settingsType });
        if (constructor == null)
        {
            throw new MissingMethodException(decompilerType.FullName, ".ctor(string, DecompilerSettings)");
        }

        object decompiler = constructor.Invoke(new[] { inputAssemblyPath, settings });
        ConstructorInfo fullTypeNameConstructor = fullTypeNameType.GetConstructor(new[] { typeof(string) });
        MethodInfo decompileType = decompilerType.GetMethod(
            "DecompileTypeAsString",
            BindingFlags.Instance | BindingFlags.Public,
            null,
            new[] { fullTypeNameType },
            null);

        if (fullTypeNameConstructor == null || decompileType == null)
        {
            throw new MissingMethodException("The installed ICSharpCode.Decompiler API is incompatible.");
        }

        foreach (string line in File.ReadLines(typeMapPath).Where(value => !string.IsNullOrWhiteSpace(value)))
        {
            string[] fields = line.Split(new[] { '\t' }, 2);
            if (fields.Length != 2)
            {
                throw new InvalidDataException("Invalid type-map row: " + line);
            }

            object fullTypeName = fullTypeNameConstructor.Invoke(new object[] { fields[0] });
            string source = (string)decompileType.Invoke(decompiler, new[] { fullTypeName });
            string outputPath = Path.Combine(outputDirectory, fields[1]);
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            File.WriteAllText(outputPath, source);
        }

        return 0;
    }

    private static Type RequireType(Assembly assembly, string fullName)
    {
        Type type = assembly.GetType(fullName, false);
        if (type == null)
        {
            throw new TypeLoadException("Required decompiler type is unavailable: " + fullName);
        }

        return type;
    }
}
