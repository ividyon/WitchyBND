using SoulsFormats;
using WitchyFormats;

namespace WitchyTests;

public class FsParamTests
{
    [Test]
    public void PreservesMissingAndExplicitlyEmptyRowNames()
    {
        var definition = new PARAMDEF
        {
            ParamType = "TEST_PARAM_ST",
            Fields = [new PARAMDEF.Field { InternalName = "value", DisplayType = PARAMDEF.DefType.s32, ArrayLength = 1 }]
        };
        var param = new FsParam(definition);
        param.AddRow(new FsParam.Row(0, null, param));
        param.AddRow(new FsParam.Row(1, "", param));
        param.AddRow(new FsParam.Row(2, "Named", param));

        var result = FsParam.Read(param.Write());

        Assert.That(result.Rows.Select(row => row.Name), Is.EqualTo(new string?[] { null, "", "Named" }));
    }
}
