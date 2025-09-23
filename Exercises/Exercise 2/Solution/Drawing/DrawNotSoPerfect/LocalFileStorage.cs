using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Newtonsoft.Json;
using Shapes;

namespace DrawNotSoPerfect;

// TODO 7: Go to appsettings.json and set the loglevel for LocalFileStorage to information.
// Test the application. Open or save some data and check the Output Window in VS2022
public class LocalFileStorage : IStorage
{
    private ILogger<LocalFileStorage> _logger = NullLogger<LocalFileStorage>.Instance;
    private string? _currentFile = null;
    private readonly string _allowedDirectory;
    private readonly HashSet<Type> _allowedTypes;
    // TODO 6: Inject an instance of the ILogger<LocalFileStorage> here
    public LocalFileStorage(ILogger<LocalFileStorage> logger)
    {
        _logger = logger;
        // Security: Define allowed directory for file operations
        _allowedDirectory = Path.GetFullPath("SavedDrawings");

        // Security: Define allowed types for deserialization to prevent code execution
        _allowedTypes = new HashSet<Type>
        {
            typeof(List<Shape>),
            typeof(Shape),
            typeof(Rectangle),
            typeof(Square),
            typeof(Triangle),
            typeof(Circle),
            typeof(Line),
            // Add other Shape-derived types as needed
        };

        // Create the allowed directory if it doesn't exist
        if (!Directory.Exists(_allowedDirectory))
        {
            Directory.CreateDirectory(_allowedDirectory);
        }
    }
    public List<Shape>? Open(string path)
    {
        // Security: Validate and sanitize the file path to prevent path traversal attacks
        var safePath = GetSafeFilePath(path);

        _logger.LogInformation($"Opening file {safePath}");
        _currentFile = safePath;

        JsonSerializer serializer = new JsonSerializer();
        // Security: Use TypeNameHandling.None to prevent arbitrary type instantiation
        // Consider using a custom SerializationBinder for controlled type resolution
        serializer.TypeNameHandling = TypeNameHandling.None;
        serializer.SerializationBinder = new SafeSerializationBinder(_allowedTypes);

        using (var stream = File.OpenRead(_currentFile))
        using (var reader = new StreamReader(stream))
            return serializer.Deserialize(reader, typeof(List<Shape>)) as List<Shape>;
    }

    public void Save(List<Shape> shapes)
    {
        if (_currentFile == null)
        {
            throw new FileNotFoundException();
        }
        _logger.LogInformation($"Save {shapes.Count} shapes to file: {_currentFile}");
        SaveAs(_currentFile, shapes); 
    }

    public void SaveAs(string path, List<Shape> shapes)
    {
        // Security: Validate and sanitize the file path
        var safePath = GetSafeFilePath(path);

        _currentFile = safePath;
        _logger.LogInformation($"SaveAs {shapes.Count} shapes to file: {_currentFile}");

        JsonSerializer serializer = new JsonSerializer();
        // Security: Use TypeNameHandling.Objects with controlled SerializationBinder
        serializer.TypeNameHandling = TypeNameHandling.Objects;
        serializer.SerializationBinder = new SafeSerializationBinder(_allowedTypes);

        using (var stream = new FileStream(_currentFile, FileMode.Create, FileAccess.Write))
        using (var writer = new StreamWriter(stream))
            serializer.Serialize(writer, shapes);
    }

    private string GetSafeFilePath(string path)
    {
        // Security: Prevent path traversal attacks
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("File path cannot be empty.", nameof(path));
        }

        // Get just the file name, removing any directory components
        var fileName = Path.GetFileName(path);

        // Validate file name doesn't contain invalid characters
        var invalidChars = Path.GetInvalidFileNameChars();
        if (fileName.IndexOfAny(invalidChars) >= 0)
        {
            throw new ArgumentException("File name contains invalid characters.", nameof(path));
        }

        // Ensure the file has a .json extension
        if (!fileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
        {
            fileName += ".json";
        }

        // Combine with the allowed directory
        var fullPath = Path.Combine(_allowedDirectory, fileName);

        // Verify the final path is within the allowed directory
        var resolvedPath = Path.GetFullPath(fullPath);
        if (!resolvedPath.StartsWith(_allowedDirectory, StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException("Access to the specified path is denied.");
        }

        return resolvedPath;
    }

    // Custom SerializationBinder to control which types can be deserialized
    private class SafeSerializationBinder : Newtonsoft.Json.Serialization.ISerializationBinder
    {
        private readonly HashSet<Type> _allowedTypes;

        public SafeSerializationBinder(HashSet<Type> allowedTypes)
        {
            _allowedTypes = allowedTypes;
        }

        public Type BindToType(string? assemblyName, string typeName)
        {
            var type = Type.GetType($"{typeName}, {assemblyName}");

            if (type == null)
            {
                throw new JsonSerializationException($"Type '{typeName}' not found.");
            }

            // Check if the type or any of its base types are allowed
            if (!IsTypeAllowed(type))
            {
                throw new JsonSerializationException($"Type '{type.FullName}' is not allowed for deserialization.");
            }

            return type;
        }

        public void BindToName(Type serializedType, out string? assemblyName, out string? typeName)
        {
            assemblyName = serializedType.Assembly.FullName;
            typeName = serializedType.FullName;
        }

        private bool IsTypeAllowed(Type type)
        {
            // Check if the exact type is allowed
            if (_allowedTypes.Contains(type))
                return true;

            // Check if any base type is allowed (for derived Shape types)
            var baseType = type.BaseType;
            while (baseType != null)
            {
                if (_allowedTypes.Contains(baseType))
                    return true;
                baseType = baseType.BaseType;
            }

            // Check if it's a generic collection of allowed types
            if (type.IsGenericType)
            {
                var genericType = type.GetGenericTypeDefinition();
                if (genericType == typeof(List<>) || genericType == typeof(IList<>) ||
                    genericType == typeof(IEnumerable<>) || genericType == typeof(ICollection<>))
                {
                    var elementType = type.GetGenericArguments()[0];
                    return IsTypeAllowed(elementType);
                }
            }

            return false;
        }
    }
}
