namespace Sandbox.ResourceDecompiler;

internal static class Program
{
	public static int Main( string[] args )
	{
		if ( args is ["--help"] or ["-h"] )
		{
			PrintUsage();
			return 0;
		}

		var shaderOnly = args.Length == 2 && (args[0] == "--shader" || args[1] == "--shader");
		var directory = shaderOnly ? (args[0] == "--shader" ? args[1] : args[0]) : args.Length == 1 ? args[0] : null;
		if ( directory is null || directory == "--shader" || !Directory.Exists( directory ) )
		{
			PrintUsage();
			Console.Error.WriteLine( "Provide one existing directory and optionally --shader." );
			return 2;
		}

		var scanner = new ResourceScanner( Console.Out, Console.Error, shaderOnly ? [".shader_c"] : null );
		return scanner.Run( directory );
	}

	static void PrintUsage()
	{
		Console.WriteLine( "Usage: Sandbox.ResourceDecompiler [--shader] <directory>" );
		Console.WriteLine( "Recursively recovers missing source files beside *_c resources without overwriting existing files." );
		Console.WriteLine( "Enabled formats are configured in DecompilerFormats.cs; unlisted formats are skipped." );
		Console.WriteLine( "Use --shader to process only .shader_c files instead of the configured formats." );
		Console.WriteLine( "Audio is exported with its real extension. Shaders without full source can only be partially recovered." );
	}
}
