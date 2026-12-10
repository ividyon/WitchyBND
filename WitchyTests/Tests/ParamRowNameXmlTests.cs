using SoulsFormats;
using WitchyBND.Parsers;
using WitchyFormats;

namespace WitchyTests;

[NonParallelizable]
public class ParamRowNameXmlTests : TestBase
{
    public ParamRowNameXmlTests() : base(location: false, parallel: false)
    {
    }

    [Test]
    public void RoundTripPreservesMissingAndEmptyRowNames()
    {
        // Missing and explicitly empty names have different offsets in the binary.
        string?[] names = [null, "", "Named"];
        var param = new FsParam(new PARAMDEF
        {
            ParamType = "WITCHY_TEST_ROW_NAME_ST",
            Fields = [new PARAMDEF.Field { InternalName = "value", DisplayType = PARAMDEF.DefType.s32, ArrayLength = 1 }]
        });
        for (int index = 0; index < names.Length; index++)
        {
            param.AddRow(new FsParam.Row(index, names[index], param));
        }

        var result = SyntheticParamRoundTrip.Run(param, _gameService, WPARAM.CellStyle.Attribute, 1f);

        Assert.That(result.Rows.Select(row => row.Name), Is.EqualTo(names));
    }
}
