using System.ComponentModel;
using System.Drawing;
using System.Formats.Nrbf;
using System.Resources;
using System.Resources.Extensions;
using System.Windows.Forms;
using Mono.Cecil;

// Converts only known designer value types. No BinaryFormatter is invoked.
// Usage: UpgradeVideoResources input.dll output.dll
if (args.Length != 2) throw new ArgumentException("Expected input.dll output.dll");
var types = new Dictionary<string, Type>
{
    [typeof(Point).FullName] = typeof(Point),
    [typeof(Size).FullName] = typeof(Size),
    [typeof(SizeF).FullName] = typeof(SizeF),
    [typeof(Padding).FullName] = typeof(Padding),
    [typeof(Font).FullName] = typeof(Font),
    [typeof(Bitmap).FullName] = typeof(Bitmap),
    [typeof(Icon).FullName] = typeof(Icon),
    [typeof(AnchorStyles).FullName] = typeof(AnchorStyles),
    [typeof(DockStyle).FullName] = typeof(DockStyle),
    [typeof(FormStartPosition).FullName] = typeof(FormStartPosition),
    [typeof(ImeMode).FullName] = typeof(ImeMode),
    [typeof(ContentAlignment).FullName] = typeof(ContentAlignment),
};

using var assembly = AssemblyDefinition.ReadAssembly(args[0]);
int converted = 0;
foreach (var module in assembly.Modules)
for (int i = 0; i < module.Resources.Count; i++)
{
    if (module.Resources[i] is not EmbeddedResource resource || !resource.Name.EndsWith(".resources")) continue;
    using var reader = new ResourceReader(new MemoryStream(resource.GetResourceData()));
    var entries = new List<(string key, string type, byte[] data, object value)>();
    var iterator = reader.GetEnumerator();
    while (iterator.MoveNext())
    {
        string key = (string)iterator.Key;
        reader.GetResourceData(key, out string type, out byte[] data);
        entries.Add((key, type, data, type.StartsWith("ResourceTypeCode.") ? iterator.Value : null));
    }
    if (!entries.Any(e => !e.type.StartsWith("ResourceTypeCode."))) continue;
    // ActiveX persisted state has its own binary contract. Leave that resource
    // set intact until the vendor supplies a compatible implementation.
    if (entries.Any(e => e.type.StartsWith("System.Windows.Forms.AxHost+State,")))
    {
        Console.WriteLine("Preserved ActiveX resource set: " + resource.Name);
        continue;
    }
    using var output = new MemoryStream();
    using (var writer = new PreserializedResourceWriter(output))
    {
        foreach (var e in entries)
        {
            if (e.type.StartsWith("ResourceTypeCode."))
            {
                writer.AddResource(e.key, e.value);
                continue;
            }
            string name = e.type.Split(',')[0];
            if (!types.TryGetValue(name, out Type type))
                throw new NotSupportedException(resource.Name + " / " + e.key + " / " + name);
            var record = (ClassRecord)NrbfDecoder.Decode(new MemoryStream(e.data));
            if (type == typeof(Bitmap) || type == typeof(Icon))
            {
                var bytes = (byte[])record.GetArrayRecord(
                    type == typeof(Icon) ? "IconData" : "Data").GetArray(typeof(byte[]));
                writer.AddTypeConverterResource(e.key, bytes, type.AssemblyQualifiedName);
            }
            else
            {
                object value;
                if (type == typeof(Point)) value = new Point(record.GetInt32("x"), record.GetInt32("y"));
                else if (type == typeof(Size)) value = new Size(record.GetInt32("width"), record.GetInt32("height"));
                else if (type == typeof(SizeF)) value = new SizeF(record.GetSingle("width"), record.GetSingle("height"));
                else if (type == typeof(Padding)) value = new Padding(record.GetInt32("_left"), record.GetInt32("_top"), record.GetInt32("_right"), record.GetInt32("_bottom"));
                else if (type == typeof(Font))
                    value = new Font(record.GetString("Name"), record.GetSingle("Size"),
                        (FontStyle)record.GetClassRecord("Style").GetInt32("value__"),
                        (GraphicsUnit)record.GetClassRecord("Unit").GetInt32("value__"));
                else if (type.IsEnum) value = Enum.ToObject(type, record.GetInt32("value__"));
                else throw new NotSupportedException(name);
                var converter = TypeDescriptor.GetConverter(type);
                string text = converter.ConvertToInvariantString(value);
                writer.AddResource(e.key, text, type.AssemblyQualifiedName);
            }
            converted++;
        }
        writer.Generate();
    }
    byte[] bytesOut = output.ToArray();
    // Verify every converted entry can be read on the target runtime.
    using (var check = new DeserializingResourceReader(new MemoryStream(bytesOut)))
    {
        var it = check.GetEnumerator();
        while (it.MoveNext()) _ = it.Value;
    }
    module.Resources[i] = new EmbeddedResource(resource.Name, resource.Attributes, bytesOut);
}
assembly.Write(args[1]);
Console.WriteLine($"Converted {converted} values to {args[1]}");
