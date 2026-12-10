using WitchyBND;
using WitchyBND.Parsers;
using WitchyBND.Services;
using WitchyFormats;
using WitchyLib;

namespace WitchyTests;

internal static class SyntheticParamRoundTrip
{
    // Run the binary reader, XML exporter and importer with an in-memory paramdef.
    public static FsParam Run(FsParam original, IGameService gameService, WPARAM.CellStyle style, float threshold)
    {
        const WBUtil.GameType game = WBUtil.GameType.BB;
        var definition = original.AppliedParamdef!;
        var fixtureName = $"Synthetic_{Guid.NewGuid():N}";
        var fixtureDirectory = Path.Combine(TestContext.CurrentContext.TestDirectory,
            "ParamRegressionFixtures", TestContext.CurrentContext.Test.Name, fixtureName);
        Directory.CreateDirectory(fixtureDirectory);
        TestContext.WriteLine($"Fixture directory: {fixtureDirectory}");

        // Configure the parser and seed the fixture metadata without game assets.
        var previousConfig = Configuration.Active;
        Configuration.Active = new Configuration.ActiveConfig
        {
            BackupMethod = WBUtil.BackupMethod.None,
            ParamCellStyle = style,
            ParamDefaultValueThreshold = threshold
        };
        gameService.ParamdefStorage[game][definition.ParamType] = definition;
        gameService.NameStorage[game][fixtureName] = new();
        try
        {
            // Move the input aside so the final read verifies the newly repacked binary.
            var inputPath = Path.Combine(fixtureDirectory, $"{fixtureName}.param");
            original.Write(inputPath);
            var parser = new WPARAM();
            parser.Unpack(inputPath, FsParam.Read(inputPath), false, false, (game, 0UL));
            var xmlPath = parser.GetUnpackDestPath(inputPath, false);
            File.Move(inputPath, Path.Combine(fixtureDirectory, "original.param"));
            parser.Repack(xmlPath, false);

            var result = FsParam.Read(inputPath);
            result.ApplyParamdef(definition);
            return result;
        }
        finally
        {
            // Restore shared configuration and remove the fixture metadata.
            gameService.ParamdefStorage[game].TryRemove(definition.ParamType, out _);
            gameService.NameStorage[game].TryRemove(fixtureName, out _);
            Configuration.Active = previousConfig;
        }
    }
}
